"""Original faction art for the shared VN-06 skeleton. Dimensions are in Blender units."""
import numpy as np
from math import exp, sin, cos, pi, tau
from mathutils import Vector
from vietnam import Sculpt,swatches
import vn_surface

# art direction, dyes, hair, portrait tint, jaw/cheek/nose/brow, cap skew,
# hull width / cabin height / wing sweep / deck flare, accessory family.
profiles={
'usa':('Mesa','74664f a89975 cead79 414844 707961 c6ac80 314353 7c8877 9b3931 67543a','483125','d59972',(1.14,1,.007,.002,.01), (1.06,.94,-.22,1.09),0),
'soviet_union':('Taiga','3f5036 757752 b09756 503629 736140 4d5e31 513523 687153 982620 512c21','49332b','ca8969',(1.07,1.09,.011,-.002,-.05),(.99,.88,.16,1.04),1),
'united_kingdom':('Heather','454939 817854 b38958 63583a 464b28 745f40 293741 656f5e 731a37 654739','8c552f','b57455',(.90,.99,.009,.004,.095),(1.04,1.04,-.12,.98),2),
'germany':('Basalt','394348 63736e 9eac95 403e33 676954 324337 25343c 465957 292d32 30393c','ab8251','dfaa84',(1.12,.96,.002,-.003,-.026),(1.1,.93,.05,1.1),3),
'france':('Mistral','34485e 617990 8fada7 474933 9e865f 475547 1f3147 517288 23569a 363f50','211b19','9e6045',(.93,1.06,.006,.001,-.106),(.94,1.05,.25,.91),4),
'china':('Jade','35594e 678873 9dba8b 4e573d 365148 4f7659 344c59 517873 b62221 763c2d','231e1c','c1855c',(1.05,1.13,-.001,-.005,.032),(1.02,1.1,.12,1.06),5),
'japan':('Kiri','3b4441 797d67 b8ad8a 474c40 726956 525743 344255 72818b a73239 454047','18171a','d19c79',(.89,.95,-.003,.002,-.008),(.91,1.13,.33,.94),6),
'south_korea':('Han','384d55 687c7c a6b1a6 444b51 576660 4e6260 33384a 466172 375eae 242e38','252028','cf9268',(.98,1.08,.003,.006,.018),(1.08,1.03,-.31,.97),7),
'india':('Monsoon','81613d b3894f d3ad69 5b4d33 807343 967846 514a40 8e8363 af471a 533326','201815','985933',(1.02,.98,.012,-.001,.068),(.96,1.14,-.04,1.13),8),
'israel':('Negev','8a815d b1a273 d9c890 696244 71684d 958758 514d37 9c956e 365f87 4c5042','392920','be7d52',(.96,1.02,.014,.003,-.066),(1.12,.87,.21,1.02),9)
}
names='Commander Base Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy'.split()
humans=(0,2,3,4)
def rgb(s):return np.array(list(bytes.fromhex(s)))/255

