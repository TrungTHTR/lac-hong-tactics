"""Compare the corresponding, real-time gallery takes of the two local VN-13 builds."""
from pathlib import Path
import json,sys,subprocess
sys.path.insert(0,'D:/Software/LacHong/media')
from imageio_ffmpeg import get_ffmpeg_exe
out=Path('QA/VN13')
s=out/'studio'
before=Path(sys.argv[1]) if len(sys.argv)>1 else Path('QA/tmp/vn13/prev.mp4')
old=json.loads((s/'original.json').read_text(encoding='utf8'))
new=json.loads((out/'chapters.js').read_text(encoding='utf8').split('=',1)[1].rstrip(';'))
def scenes(ch):
    return {n:(t,ch[i+1][0]-t) for i,(t,n) in enumerate(ch[:-1])}
a,b=map(scenes,(old,new))
kinds=[0,2,3,4,5,6,7,8,9,10,1]
times={}
filters=[]
cursor=0
for i,k in enumerate(kinds):
    name=old[i+2][1]
    aa,bb=a[name],b[name]
    frames=int((min(aa[1],bb[1])-.11)*30)
    times[k]=[cursor/30,(cursor+frames)/30]
    cursor+=frames
    for j,start in enumerate((aa[0],bb[0])):
        filters.append(f'[{j}:v]trim=start={start+.05}:duration={frames/30},setpts=PTS-STARTPTS,crop=1024:720:256:0,scale=800:562[v{i}x{j}]')
    filters.append(f'[v{i}x0][v{i}x1]hstack=inputs=2:shortest=1[part{i}]')
filters.append(''.join(f'[part{i}]' for i in range(len(kinds)))+f'concat=n={len(kinds)}:v=1:a=0,pad=1600:610:0:48:color=0x112326,drawbox=x=799:y=48:w=2:h=562:color=0xc4ae75:t=fill[screen]')
sub=Path('QA/tmp/vn13/labels.ass')
sub.parent.mkdir(parents=True,exist_ok=True)
sub.write_text(r"""[Script Info]
ScriptType: v4.00+
PlayResX: 1600
PlayResY: 610
ScaledBorderAndShadow: yes

[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: Rule,Segoe UI,26,&H008BD1EF,&H008BD1EF,&H00000000,&H00000000,-1,0,0,0,100,100,1,0,1,0,0,5,0,0,0,1

[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
Dialogue: 0,0:00:00.00,0:01:30.00,Rule,,0,0,0,,{\pos(400,24)}TRƯỚC
Dialogue: 0,0:00:00.00,0:01:30.00,Rule,,0,0,0,,{\pos(1200,24)}BẢN CHỈNH SỬA
""",encoding='utf8')
filters.append("[screen]ass=QA/tmp/vn13/labels.ass[finished]")
cmd=[get_ffmpeg_exe(),'-hide_banner','-loglevel','error','-y','-threads','2','-i',str(before),'-threads','2','-i',str(out/'VN13.mp4'),'-filter_complex_threads','2','-filter_complex',';'.join(filters),'-map','[finished]','-an','-c:v','libx264','-preset','veryfast','-threads','3','-crf','17','-pix_fmt','yuv420p','-movflags','+faststart',str(s/'motion.mp4')]
subprocess.run(cmd,check=True)
(s/'motion.js').write_text('const timings='+json.dumps(times)+';',encoding='utf8')
print('Clips',len(times),'Seconds',cursor/30)
