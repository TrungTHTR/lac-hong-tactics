"""VN-06. Bake a shared animated prop and solve both arm chains in chest space."""
from math import pi,sin,cos,radians,degrees,sqrt,exp
from mathutils import Matrix,Vector,Euler

B=Matrix.Rotation(pi/2,3,'X')
REST=Vector((0,-.32,1.2))
CONTACT={'L':Vector((0,0,0)), 'R':Vector((0,-.284,.065))}
PALM={k:Vector((-.032*q,-.044,-.090)) for k,q in [('L',-1),('R',1)]}

def angles(x,y,z):
    return Euler(tuple(radians(i) for i in (x,y,z))).to_matrix()

def frame(a,b):
    u=a.normalized()
    w=u.cross(b).normalized()
    return Matrix((u,w.cross(u),w)).transposed()

def smooth(v):
    t=min(1,max(0,v))
    return t*t*(3-2*t)

def stage(pose,rig,kind,clip,f,p,hand=0,follow=0):
    # Left and right suffixes follow the original FBX bone names.
    def write(name,m,offset=(0,0,0)):
        e=(B.transposed()@m@B).to_euler('XYZ',rig.pose.bones[name].rotation_euler)
        pose(name,*(degrees(v) for v in e),loc=B.transposed()@Vector(offset))
    def ease(a,b):
        return smooth((f-a)/(b-a))
    def hold(a,b,c,d):
        return ease(a,b)*(1-ease(c,d))
    travel=clip=='Travel'
    burst=clip=='Burst'
    lob=clip=='Lob'
    fall=clip=='Fall'
    focus=hold(1,14,28,46) if burst else 0
    snap=sum(exp(-((f-v)/1.25)**2) for v in (17,20.5,24.0)) if burst else 0
    reach=hold(2,10,30,47) if lob else 0
    down=ease(1,12) if fall else 0
    walk=1 if travel else 0
    breath=sin(p+.3)+.21*sin(2*p)
    tilt={0:2,2:0,3:4,4:-2}[kind]
    yaw=55+tilt+2*sin(p-.3)-walk*4*cos(p)-focus*(20+tilt)+9*reach+7*hand+(36-tilt)*down
    pitch=19+tilt+1.8*breath+walk*(5+3*sin(2*p))-(19+tilt)*focus-3.1*snap+21*reach+9*hand+10*down
    anchor=Vector((-.11+.012*sin(p)-.013*walk*cos(p)+.017*focus,
        -.296+.008*cos(p)-.104*focus+.012*snap+.077*down,
        1.185+.011*breath+.015*walk*sin(2*p)+.172*focus+.012*snap-.047*reach-.026*down))
    # Leave room for the padded sleeve at the low point of the breathing cycle.
    room=(1-focus)*(1-down)*(1-.82*reach)
    pitch+=5*room
    anchor.z+=.016*room
    # Lag between chest, hands and fabric. Ease the travel arc at heel strike.
    aboard=clip in ('Ride','Climb')
    settle=(1 if clip=='Ride' else ease(2,15)) if aboard else 0
    sway=sin(p-.62)+.23*sin(2*p-.92)
    if not fall:
        anchor+=Vector((.008*sway,.005*sin(p-.42),.009*cos(p-.6)+.058*settle))
        pitch+=1.35*sway-7*settle
        yaw+=2.2*sin(p-.78)+8*settle
    carrier=angles(pitch,2*sin(p-.4)+4*walk*cos(p-.31),yaw)
    write('Carry',carrier,anchor-REST)
    if fall and f>=9:return
    for tag,q in [('L',-1),('R',1)]:
        free=tag=='R'
        lift=(hand+reach) if free else 0
        clav=Vector((0,-.012*focus-.025*lift,.006*breath+.018*focus+.027*lift))
        pose('Clavicle'+tag,loc=B.transposed()@clav)
        rest=rig.data.bones
        a0=rest['Hand'+tag].head_local-rest['Arm'+tag].head_local
        b0=rest['Wrist'+tag].head_local-rest['Hand'+tag].head_local
        shoulder=rest['Arm'+tag].head_local+clav
        palm=anchor+carrier@CONTACT[tag]
        # Roll the glove relative to the prop while preserving the palm contact.
        orientation=carrier@(angles(-28,70,-27) if free else angles(-95,-20,4))
        wrist=palm-orientation@PALM[tag]
        if free and lift>0:
            if lob:
                swing=ease(7,23)
                settle=ease(19,35)
                point=Vector((.33-.13*swing,.118-.59*swing+.23*settle,
                              1.54+.247*sin(swing*pi)-.095*swing-.32*settle))
                turn=angles(-167+83*swing+40*settle,11,8)
            else:
                point=Vector((.305+.023*sin(p),-.321,1.474+.03*follow))
                turn=angles(-148+10*follow,15+36*follow,4)
            wrist=wrist.lerp(point,lift)
            orientation=orientation.to_quaternion().slerp(turn.to_quaternion(),lift).to_matrix()
        delta=wrist-shoulder
        # Leave a small amount of flex near extension. The shoulder can follow
        # the gesture so that neither palm has to slip off the rigid prop.
        limit=a0.length+b0.length-.006
        if delta.length>limit:
            extra=delta.normalized()*(delta.length-limit)
            shoulder+=extra
            pose('Clavicle'+tag,loc=B.transposed()@(clav+extra))
            delta=wrist-shoulder
        n=delta.normalized()
        pole=Vector((q*(.56+.17*focus+.36*lift+.052*sin(p-.67*q)),.32+.06*walk*cos(p-.45),-.97+.34*lift))
        bend=(pole-n*pole.dot(n)).normalized()
        along=(a0.length_squared-b0.length_squared+delta.length_squared)/(2*delta.length)
        upper=n*along+bend*sqrt(max(0,a0.length_squared-along**2))
        lower=delta-upper
        rot=frame(upper,lower)@frame(a0,b0).transposed()
        # Solve the elbow in the same plane as the rest-chain bend.
        arm=rot
        fore=rot@b0.rotation_difference(rot.transposed()@lower).to_matrix()
        # Distribute twist over the forearm rather than pinching the cuff at the wrist.
        if free:
            fore=Matrix.Rotation(radians(-91)*(1-lift),3,lower)@fore
        if fall:
            blend=smooth((f-1)/8)
            for key,m in [('Arm',arm),('Hand',arm.transposed()@fore),('Wrist',fore.transposed()@orientation)]:
                old=B@rig.pose.bones[key+tag].rotation_euler.to_matrix()@B.transposed()
                write(key+tag,m.to_quaternion().slerp(old.to_quaternion(),blend).to_matrix())
        else:
            write('Arm'+tag,arm)
            write('Hand'+tag,arm.transposed()@fore)
            write('Wrist'+tag,fore.transposed()@orientation)
        crease=arm.to_quaternion().slerp(fore.to_quaternion(),.46).to_matrix()
        write('Crease'+tag,arm.transposed()@crease,(0,-.004*sin(p),.003*cos(p)))
