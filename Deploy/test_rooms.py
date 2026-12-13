"""Exercise a local Rooms executable or recreate the production ARM64 container."""
import http.client
import json
import os
from pathlib import Path
import sqlite3
import subprocess
import sys
import tempfile
import time
import uuid

dns = "lac-hong.integration.ts.net"
image = sys.argv[1] if len(sys.argv) > 1 else ""
token = "rooms-test-" + uuid.uuid4().hex
docker = image.startswith("lac-hong:")
server = None


def run(*args):
    subprocess.run(args, check=True, stdout=subprocess.DEVNULL)


def request(path="/api/room", body=None, status=200, host=dns, origin="https://" + dns):
    connection = http.client.HTTPConnection("127.0.0.1", 8766, timeout=4)
    try:
        connection.request("GET" if body is None else "POST", path,
                           None if body is None else json.dumps(body),
                           {"Host": host, "Origin": origin, "Content-Type": "application/json"})
        response = connection.getresponse()
        data = response.read()
        assert response.status == status, (path, response.status, status, data[:120])
        if path.endswith(".gz"):
            assert response.getheader("Content-Encoding") == "gzip" and data[:2] == b"\x1f\x8b"
        if data and status == 200 and path in ("/api/room", "/healthz"):
            return json.loads(data)
    finally:
        connection.close()


def start():
    global server
    if docker:
        run("docker", "run", "-d", "--name", token, "--network", "host", "--read-only",
            "--cap-drop=ALL", "--tmpfs", "/tmp", "-v", token + ":/data",
            "-e", "LACHONG_MAGICDNS=" + dns, image)
        server = token
    else:
        server = subprocess.Popen([image], env=dict(os.environ, LACHONG_MAGICDNS=dns, LACHONG_DATA=folder))
    for _ in range(100):
        try:
            if request("/healthz")["status"] == "ok":
                return
        except OSError:
            time.sleep(.2)
    if docker:
        subprocess.run(["docker", "logs", token])
    raise RuntimeError("Server did not become healthy")


def stop():
    global server
    if server is None:
        return
    if docker:
        run("docker", "rm", "-f", token)
    else:
        server.kill()
        server.wait()
    server = None


def call(action, seat=None, status=200, **kwargs):
    body = {"action":action, "frame":-1, **kwargs}
    if seat:
        body.update(code=seat["code"], key=seat["key"])
    return request(body=body, status=status)


def test():
    start()
    request("/", host="wrong.ts.net", status=403)
    request("/", origin="https://wrong.ts.net", status=403)
    request("/Build/Build.wasm.gz")
    request("/Packs/vietnam.bundle")
    cancelled = call("create")
    call("cancel", cancelled)
    seats = []
    call("create",status=400,tactics=True,minimal=True)
    for mode in range(3):
        red = call("create", tactics=mode==1, minimal=mode==2, red=0, blue=1)
        assert red["links"] == ["https://" + dns + "/"]
        blue = call("join", code=red["code"])
        call("order", blue, 409, frame=0, resign=True)
        call("order", red, 400, frame=0, move=dict(id=1, to=131, op=0))
        move = dict(id=12 if mode==2 else 17, to=61, op=0)
        assert call("order", red, frame=0, move=move)["move"] == move
        call("order", red, 409, frame=0, move=move)
        seats.append((red,blue,move))
    stop()
    if not docker:
        with sqlite3.connect(Path(folder) / "rooms.sqlite3") as db:
            assert db.execute("PRAGMA integrity_check").fetchone()[0] == "ok"
            assert db.execute("SELECT count(*) FROM rooms").fetchone()[0] == 3
            assert seats[0][0]["key"] not in str(db.execute("SELECT * FROM rooms").fetchall())
        db.close()
    start()
    call("sync", cancelled, 404)
    for mode, (red,blue,move) in enumerate(seats):
        tactics = mode==1
        call("join", status=409, code=red["code"])
        call("sync", {**red, "key":"bad"}, 401)
        record = call("sync", blue)["record"]
        assert record["moves"] == [move] and record["version"]==2
        assert record["minimal"] == (mode==2) and record["tactics"] == tactics
        if tactics:
            call("order", red, frame=1, move=dict(id=0, to=-1, op=4))
        call("order", blue, frame=1+tactics, resign=True)
    stop()
    start()
    for red, blue, move in seats:
        assert call("sync", red)["record"]["resign"] == 1
    print("MagicDNS, all three rules, seat auth, cancellation, orders and resignation survived restarts")


if not image:
    sys.exit("Pass an executable path or lac-hong:<image-tag>")
with tempfile.TemporaryDirectory() as folder:
    try:
        test()
    finally:
        stop()
        if docker:
            run("docker", "volume", "rm", token)
