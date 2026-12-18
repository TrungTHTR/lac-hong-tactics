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
    for mode in range(4):
        red = call("create", tactics=mode in (1,3), advanced=mode==3, minimal=mode==2, red=0, blue=1)
        assert red["links"] == ["https://" + dns + "/"]
        blue = call("join", code=red["code"])
        call("order", blue, 409, frame=0, resign=True)
        call("order", red, 400, frame=0, move=dict(id=1, to=131, op=0))
        # Legacy clients may omit skill. The current wire format always returns it.
        move = dict(id=12 if mode==2 else 17, to=61, op=0)
        response = call("order", red, frame=0, move=move)
        move = dict(move, skill=0)
        if mode==3:
            assert response["move"] is None and response["view"]["board"][61]==17
            assert response["record"]["moves"]==[] and response["visible"]==move
        else:
            assert response["move"] == move
        call("order", red, 409, frame=0, move=move)
        seats.append((red,blue,move))
    stop()
    if not docker:
        with sqlite3.connect(Path(folder) / "rooms.sqlite3") as db:
            assert db.execute("PRAGMA integrity_check").fetchone()[0] == "ok"
            assert db.execute("SELECT count(*) FROM rooms").fetchone()[0] == 4
            assert seats[0][0]["key"] not in str(db.execute("SELECT * FROM rooms").fetchall())
        db.close()
    start()
    call("sync", cancelled, 404)
    for mode, (red,blue,move) in enumerate(seats):
        tactics = mode in (1,3)
        call("join", status=409, code=red["code"])
        call("sync", {**red, "key":"bad"}, 401)
        restored = call("sync", blue)
        record = restored["record"]
        assert record["version"]==(5 if mode==3 else 3)
        if mode==3:
            assert record["advanced"] and record["seed"]==red["record"]["seed"]
            assert record["moves"]==[] and restored["view"]["tiles"]==red["view"]["tiles"]
            assert restored["view"]["board"][61]==(0 if restored["view"]["tiles"][61]==6 else 17)
        else:
            assert record["moves"]==[move]
        assert record["minimal"] == (mode==2) and record["tactics"] == tactics
        if tactics:
            call("order", red, frame=1, move=dict(id=0, to=-1, op=4))
        call("order", blue, frame=1+tactics, resign=True)
    stop()
    start()
    for red, blue, move in seats:
        assert call("sync", red)["record"]["resign"] == 1
    red=call("create",tactics=True,advanced=True)
    blue=call("join",code=red["code"])
    first=red["view"]
    assert first["monsoon"] and len(first["surface"])==len(first["outlook"])==132
    watch=dict(id=16,to=47,op=11,skill=0)
    watched=call("order",red,frame=0,move=watch)
    assert watched["view"]["units"][16]["watching"] and watched["view"]["steps"]==1
    call("order",red,400,frame=1,move=watch)
    stop()
    start()
    assert call("sync",red)["view"]["units"][16]["watching"]
    end=dict(id=0,to=-1,op=4)
    call("order",red,frame=1,move=end)
    call("order",blue,frame=2,move=dict(id=35,to=80,op=11))
    call("order",blue,frame=3,move=end)
    next_round=call("sync",red)["view"]
    assert not next_round["units"][16]["watching"]
    assert next_round["surface"]==first["outlook"] and next_round["weather"]==first["forecast"]
    assert call("order",red,frame=4,resign=True)["record"]["moves"][0]==watch
    print("VN-12 watch, expiry, seeded surface and SQLite restore passed")
    # Endpoint snapshots must not expose an unseen construction or its order.
    for _ in range(100):
        red=call("create",tactics=True,advanced=True)
        v=red["view"]
        assert v["frontier"] and v["perspective"]==1 and not v["board"][127]
        dst=next((p for p in (36,37,41,42,43) if v["tiles"][p]==0 and not v["board"][p]),None)
        if dst is None:
            call("cancel",red)
            continue
        blue=call("join",code=red["code"])
        eng=16 if dst in (36,48,37) else 18
        # d5 / j5 engineers only work in adjacent cells.
        if max(abs(dst%11-v["units"][eng]["pos"]%11),abs(dst//11-4))!=1:
            raise AssertionError((dst,eng,v["units"][eng]))
        cmd=dict(id=eng,to=dst,op=6)
        a=call("order",red,frame=0,move=cmd)
        b=call("sync",blue,frame=0)
        assert a["view"]["tiles"][dst]==4 and b["view"]["tiles"][dst]==0
        assert not b["visible"] and not b["view"]["durability"][dst]
        call("order",red,frame=1,resign=True)
        print("Masked construction passed")
        break
    else:
        raise AssertionError("No available building site")
    # Exercise real hidden contact across network and reconnect, not just the rules view.
    for _ in range(120):
        red = call("create", tactics=True, advanced=True)
        tiles = red["view"]["tiles"]
        # Militia g5 can enter f6/g6/h6 or f5/h5, none adjacent to Blue.
        cell = next((p for p in [61,49,51] if tiles[p]==6),None)
        if cell is None:
            call("cancel",red)
            continue
        blue = call("join",code=red["code"])
        move = dict(id=17,to=cell,op=0,skill=0)
        own = call("order",red,frame=0,move=move)
        assert own["view"]["board"][cell]==17
        for frame in [0,-1]:
            masked = call("sync",blue,frame=frame)
            assert masked["visible"] is None and masked["move"] is None
            assert not masked["record"]["moves"]
            assert masked["view"]["board"][cell]==0 and not masked["view"]["units"][17]["hp"]
        assert call("order",red,frame=1,resign=True)["record"]["moves"]==[move]
        print("Forest concealment verified for observer, reconnect and final replay")
        break
    else:
        raise AssertionError("No reachable grove")
    print("MagicDNS, all four rules, seat auth, cancellation, orders and resignation survived restarts")


if not image:
    sys.exit("Pass an executable path or lac-hong:<image-tag>")
with tempfile.TemporaryDirectory() as folder:
    try:
        test()
    finally:
        stop()
        if docker:
            run("docker", "volume", "rm", token)
