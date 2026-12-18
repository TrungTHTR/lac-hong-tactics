"""Exercise air duels on the actual loopback server with isolated SQLite storage."""
from pathlib import Path
import json, os, subprocess, tempfile, time
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

url = "http://127.0.0.1:8766"
def post(**body):
    request = Request(url+"/api/room", json.dumps(body).encode(), {"Content-Type":"application/json"})
    with urlopen(request,timeout=5) as r:
        return json.load(r)

with tempfile.TemporaryDirectory(dir="QA/tmp") as path:
    for restart in (False,True):
        proc = subprocess.Popen(["dotnet","Rooms/bin/Release/net11.0/Rooms.dll"],
            env=dict(os.environ,LACHONG_DATA=str(Path(path).resolve())))
        try:
            for attempt in range(100):
                assert proc.poll() is None
                try:
                    with urlopen(url+"/healthz",timeout=2) as r:
                        if r.status == 200: break
                except URLError: time.sleep(.2)
            assert proc.poll() is None
            if not restart:
                a = post(action="create")
                code = a["code"]
                b = post(action="join",code=code)
                assert a["record"]["captureRevision"]==b["record"]["captureRevision"]==1
                def order(side,frame,unit,pos,op=0):
                    return post(action="order",key=side["key"],code=code,frame=frame,
                                move={"id":unit,"to":pos,"op":op})
                order(a,0,3,51)
                order(b,1,22,84)
                try:
                    order(a,2,3,84,2)
                    raise AssertionError("Stationary air duel accepted")
                except HTTPError as exc:
                    assert exc.code==400
                assert order(a,2,3,84,1)["count"]==3
            else:
                record=post(action="sync",key=b["key"],code=code,frame=-1)["record"]
                assert record["captureRevision"]==1 and len(record["moves"])==3
                assert record["moves"][-1]["op"]==1
                print("Air duel enforced and restored after SQLite restart")
        finally:
            proc.terminate()
            proc.wait()
