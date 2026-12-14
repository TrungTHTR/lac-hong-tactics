"""Original seamless rain bed. Seeded band-limited noise and impulse drops."""
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import butter,sosfilt

sr=22050
rng=np.random.default_rng(120)
n=sr*16
t=np.arange(n)/sr
def noise(lo,hi):
    a=sosfilt(butter(2,[lo,hi],btype="bandpass",fs=sr,output="sos"),rng.normal(size=n))
    return a/np.std(a)
x=noise(85,470)*.045+noise(1400,6800)*.027
x*=.89+.09*np.sin(np.pi*t/4)+.07*np.sin(np.pi*t*.75)
u=np.arange(640)/sr
for i in range(2100):
    k=rng.integers(n-len(u))
    x[k:k+len(u)]+=np.sin(2*np.pi*u*(rng.uniform(420,2700)+u*12000))*np.exp(-184*u)*rng.uniform(.03,.11)
a=np.linspace(0,1,2*sr)
x[:2*sr]=np.sqrt(a)*x[:2*sr]+np.sqrt(1-a)*x[-2*sr:]
sf.write(Path("Web/audio/monsoon.ogg"),x[:-2*sr],sr,subtype="VORBIS")
