"""Package a Unity screencast using its captured timestamps at 30fps."""
import sys,bisect,subprocess,json,math
from pathlib import Path
sys.path.insert(0,'D:/Software/LacHong/media')
from imageio_ffmpeg import get_ffmpeg_exe
vn14='--vn14' in sys.argv
ordnance='--sortie' in sys.argv
tmp=Path('QA/tmp/vn14/film' if vn14 else 'QA/tmp/vn13/sortie' if ordnance else 'QA/tmp/vn13')
frames,times,titles=zip(*json.loads((tmp/'film.json').read_text(encoding='utf8')))
def stamp(sec):
    n=round(sec*1000)
    return f'00:{n//60000:02}:{n//1000%60:02},{n%1000:03}'
parts=[]
chapters=[]
t=0
for i,name in enumerate(titles):
    if i+1<len(titles) and titles[i+1]==name:continue
    chapters.append((round(t,3),name))
    label=name if vn14 else 'VN-13   •   '+name
    parts.append(f'{len(parts)+1}\n{stamp(t)} --> {stamp(times[i]+.01)}\n{label}\n')
    t=times[i]+.01
(tmp/'chapters.srt').write_text('\n'.join(parts),encoding='utf8')
cmd=[get_ffmpeg_exe(),'-hide_banner','-loglevel','error','-y','-f','image2pipe','-vcodec','mjpeg','-r','30','-i','-',
 '-vf',f"subtitles={tmp.as_posix()}/chapters.srt:force_style='FontName=Segoe UI,FontSize=10,Bold=1,PrimaryColour=&H00DAF3FF,OutlineColour=&H400F1614,BorderStyle=3,Outline=3,Alignment=7,MarginL=14,MarginV=14'",
 '-pix_fmt','yuv420p','-vcodec','libx264','-threads','4','-crf','23' if ordnance else '17','-preset','veryfast','-movflags','+faststart','QA/VN14/preview.mp4' if vn14 else 'QA/VN13/sortie.mp4' if ordnance else 'QA/VN13/VN13.mp4']
with subprocess.Popen(cmd,stdin=subprocess.PIPE) as proc:
    for i in range(math.ceil(times[-1]*30)):
        n=max(0,bisect.bisect_right(times,i/30)-1)
        proc.stdin.write((tmp/frames[n]).read_bytes())
    proc.stdin.close()
    assert proc.wait()==0
if not (vn14 or ordnance): Path('QA/VN13/chapters.js').write_text('const chapters='+json.dumps(chapters,ensure_ascii=False)+';', encoding='utf8')
print(len(parts),'scenes',len(frames),'captures',times[-1],'seconds')
