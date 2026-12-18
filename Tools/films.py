"""Resample actual WebGL screencasts on their wall clock and package locally."""
from pathlib import Path
import json,bisect,shutil,subprocess,sys
from imageio_ffmpeg import get_ffmpeg_exe
work=Path("QA/tmp/academy")
out=Path("Web/academy")
for i in map(int,sys.argv[1:] or range(15)):
    frames,stamp=zip(*json.loads((work/f"{i}.json").read_text()))
    assert len(frames)>10 and 4<stamp[-1]<60
    fps=24
    with subprocess.Popen([get_ffmpeg_exe(),"-v","error","-y","-f","image2pipe","-framerate",str(fps),"-c:v","mjpeg","-i","pipe:0","-an","-vf","scale=960:540:out_range=tv","-pix_fmt","yuv420p","-c:v","libvpx","-deadline","realtime","-cpu-used","6","-threads","4","-crf","22","-b:v","1600k",str(out/f"{i}.webm")],stdin=subprocess.PIPE) as proc:
        for f in range(round(stamp[-1]*fps)):
            index=max(0,bisect.bisect_right(stamp,f/fps)-1)
            proc.stdin.write((work/frames[index]).read_bytes())
        proc.stdin.close()
        assert proc.wait()==0
    shutil.copyfile(work/frames[bisect.bisect_right(stamp,.69)],out/f"{i}.jpg")
    print(i,len(frames),round(stamp[-1],2),(out/f"{i}.webm").stat().st_size,flush=True)
