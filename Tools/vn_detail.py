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
    """Single rigid, wood-and-charcoal game silhouette on the Carry joint."""
    from vn_pose import REST
    s.anchor='Carry'
    def panel(poly,width,color):
        # Cross-section in the illustrated side view, lateral extrusion.
        if sum(a*d-b*c for (a,b),(c,d) in zip(poly,poly[1:]+poly[:1]))>0:poly=poly[::-1]
        s.bands([[REST+Vector((x,-u,z)) for u,z in poly] for x in (-width/2,width/2)],color)
    def block(x,y,z,w,d,h,c):
        s.solid(REST+Vector((x,-y,z)),(w,d,h),c,cut=0,bevel=0)
    if not s.mid:
        panel([(-.255,-.02),(-.26,.108),(.34,.11),(.34,.034),(.09,.025),(.012,-.049)],.061,1)
        block(0,.485,.068,.032,.305,.032,3)
        panel([(.095,.043),(.17,.043),(.236,-.123),(.161,-.117)],.041,0)
        block(0,.294,.072,.073,.152,.082,28)
        s.anchor='Body'
        return
    panel([(-.272,-.012),(-.262,.093),(-.15,.097),(-.066,.082),(-.033,.037),(-.132,.022)],.052,28)
    panel([(-.275,-.013),(-.267,.095),(-.25,.092),(-.258,-.008)],.058,1)
    panel([(-.035,.05),(.024,.057),(.012,-.045),(-.032,-.065)],.041,28)
    panel([(-.074,.036),(-.067,.108),(-.043,.125),(.164,.117),(.221,.097),(.213,.038)],.062,1)
    panel([(.091,.05),(.164,.05),(.174,-.019),(.193,-.067),(.23,-.115),
           (.172,-.151),(.122,-.092),(.101,-.037)],.043,0)
    panel([(.198,.044),(.221,.11),(.365,.105),(.393,.074),(.36,.028),(.228,.024)],.07,28)
    block(0,.488,.072,.029,.294,.028,3)
    block(0,.415,.102,.031,.134,.019,1)
    block(0,.601,.091,.024,.021,.068,1)
    block(0,.632,.072,.038,.045,.037,1)
    block(0,.072,.123,.043,.253,.012,3)
    block(0,.018,.135,.056,.05,.017,1)
    block(0,.392,.073,.074,.022,.073,1)
    if s.near:
        for q in (-1,1):
            block(q*.032,.041,.078,.005,.162,.025,3)
            block(q*.035,-.016,.081,.004,.032,.007,23)
            block(q*.036,.278,.077,.005,.123,.014,12)
            block(q*.026,-.185,.062,.004,.115,.011,14)
            for i in range(3):
                block(q*.035,.237+i*.046,.095,.004,.02,.008,1)
            for j in range(2):
                s.rod(REST+Vector((q*.022,-.117-.022*j,.02)),
                      REST+Vector((q*.022,-.139-.022*j,-.067)),.004,3,5)
    s.anchor='Body'
