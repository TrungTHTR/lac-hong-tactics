"""Exercise capture rules on the actual loopback server with isolated SQLite storage."""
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
                def cell(label):
                    return (int(label[1:])-1)*11 + ord(label[0])-ord("a")
                rooms=[]
                for name,red,move,blue,defense in [
                    ("Air duel",3,"h5",22,"h8"),
                    ("Ship duel",2,"b5",21,"b7"),
                    ("Coast",2,"b6",34,"c7"),
                    ("Artillery across a screen",7,"d4",35,"d7"),
                ]:
                    a = post(action="create")
                    code = a["code"]
                    b = post(action="join",code=code)
                    assert a["record"]["captureRevision"]==b["record"]["captureRevision"]==2
                    def order(side,frame,unit,pos,op=0):
                        return post(action="order",key=side["key"],code=code,frame=frame,
                                    move={"id":unit,"to":cell(pos),"op":op})
                    order(a,0,red,move)
                    order(b,1,blue,defense)
                    try:
                        order(a,2,red,defense,2)
                        raise AssertionError(name+" allowed stationary fire")
                    except HTTPError as exc:
                        assert exc.code==400
                    assert order(a,2,red,defense,1)["count"]==3
                    rooms.append((name,b,cell(defense)))
            else:
                for name,b,target in rooms:
                    record=post(action="sync",key=b["key"],code=b["code"],frame=-1)["record"]
                    assert record["captureRevision"]==2 and len(record["moves"])==3
                    assert record["moves"][-1]["op"]==1 and record["moves"][-1]["to"]==target
                    print(name+" enforced and restored after SQLite restart")
        finally:
            proc.terminate()
            proc.wait()