def banner(n,x,y):
    """Woven national insignia, designed to read at miniature scale."""
    red,blue,white,amber='bd2936','193c78','eee9da','ffca45'
    field=np.zeros((*x.shape,3))
    def dye(mask,color):field[mask]=rgb(color)
    def star(a,b,r,color):
        t=(np.arctan2(x-a,y-b)+pi/5)%(tau/5)-pi/5
        dye(np.hypot(x-a,y-b)*np.cos(pi*.4-np.abs(t)) < r*.309,color)
    dye(x==x,white)
    if n==0:
        dye(((y+.5)*13).astype(int)%2==0,red)
        dye((x<-.07)&(y>-.04),blue)
        for j in range(5):
            for k in range(7):dye((x+.704-.095*k)**2+(y-.014-.106*j)**2<.00062,white)
    elif n==1:
        dye(x==x,'b01f23')
        a=x+.47;b=y-.21
        dye(((a*a+b*b<.016)&((a-.046)**2+(b-.049)**2>.012))|((abs(a+b)<.031)&(abs(a)<.14))|((abs(a-b+.125)<.04)&(a<.02)&(a>-.142)),amber)
        star(-.47,.41,.057,amber)
    elif n==2:
        dye(x==x,blue)
        diag=abs(abs(y)-abs(x)/1.5)
        dye(diag<.11,white);dye(diag<.039,red)
        dye((abs(x)<.174)|(abs(y)<.161),white);dye((abs(x)<.103)|(abs(y)<.094),red)
    elif n==3:
        dye(y>1/6,'11151a');dye(abs(y)<=1/6,red);dye(y< -1/6,amber)
    elif n==4:dye(x<-.25,blue);dye(x>.25,red)
    elif n==5:
        dye(x==x,'c22624');star(-.49,.243,.171,amber)
        for a,b in [(-.26,.419),(-.16,.315),(-.16,.165),(-.26,.055)]:star(a,b,.056,amber)
    elif n==6:dye(x*x+y*y<.091,red)
    elif n==7:
        d=x*x+y*y
        dye(d<.067,blue)
        dye((d<.067)&(y>-.11*np.sin(x*12)),red)
        for q in (-1,1):
            for r in (-1,1):
                a=q*x-.427;b=r*y-.274
                for j in range(-1,2):
                    bar=(abs(.84*a+.54*b-.063*j)<.022)&(abs(.54*a-.84*b)<.124)
                    if (q,r)==(1,-1) or (q==r and (j==0)==(q<0)):bar&=abs(.54*a-.84*b)>.018
                    dye(bar,'181e26')
    elif n==8:
        dye(y>1/6,'ed8329');dye(y< -1/6,'267443')
        d=np.hypot(x,y)
        dye((abs(d-.142)<.014)|((d<.14)&(np.cos(24*np.arctan2(x,y))>.55)),blue)
    else:
        dye(abs(abs(y)-.355)<.058,blue)
        for q in (-1,1):
            dye(abs(np.maximum(-q*y,.866*abs(x)+.5*q*y)-.117)<.019,blue)
    return field

def palette(tag,path,finish=None):
    _,paint,hair,tint,face,hull,n=profiles[tag]
    cols=swatches.copy()
    for c,v in zip([9,10,11,12,13,29,24,25,22,28],paint.split()):cols[c]=v
    cols[16]=hair
    cols[8]=(rgb(cols[9])*.56*255).astype('uint8').tobytes().hex()
    cols[26]=((rgb(cols[25])*.59+.291)*255).astype('uint8').tobytes().hex()
    for ix in [17,18,19,20]:
        cols[ix]=(np.clip(rgb(cols[ix])*rgb(tint)/rgb('bf8055'),0,1)*255).astype('uint8').tobytes().hex()
    def customize(image):
        image[1024:]*=rgb(tint)/rgb('bf8055')
        y,x=np.mgrid[:256,:256]
        # Dedicated inset atlas cell for all textile patches and painted markings.
        image[768:1024,1792:]=banner(n,(x-128)/150,(y-128)/225)
        rng=np.random.default_rng(901+n)
        for index in (9,10,29,25):
            i,j=divmod(index,8)
            tex=image[256*i:256*i+256,256*j:256*j+256]
            m=vn_surface.noise(rng,256,5+n%5)+vn_surface.noise(rng,256,27)*.41
            if n in (0,5,7):m=np.repeat(np.repeat(m[::6,::8],6,axis=0),8,axis=1)[:256]
            if n in (2,6,8):m+=.6*np.sin(y*.134+x*.04+2*m)
            tex+=np.where(m>.75,.088,np.where(m<-.82,-.118,0))[:,:,None]
        from vn07 import complexion
        complexion(image,n+1,clean_militia=finish is not None)
        if finish:finish(image,cols)
    vn_surface.generate(path,cols,customize)

