"""Validate the actual decoded doctrine lines and WebGL staging copy."""
import json,hashlib
import soundfile as sf
import numpy as np
from pathlib import Path
report=[]
for path in sorted(Path("Web/voices").glob("order-*.ogg")):
    x,s=sf.read(path)
    assert x.ndim==1 and np.isfinite(x).all() and .35<len(x)/s<7 and np.max(abs(x))<=.94 and np.std(x)>.14,path
    assert (Path("Build/voices")/path.name).read_bytes()==path.read_bytes()
    report.append(dict(file=path.name,duration=round(len(x)/s,3),sr=s,rms_db=round(20*np.log10(x.std()),2),
                       peak_db=round(20*np.log10(np.max(abs(x))),2),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
assert len(set(a["sha256"] for a in report))==len(report)==22
print(len(report),'unique voices',set(a['sr'] for a in report),min(a["rms_db"] for a in report),max(a["rms_db"] for a in report))
Path("QA/VN15B/voices.json").write_text(json.dumps(report,indent=2)+chr(10),'utf8')
