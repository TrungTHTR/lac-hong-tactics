"""Encode the six new primary orders from vn15b.cjs with their local voice cues."""
from pathlib import Path
import subprocess, json, bisect
import numpy as np
import soundfile as sf
from imageio_ffmpeg import get_ffmpeg_exe
folder=Path("QA/tmp/cues15")
video=Path("QA/VN15B/Highlights.mp4")
fps=24
samples=[]
frames=[]
for n in (3,5,6,8,9,10):
    clip=json.loads((folder/f"{n}.json").read_text())
    names,times=zip(*clip["list"])
    start=clip["audio"]
    assert -.3<start<times[-1],(n,start,times[-1])
    cue,sr=sf.read(f"Web/voices/order-{n}-1.ogg")
    assert cue.ndim==1
    size=round(max(times[-1],start+len(cue)/sr+.2)*fps)
    buf=np.zeros(round(sr*size/fps))
    i=max(0,round(start*sr))
    buf[i:i+len(cue)]=cue
    samples.append(buf)
    frames.extend(names[max(0,bisect.bisect_right(times,j/fps)-1)] for j in range(size))
    print(n,len(times),size,start)
wave=folder/"voice.wav"
sf.write(wave,np.concatenate(samples),sr)
cmd=[get_ffmpeg_exe(),"-y","-v","error","-f","image2pipe","-framerate",str(fps),"-c:v","mjpeg","-i","pipe:0","-i",str(wave),"-vf","scale=1280:720:out_range=tv","-c:v","libx264","-preset","veryfast","-threads","3","-crf","18","-pix_fmt","yuv420p","-c:a","aac","-b:a","128k","-movflags","+faststart",str(video)]
with subprocess.Popen(cmd,stdin=subprocess.PIPE) as proc:
    for frame in frames:proc.stdin.write((folder/frame).read_bytes())
    proc.stdin.close()
    assert proc.wait()==0
subprocess.run([get_ffmpeg_exe(),"-v","error","-xerror","-i",str(video),"-map","0:v","-map","0:a","-f","null","-"],check=True)
print(video,len(frames)/fps,video.stat().st_size)
