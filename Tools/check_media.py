"""Validate all locally shipped game media, no network requests."""
from pathlib import Path
import hashlib, json, sys
import numpy as np
from PIL import Image
import soundfile as sf
from voices import lines
from imageio_ffmpeg import get_ffmpeg_exe
import subprocess
from zipfile import ZipFile

web=Path('Web')
def check():
    report={}
    for group,files in [
        ("voice",[web/f"voices/{n}-{k}-{i}.ogg" for n,k,i,_,_ in lines()]),
        ("score",[web/f"audio/{stem}.ogg" for stem in ("lobby","opening","match","honour","check","victory","defeat","fireflies","monsoon")])]:
        assert len(files)==(363 if group=="voice" else 9)
        hashes=set()
        durations=[]
        levels=[]; peaks=[]
        for f in files:
            data,sr=sf.read(f)
            assert np.isfinite(data).all() and .015<np.std(data)<.51,f
            assert len(data)/sr>.38 and (len(data)/sr<6 or group=="score"),f
            levels.append(20*np.log10(np.std(data)))
            peaks.append(20*np.log10(np.abs(data).max()))
            hashes.add(hashlib.sha256(data.tobytes()).hexdigest())
            durations.append(len(data)/sr)
        assert len(hashes)==len(files)
        report[group]=dict(unique=len(hashes),shortest=round(min(durations),2),longest=round(max(durations),2))
        if group=="voice":
            assert max(peaks)<0 and min(levels)>-16
            report[group].update(medianRmsDb=round(float(np.median(levels)),2),
                                 lowestRmsDb=round(float(min(levels)),2),peakDb=round(float(max(peaks)),2))
    media=web/"academy"
    for k in range(11):
        with Image.open(media/f"unit-{k}.jpg") as im:
            assert im.size==(740,684)
            im.verify()
    assert len({(media/f"unit-{k}.jpg").read_bytes() for k in range(11)})==11
    report["portraits"]=11
    report["lessons"]=[]
    for n in range(15):
        path=media/f"{n}.webm"
        with Image.open(media/f"{n}.jpg") as im: im.verify()
        r=subprocess.run([get_ffmpeg_exe(),"-v","error","-xerror","-threads","2","-i",str(path),"-filter_threads","1","-vf","fps=3,scale=80:45,format=gray","-f","rawvideo","-"],capture_output=True,check=True)
        sample=np.frombuffer(r.stdout,dtype=np.uint8).reshape((-1,45,80))
        # Detect truncated or static exports, independently of the capture timeline.
        assert len(sample)>=12 and np.std(sample.astype(float),axis=0).mean()>.7,n
        report["lessons"].append(dict(index=n,seconds=round(len(sample)/3,1),bytes=path.stat().st_size))
    if "--packages" in sys.argv:
        for path,base in [("BuildPreview/LacHong-Android-Preview.apk","assets/"),("BuildPreview/LacHong-Windows-x64-Preview.zip","LacHong/Game/")]:
            with ZipFile(path) as package:
                assert package.testzip() is None
                for source in Path("BuildPreview/Game").rglob("*"):
                    if not source.is_file():continue
                    rel=source.relative_to("BuildPreview/Game")
                    assert package.read(base+rel.as_posix())==source.read_bytes(),rel
                    if (web/rel).is_file():assert source.read_bytes()==(web/rel).read_bytes(),rel
            report[Path(path).name]=hashlib.sha256(Path(path).read_bytes()).hexdigest()
    print(json.dumps(report,indent=2))
if __name__=="__main__":
    check()