class Cast(Sculpt):
    def __init__(self,lod,kind,tag):
        super().__init__(lod,kind)
        _,_,_,_,self.portrait,self.hull,self.country=profiles[tag]
        self.badges=[]
    def badge(self,x,y,z,w,h,front=True):
        start=len(self.v)
        self.solid((x,y,z),(w,.003,h) if front else (w,h,.003),21,cut=0,bevel=0)
        self.badges.append((start,len(self.v),x,y,z,w,h,front))
    def star(self,p,r,mat=23,front=False):
        self.badge(*p,r*2.03,r*1.36,front)
    def patch(self,x,y,z,w,h):
        self.solid((x,y,z),(w,.012,h),1,cut=0,bevel=0)
        self.badge(x,y-.007,z,w*.99,h*.98)
        if self.kind==1 and z>2:self.badge(x,y+.007,z,w*.99,h*.98)
    def build(self,name):
        mesh,bones=super().build(name)
        layer=mesh.uv_layers[0].data
        for loop in mesh.loops:
            u,v=layer[loop.index].uv
            if .375<=v<.5 and u>=.875:layer[loop.index].uv=(u-.25,v)
            if loop.vertex_index in self.decals:layer[loop.index].uv=self.decals[loop.vertex_index]
        return mesh,bones
    def tailor(self):
        n,k=self.country,self.kind
        self.decals={}
        for a,b,x,y,z,w,h,front in self.badges:
            for i in range(a,b):
                p=self.v[i]
                self.decals[i]=((7.5+.877*(p.x-x)/w)/8,(3.5+.877*((p.z-z) if front else (p.y-y))/h)/8)
        box=self.solid
        self.anchor='Root'
        if k in humans:
            jaw,wide,bridge,brow,skew=self.portrait
            shape=n%5
            self.anchor='Head'
            # Cut of the crown, woven band, or offset beret rim.
            if k in (0,3):
                if self.mid:
                    self.loft([(1.77,.219,.239),(1.80,.237,.255),(1.828,.173,.205,skew*.27,0)],(9,12,22,8,24)[shape],n=10,power=(.58,.82,.94,.51,.79)[shape])
            elif self.mid:
                for q in (-1,1):
                    if shape in (0,3):
                        box((q*.085,-.039,1.782),(.052,.125,.039),10,(.09,q*.42,0),cut=.41,bevel=0)
                    elif shape==1:
                        box((q*.116,.022,1.72),(.026,.103,.084),12,cut=.42,bevel=0)
                    elif shape==2:
                        box((q*.066,-.105,1.737),(.093,.065,.018),13,(.09,0,q*.44),bevel=0)
                    else:
                        box((q*.111,-.018,1.738),(.025,.093,.044),22 if shape==4 else 11,bevel=0)
            if self.mid:
                self.anchor='Body'
                # Distinctive plackets, shoulder piping, scarf or straps.
                for q in (-1,1):
                    if n in (1,2,4,8):
                        box((q*.068,-.099,1.489),(.139,.047,.043),[9,14,22,10,24,9,10,8,11,13][n],(.08,q*.37,q*.48),bevel=0)
                    elif k!=0:
                        box((q*.126,-.15,1.307),(.033,.048,.199),[13,12,10,8,11,10,14,24,11,13][n],(.02,q*.064,q*.28),bevel=0)
                    else:
                        box((q*.11,-.097,1.454),(.117,.031,.019),23,(0,q*.18,q*.38),bevel=0)
            for idx,p in enumerate(self.v):
                x,y,z=p
                if z>1.542:
                    # Continuous deformation on skull, eyelids, brows, lips and hair.
                    cheek=exp(-((z-1.658)/.057)**2)
                    chin=exp(-((z-1.595)/.031)**2)
                    front=min(1,max(0,-y*13))
                    p.x*=1+(jaw-1)*chin+(wide-1)*cheek
                    p.y-=front*(bridge*exp(-(x/.024)**2-((z-1.648)/.029)**2)+.007*sin(n+2*k)*chin)
                    p.z+=front*(brow*exp(-((z-1.682)/.017)**2)+.005*cos(2*n+k)*chin)
                    if z>1.717:
                        t=min(1,(z-1.717)/.105)
                        p.x+=skew*t*t*(.43 if k in (0,3) else .11)
                        p.x*=1+(.085*cos(n*2)-.03)*t
                        p.z+=t*(.012*sin(n*3+k)+skew*x)
                if y>.161 and 1.03<z<1.56:
                    p.y+=min(1,(y-.161)/.15)*.041*cos(n+k)
            # Graphic prop variants retain the authored palm anchors and effect locator.
            for i in self.bones['Carry']:
                p=self.v[i]
                u=-p.y-.32
                if u<-.055:
                    t=min(1,(-u-.055)*5)
                    p.y+=.075*t*(.5+.49*sin(n*1.68))
                    p.z+=t*((p.z-1.24)*(.36*cos(n*1.4))+.037*sin(n*2.47))
                elif .06<u<.26 and p.z<1.21:
                    t=min(1,(1.21-p.z)/.14)
                    p.y+=t*(.057*sin(n*2.1)+.028)
                    p.z+=t*.036*(1+cos(n))
            for i,poly in enumerate(self.f):
                if self.c[i]==28 and k in humans:self.c[i]=(14,28,9,2,24,28,1,24,13,8)[n]
            return
        width,height,sweep,flare=self.hull
        if k<=8 and k!=1:
            # Change silhouette of side luggage and the segmented running skirts.
            for q in (-1,1):
                count=(3,2,4,5,3,4,3,5,2,4)[n]
                for j in range(count):
                    y=(j-(count-1)*.5)*1.87/count
                    h=(.175,.12,.101,.25,.196,.215,.125,.154,.216,.27)[n]
                    box((q*.799,y,.664),(.121,1.73/count,h),[13,9,12,10,24,8,9,25,14,13][n],(0,q*.15,0),cut=.35,bevel=.16 if self.mid else 0)
                    if self.mid:
                        for a in (-1,1):
                            box((q*.803,y+a*.52/count,.664+h*.47),(.107,.025,.026),2,(0,q*.15,0),bevel=0)
        elif k==9:
            for q in (-1,1):
                d=(.19,.04,.26,.12,.08,.185,.052,.23,.153,.11)[n]
                box((q*1.51,.854,.48+d*.26),(.056,.224,d),22,(.35,.28*q,0),cut=.36)
        elif k==10:
            for q in (-1,1):
                for j in range(2+n%4):
                    box((q*.49,.76+.129*j,.4),(.13,.109,.154),26 if j%2 else 25,cut=.39)
                if self.mid:
                    box((q*.428,-.221,1.17),(.154,.54,.041),22,trim=4)
        elif k==1:
            for q in (-1,1):
                box((q*.806,-.827,.636),(.123+.031*(n%4),.12,.794),9,trim=11)
                box((q*.806,-.837,1.025),(.248,.16,.073),22)
            self.loft([(1.486,1.32,1.15,0,.153),(1.53+.014*(n%5),.99-.153*(n%4),.79,0,.153)],10,n=4+2*(n%4),power=.51,smooth=False)
        for p in self.v:
            x,y,z=p
            if k==9:
                span=max(0,min(1,(abs(x)-.29)/1.23))
                p.y+=span*sweep
                p.x*=1+(width-1)*span
                p.z+=span**2*(height-1)*1.39
                if z>.6:p.z+=max(0,z-.6)*(flare-1)*1.77
            elif k==10:
                p.x*=flare
                p.z+=max(0,z-.54)*(height-1)
                p.y+=max(0,z-.87)*sweep*.46
            elif k==1:
                p.x*=width
                p.y*=flare
                p.z*=height
            else:
                p.x*=width
                p.y+=max(0,z-.67)*sweep*.42
                p.z+=max(0,z-.69)*(height-1)
