"""Original looping night air with short insect trills."""
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfilt

sr=22050
rng=np.random.default_rng(11)
n=sr*14
wind=sosfilt(butter(2,[160,920],btype="bandpass",fs=sr,output="sos"),rng.normal(size=n))
x=.048*wind/np.std(wind)
for pitch,interval,start in [(3480,2.16,.45),(4830,1.51,1.32),(2770,3.09,.1)]:
    for sec in np.arange(start,13.4,interval):
        t=np.arange(int(.48*sr))/sr
        a=int(sr*sec)
        wave=np.sin(2*np.pi*(pitch*t+13*np.sin(4*t)))
        x[a:a+len(t)]+=.057*wave*np.hanning(len(t))*np.maximum(0,np.sin(2*np.pi*23*t))**2
x[:900]*=np.linspace(0,1,900)
x[-900:]*=np.linspace(1,0,900)
sf.write(Path("Web/audio/fireflies.ogg"),x,sr,subtype="VORBIS")
