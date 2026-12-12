import numpy as np
from PIL import Image
from pathlib import Path
p=Path('Assets/Resources');p.mkdir(exist_ok=True)
colors='1c252a 39444a 829697 d5d6cb b28252 e4b481 703b2d 362929 ffc246 f9f0cc b33022 3589aa 163b4e 826144 4f593b dfe7df 63794c 8b9364 75765b a29874 5a6556 818872 69745b a7ab80 5a6459 889181 7e7966 a89d83 586952 81986d 536266 86999a 565e50 848973 847055 b79879 69644d ab9f71 577067 739480'.split()
rng=np.random.default_rng(31); a=np.zeros((1024,1024,3))
for i,v in enumerate(colors):
 y,x=divmod(i,8)
 base=np.array(list(bytes.fromhex(v)))
 m=rng.standard_normal((16,16)).repeat(8,axis=0).repeat(8,axis=1)
 t=rng.normal(0,5,(128,128))+(m>0.8)*10-(m<-.8)*8
 a[y*128:y*128+128,x*128:x*128+128]=base+t[:,:,None]
Image.fromarray(np.clip(a,0,255).astype('uint8')).save(p/'Patina.png')
