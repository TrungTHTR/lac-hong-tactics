from pathlib import Path
import numpy as np, wave
p=Path("Web/audio");p.mkdir(parents=True,exist_ok=True)
sr=22050
rng=np.random.default_rng(1076)
def save(name,x):
 with wave.open(str(p/(name+'.wav')),'wb') as w:
  w.setparams((1,2,sr,0,'NONE','NONE'));w.writeframes((np.clip(x,-1,1)*30000).astype('<i2').tobytes())
def tone(f,t):return np.sin(2*np.pi*f*t)
def noise(t,n):return np.convolve(rng.normal(size=len(t)),np.ones(n)/np.sqrt(n),'same')
def burst(t,tau):return np.minimum(1,t*160)*np.exp(-t/tau)*np.minimum(1,(t[-1]-t)*70)
for k,f in enumerate([392,165,294,349,262,82,98,220,147,440,110]):
 for m in range(3):
  h=f*(.98+.02*m)
  for i,d in enumerate([.31,.65,.55,.37,.86]):
   t=np.arange(int(sr*d))/sr;b=noise(t,7+k);s=tone(h,t)
   if i==0:x=(.5*s+.3*tone(1.5*h,t)+.18*tone(3*h,t))*burst(t,.087)
   if i==1:
    if k in [0,2,3,4]:x=.55*np.exp(-22*(t%.3))*(b*.46+tone(h*.48,t))
    elif k==9:x=.35*(tone(h*(1+t*.14),t)+.32*b)*np.sin(t*np.pi/d)
    elif k==10:x=(.13*b+.32*s)*(.8+.2*tone(4,t))
    else:x=(.28*s+.12*b+.12*tone(h*.5,t))*(.7+.3*tone(12+k,t))
    x*=burst(t,1.2)
   if i==2:x=(.36*tone(h/(1+4*t),t)+.26*b+.22*tone(h*2,t))*burst(t,.137)
   if i==3:x=(.23*noise(t,3)+.5*tone(h*1.25,t))*burst(t,.061)
   if i==4:x=(.24*b+.44*tone(h*.6/(1+t),t))*burst(t,.237)
   save(f'{k}-{i}-{m}',x)
for i,h in enumerate([523,392,659,294,784]):
 for m in range(3):
  t=np.arange(sr//2)/sr;save(f'11-{i}-{m}',(.24*tone(h+m*4,t)+.23*tone(1.5*h,t))*burst(t,.1))
# Re-render the action cues with independent noise so edits leave the score unchanged.
score_rng=rng
for k in range(11):
 for v in range(3):
  rng=np.random.default_rng(1076+31*k+v)
  t=np.arange(int(sr*1.16))/sr
  low=noise(t,136)
  grit=noise(t,13)
  bend=1+.04*(v-1)+.011*k
  if k in (0,2,3,4):
   # Soft clothing rustle followed by contact with the ground.
   u=np.maximum(0,t-.48)
   x=.075*grit*np.sin(np.pi*np.minimum(1,t/.57))**2
   x+=(.26*low+.23*tone(81*bend/(1+u),u))*burst(u,.103)
  else:
   x=.29*low*burst(t,.36)+.17*grit*burst(t,.15)
   x+=.42*tone(bend*(51*t+.93*(1-np.exp(-34*t))),1)*burst(t,.26)
   for j in range(9):
    u=np.maximum(0,t-rng.uniform(.12,.72))
    x+=(.08*grit+.08*tone(rng.uniform(480,1360),u))*burst(u,.023)
   x=.89*np.tanh(x*1.4)
  save(f'{k}-4-{v}',x)
  if k in (7,8,9):
   t=t[:int(.67*sr)]
   x=np.zeros_like(t)
   for j in range({7:4,8:1,9:2}[k]):
    u=np.maximum(0,t-j*(.074 if k==7 else .15))
    hiss=noise(t,6)
    if k==7:x+=(.36*hiss+.33*tone(241*bend/(1+7*u),u))*burst(u,.036)
    else:x+=(.11*hiss+.15*noise(t,32)+.14*tone((660+32*k)*bend/(1+1.8*u),u))*burst(u,.22)
   save(f'{k}-2-{v}',.93*np.tanh(x))
rng=score_rng
for loop in ['lobby','match','ambient']:
 t=np.arange(sr*24)/sr;x=noise(t,120)*.032*(.65+.28*tone(.25,t))
 if loop!='ambient':
  for j in range(48):
   f=[146.832,110,130.81,98][j//12];a=int(j*.5*sr);b=min(len(t),a+sr*4);u=t[:b-a]
   h=f*[2,3,4,3,5,6,4,3][j%8]
   x[a:b]+=(tone(h,u)+.35*tone(h*2.003,u))*.087*burst(u,.62)
   if j%4==0:x[a:b]+=.15*(tone(f/2,u)+.28*tone(f,u))*burst(u,1.15)
   if loop=='match':x[a:b]+=(.23*tone(58/(1+u),u)+.04*noise(u,10))*burst(u,.094)
 save(loop,x*np.minimum(1,np.minimum(t,24-t)*3))
