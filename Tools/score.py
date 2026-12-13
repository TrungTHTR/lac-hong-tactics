"""Original VN-08 instrumental cues. Run with numpy, scipy and soundfile."""
from pathlib import Path
import numpy as np
import subprocess, imageio_ffmpeg
from scipy.signal import butter, sosfilt, fftconvolve
root=Path(__file__).resolve().parents[1]/"Web/audio"
sr=32000
rng=np.random.default_rng(1076)
def band(x,lo,hi):
    return sosfilt(butter(2,[lo,hi],btype="band",fs=sr,output="sos"),x)
def cue(name,bpm,bass,tune,style):
    beat=60/bpm
    n=round(sr*beat*4*len(bass))
    mix=np.zeros((n,2))
    def put(pos,x,gain,pan):
        start=round(pos*beat*sr)%n
        stereo=x[:,None]*gain*np.sqrt([1-pan,1+pan])
        stop=min(n-start,len(x))
        mix[start:start+stop]+=stereo[:stop]
        mix[:len(x)-stop]+=stereo[stop:]
    def note(at,m,dur,sound,amp,pan=0):
        t=np.arange(int((dur*beat+.38)*sr))/sr
        freq=440*2**((m-69)/12)
        phase=2*np.pi*freq*t+.039*np.sin(32*t)
        if sound=='pluck':
            sig=sum(np.sin(phase*h*(1+.00014*h*h))*np.exp(-(3+h*.8)*t)/h**.79 for h in range(1,10))
            sig+=band(rng.normal(size=len(t)),900,4500)*np.exp(-88*t)*.25
            attack=.003
        elif sound=='silk':
            sig=sum(np.sin(phase*k+np.sin(31*t)*k*.1)/k**1.53 for k in range(1,5))
            sig+=band(rng.normal(size=len(t)),1700,3900)*.053
            attack=.065
        else:
            attack=.055 if sound=='brass' else .135
            sig=np.zeros_like(t)
            for off in [-.004,.001,.004]:
                sig+=sum(np.sin(phase*(1+off)*h+.31)*np.exp(-h*(.20 if sound=="brass" else .39))/h**.58 for h in range(1,10))/3
            sig*=.86+.14*np.sin(6*t)
        env=(1-np.exp(-t/attack))*np.exp(-np.maximum(t-dur*beat,0)*15)
        put(at,sig*env,amp,pan)
    def drum(at,vol,high=False):
        t=np.arange(sr)/sr
        f=118 if high else 62
        x=np.sin(2*np.pi*f*t-4*np.exp(-44*t))*np.exp(-6*t)
        x+=.54*np.sin(f*2*np.pi*1.55*t)*np.exp(-11*t)
        x+=band(rng.normal(size=sr),120,1850)*np.exp(-30*t)*1.32
        put(at,x*np.minimum(1,t*600),vol,.24 if high else -.18)
    for bar,base in enumerate(bass):
        at=bar*4
        note(at,base,3.9,'strings',.35,-.15)
        note(at,base+19,3.8,'strings',.19,.48)
        note(at,base+12,3.6,'strings',.25,-.46)
        for j,k in enumerate([12,19,24,31,24,19,24,19]):
            note(at+j/2,base+k,.6,"pluck",.23 if j%2==0 else .14,(-1)**bar*.36)
        for j in [0,2.5] if style<2 else [0,1.5,2,3.5]:
            drum(at+j,.32 if j else .6)
        if style>0:
            for j in ([1,3,3.75] if bar%2 else [1,3]):
                drum(at+j,.25,True)
        if bar%4==0:
            t=np.arange(2*sr)/sr
            put(at,band(rng.normal(size=len(t)),4300,11000)*np.exp(-3*t),.14,.28)
            put(at,sum(np.sin(2*np.pi*98*r*t)*np.exp(-r*t) for r in [1,1.54,2.18,2.94,4.2]),.1,-.28)
        phrase=tune[bar%len(tune)]
        for j,m in enumerate(phrase):
            if m==0: continue
            length=next((k-j for k in range(j+1,len(phrase)) if phrase[k]),len(phrase)-j)
            note(at+j*.5,m,.45*length,'brass' if style>0 else 'silk',.36,-.05)
            if style>0: note(at+j*.5,m+12,.43*length,'silk',.119,.22)
    for c in [0,1]:
        t=np.arange(sr)/sr
        impulse=rng.normal(size=sr)*np.exp(-5*t)*.006
        impulse[:700]=0
        room=fftconvolve(mix[:,c],impulse)
        mix[:,c]+=room[:n]
        mix[:len(room)-n,c]+=room[n:]
    mix=np.tanh(.88*mix)
    mix*=.9/np.max(abs(mix))
    assert np.isfinite(mix).all()
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),"-loglevel","error","-y","-f","f32le","-ar",str(sr),"-ac","2","-i","pipe:0","-c:a","libvorbis","-q:a","4",str(root/(name+".ogg"))],input=mix.astype("<f4").tobytes(),check=True)
    print(name,round(n/sr,2),round(np.std(mix),3))
a=[[62,0,69,0,72,69,67,0],[65,0,67,69,0,0,62,0],[65,0,72,0,74,0,72,69],[67,0,65,0,62,0,0,0]]
b=[[69,0,69,72,74,0,77,0],[74,72,69,0,67,0,65,0],[67,0,72,0,74,0,69,67],[65,0,62,0,62,0,0,0]]
cue("lobby",96,[38,34,41,36,38,34,36,38],a+b,1)
cue("opening",108,[38,36,34,38],b,1)
cue("match",112,[38,41,36,38,34,36,33,38],a+[[62,0,0,0,69,0,0,0],[67,0,65,0,60,0,0,0],b[2],a[3]],0)
cue("check",120,[33,34,33],[[69,0,69,0,70,0,0,0],[70,69,67,65,70,0,0,0],[69,0,0,0,57,0,0,0]],2)
cue("honour",104,[38,43,38],[[62,0,67,69,74,0,0,0],[79,0,77,74,72,0,69,0],[74,0,0,0,0,0,0,0]],1)
cue("victory",106,[41,36,34,41],[[65,0,69,72,77,0,0,0],[76,0,72,0,67,0,0,0],[70,0,74,77,79,0,0,0],[77,0,0,0,0,0,0,0]],1)
cue("defeat",66,[38,34,33,38],[[74,0,0,72,69,0,0,0],[65,0,62,0,0,0,0,0],[64,0,0,0,61,0,0,0],[62,0,0,0,0,0,0,0]],0)
