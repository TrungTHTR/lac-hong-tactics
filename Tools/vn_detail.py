"""VN-04. Tapered locks, groomed brows and original fantasy hand props."""
from math import cos,sin,pi
from mathutils import Vector

def lock(s,root,mid,tip,width,color):
    # A tapered triangular section keeps both silhouettes opaque at WebGL mip distances.
    rows=[]
    a,b,c=map(Vector,(root,mid,tip))
    for t,r in ((0,.83),(.38,1),(.74,.63),(1,.13)):
        p=a*(1-t)**2+2*b*t*(1-t)+c*t*t
        direction=((b-a)*(1-t)+(c-b)*t).normalized()
        u=direction.cross(Vector((p.x,p.y,0)).normalized()).normalized()
        v=direction.cross(u)
        rows.append([p+width*r*(cos(i*2*pi/3)*u+.62*sin(i*2*pi/3)*v) for i in range(3)])
    s.bands(rows,color,True)

def hair(s,front,width):
    if not s.mid:return
    s.anchor='Head'
    for q in (-1,1):
        # Temple mass, short sideburns and irregular locks under the headgear.
        s.loft([(1.639,.009,.012,.079*q*width,-.029),
                (1.656,.013,.024,.081*q*width,-.029),
                (1.688,.02,.052,.079*q*width,-.032),
                (1.715,.029,.084,.072*q*width,-.031)],16,n=9)
        if not s.near:continue
        for j in range(7):
            t=j/6
            x=q*(.086-.009*t+.0013*sin(2.7*j))*width
            y=-.015-.037*t
            lock(s,(x-.008*q,y-.009,1.71),(x+(.008+.0014*cos(j))*q,y,1.667+.021*t),
                 (x-.002*q,y+.005,1.639+.033*t+.004*sin(4*j+q)),.0031,1 if j%4==0 else 16)
        # Feathered hairline, swept away from the part. The militia has a longer fringe.
        for j in range(10):
            x=q*(.012+j*.0067)
            z=(1.694 if s.kind in (2,4) else 1.716)-.011*(j/9)**3
            z+=.003*sin(j*4+q)-(.007 if s.kind==3 else 0)
            end=x+.006*q
            rootz=z+.025
            lock(s,(x,front(x,rootz)+.004,rootz),(x-.004*q,front(x,z)-.009,z+.01),
                (end,front(end,z)-.001,z),.0057,16 if j%3 else 1)
        for j in range(5):
            x=q*(.038+.009*j)
            y=.104-.003*j*j
            lock(s,(x,y-.004,1.704),(x,y+.01,1.656),
                   (x*.94,y-.017,1.61+.009*sin(j+q)),.01,16)

def prop(s):
    # Inert fictional pulse sidearm. The whole prop follows the closed left glove.
    s.anchor='WristL'
    c={0:3,2:9,3:12,4:24}[s.kind]
    stripe={0:23,2:22,3:14,4:27}[s.kind]
    B=s.solid
    B((-.204,-.159,.849),(.034,.132,.044),2,cut=.36,bevel=0)
    B((-.205,-.231,.774),(.061,.078,.29),1,cut=.36,bevel=.36)
    if s.mid:
        B((-.205,-.233,.787),(.073,.094,.179),c,cut=.35,bevel=.41,trim=stripe)
        B((-.205,-.225,.671),(.067,.088,.061),3,cut=.32,bevel=.4)
        B((-.205,-.22,.629),(.043,.055,.022),7,bevel=.5)
        B((-.205,-.231,.88),(.062,.077,.034),stripe,cut=.4)
        for q in (-1,1):
            B((-.205+.037*q,-.237,.784),(.005,.031,.104),1,bevel=0)
            B((-.205+.039*q,-.237,.784),(.004,.012,.082),7,bevel=0)
            if s.near:
                for j in range(3):
                    B((-.205+.036*q,-.254,.721+.015*j),(.006,.032,.006),stripe,(-.38,0,0),cut=0,bevel=0)
    s.anchor='Body'
