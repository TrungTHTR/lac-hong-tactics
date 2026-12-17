"""VN06. In-place cycles at 24 fps. Axes follow the upright rest bones."""
from math import sin,cos,radians,pi,exp
from vn_performance import expression,gestures
from vn_pose import stage

def animate(rig,kind):
    bones=rig.pose.bones
    def pose(name,x=0,y=0,z=0,loc=(0,0,0),blink=1):
        b=bones[name]
        b.rotation_mode='XYZ'
        b.rotation_euler=tuple(map(radians,(x,y,z)))
        b.location=loc
        b.scale=(1,blink,1)
        for channel in ('location','rotation_euler','scale'):
            b.keyframe_insert(channel,frame=f)
    def store(name):
        a=rig.animation_data.action
        a.name=name
        a.use_fake_user=True
        rig.animation_data.action=None
        return a
    style={0:.68,2:1,3:1.12,4:.88}[kind]
    def ease(a,b,f):
        u=max(0,min(1,(f-a)/(b-a)))
        return u*u*(3-2*u)
    def pulse(f,a,b,c,d):
        return ease(a,b,f)*(1-ease(c,d,f))
    def lids(f,center):
        return pulse(f,center-2,center,center+.5,center+3.4)
    for clip in ('Idle','Signal','Burst','Lob'):
        signal=clip=='Signal'
        actionClip=clip in ('Burst','Lob')
        count=48 if actionClip else 96
        for f in range(1,count+2):
            p=2*pi*(f-1)/count
            beat=f-(kind if not signal else 0)
            glance=pulse(beat,17,35,49,74)
            alert=pulse(beat,10,18,46,68)
            hand=pulse(f,20,37,55,76) if signal else 0
            lag=pulse(f,24,41,56,80) if signal else 0
            nod=pulse(f,39,45,46,55) if signal else 0
            breath=sin(p+.33*style)+.19*sin(2*p)+.075*sin(3*p-.4)
            settle=pulse(f,53,63,67,87) if signal else 0
            glance+=.044*sin(2*p+.25*kind)-.073*settle
            w=sin(p-.42)
            look=pulse(beat,10,13,29,41)-.79*pulse(beat,49,52,63,71)
            look+=.16*pulse(beat,24,26,30,33)-.12*pulse(beat,53,56,61,65)+.05*sin(p*3)
            voice=(.96*pulse(f,32,36,38,43)+.66*pulse(f,43,46,48,54)) if signal else .17*(1-breath)
            pose('Root',0,-2*w,0,loc=(.016*w,-.003,.004*breath))
            pose('Body',1.8+1.16*breath+nod-.75*settle,3*style+4*glance-5*hand,1.41*w+.61*settle,loc=(0,.005*breath,0))
            pose('Head',-2+1.25*cos(p)+8*nod-1.9*settle+.47*sin(2*p-.72),style*(-6+21*glance)-9*hand,-1.6*w-2*hand)
            blink=lids(f,18+kind)+lids(f,69+kind*2)
            expression(pose,kind,(.92 if signal else .7)*alert,look,blink,voice,breath)
            if actionClip:
                throwing=clip=='Lob'
                draw=pulse(f,1,11,12,19) if throwing else 0
                swing=pulse(f,9,20,22,37) if throwing else 0
                lean=pulse(f,2,14,27,46)
                kick=0 if throwing else sum(exp(-((f-v)/1.4)**2) for v in (17,20.5,24))
                # Hips lead the chest. Weight rebounds before the shoulders relax.
                shift=pulse(f,1,8,10,17)
                recovery=pulse(f,25,32,34,47)
                turn=3*style+17*draw-19*swing-(5 if throwing else 34)*lean+4*shift-3*recovery
                w+=.94*shift-.66*swing-.4*lean+.57*recovery
                pose('Root',0,-2*w+5*draw-6*swing,0,loc=(.016*w,-.003-.022*lean,.004*breath+.025*swing))
                pose('Body',1.8+1.16*breath+5*lean+9*swing-4*draw-2*kick-3*shift+2.6*recovery,turn,1.41*w-4*draw+3*swing,loc=(0,.005*breath,0))
                pose('Head',-2+1.25*cos(p)-2*lean-8*swing+2*draw,-6*style+3*style-turn,-1.6*w-4*lean)
                expression(pose,kind,lean,.16*sin(p),lids(f,27),.26*lean,breath)
            for t,q in [('L',-1),('R',1)]:
                lift=hand if q==1 else 0
                follow=lag if q==1 else 0
                flex=5.5+q*(1+1.8*w)+.85*sin(p-.8)
                if actionClip:
                    flex+=(4.5+.9*q)*lean+2.1*draw+q*1.6*swing
                pose('Thigh'+t,-flex,-6*q,2*q)
                pose('Leg'+t,2*flex)
                pose('Foot'+t,-flex)
                bend=9+5*style+4*q-2*cos(p)+77*lift
                pose('Arm'+t,4+3*q+2*sin(p-.35)-49*lift,-4*q-9*lift,q*(10+w+8*lift+1.1*sin(p-.9)))
                pose('Hand'+t,-bend,q*3,-4*q-4*lift)
                pose('Wrist'+t,4+3*w-10*follow,6*q+37*follow,2*q+4*follow)
                grip=(1.22 if q<0 else 1.09)+.036*breath
                if clip=='Lob' and q>0:grip-=.94*pulse(f,15,19,28,43)
                if signal and q==1:
                    grip=grip*(1-follow)+follow*({0:.03,2:.88,3:.16,4:.56}[kind])
                gestures(pose,t,q,lift,bend,grip,p,q*.32*w)
            stage(pose,rig,kind,clip,f,p,hand,lag)
        action=store(clip)
        if clip=='Idle':idle=action
    # Thigh, knee and absolute boot pitch from heel strike through swing.
    keys=[(-21,9,-9),(-17,19,0),(-9,18,0),(0,13,0),(9,6,0),(13,9,6),
          (12,19,20),(5,40,35),(-10,55,26),(-22,53,12),(-28,37,2),(-26,16,-6)]
    for f in range(1,26,2):
        step=(f-1)//2
        p=step*pi/6
        a,b,c=keys[step%6]
        lift=.419*cos(radians(a))+.361*cos(radians(a+b))-.78
        lift+=max(.187*sin(radians(c)),-.093*sin(radians(c)))+.155*(cos(radians(c))-1)
        pose('Root',0,4*cos(p),0,(.024*sin(p-.42),lift,.004*sin(2*p)))
        pose('Body',4+style+1.4*cos(2*p-.42),-10*cos(p-.32),2.8*sin(p-.31))
        pose('Head',-3-cos(2*p-.33),5*cos(p-.3),-sin(p))
        expression(pose,kind,.42,.34*sin(p),0,.11+.065*cos(p*2),sin(p*2))
        for t,q in [('L',-1),('R',1)]:
            a,b,c=keys[(step+(6 if q>0 else 0))%12]
            pose('Thigh'+t,a,-3*q,1.4*q)
            pose('Leg'+t,b)
            pose('Foot'+t,c-a-b)
            pose('Arm'+t,5-(12 if q<0 else 18)*q*cos(p-.23)*style,-8*q,q*(10+sin(2*p)))
            pose('Hand'+t,-15-9*q*cos(p-.56),5*q,-4*q)
            pose('Wrist'+t,4+6*q*sin(p-.46),q*6)
            gestures(pose,t,q,.16*(1-q*cos(p)),15+9*q*cos(p-.56),1.2 if q<0 else 1.03+.048*sin(p-.47),2*p,b/55)
        stage(pose,rig,kind,'Travel',f,p)
    for f in range(2,25,2):
        stage(pose,rig,kind,'Travel',f,(f-1)*pi/12)
    store('Travel')
    # Local, reversible climb and seated idle. World motion belongs to the carrier.
    for clip in ('Climb','Ride'):
        seated=clip=='Ride'
        for f in range(1,74 if seated else 42):
            p=2*pi*(f-1)/(72 if seated else 40)
            seat=1 if seated else ease(24,39,f)
            tuck=0 if seated else pulse(f,1,8,18,31)
            step=0 if seated else pulse(f,7,16,17,25)
            lift=0 if seated else pulse(f,15,23,26,34)
            beat=sin(p-.3)
            dip=0 if seated else pulse(f,31,36,36,41)
            pose('Root',0,3*step-5*lift,0,(.038*(lift-step),-.41*seat,.009*beat))
            pose('Body',2+14*tuck+5*lift+3*seat+4*dip+1.3*beat,
                 3*style-13*step+10*lift+3*sin(p)*seat,3*step-4*lift+1.4*beat)
            pose('Head',-2-7*tuck-3*seat+3*dip,-3*style+11*step-9*lift+13*sin(p-.14)*seat,-1.6*beat)
            expression(pose,kind,.4,.36*cos(p),lids(f,26+kind),.12,beat)
            for t,q in [('L',-1),('R',1)]:
                knee=step if q>0 else lift
                flex=5+9*tuck+52*knee+seat*81+4*dip
                pose('Thigh'+t,-flex,(-6+11*seat+7*knee)*q,3*q)
                pose('Leg'+t,2*flex-79*seat-39*knee)
                pose('Foot'+t,-flex+79*seat+32*knee)
                gestures(pose,t,q,0,15,1.16 if q<0 else 1.07,p,.2*beat)
            stage(pose,rig,kind,clip,f,p)
        store(clip)
    for f,tilt,lift,slide,chest,knee,spread,chin in [
        (1,0,-.003,0,2,5,7,0),(4,-5,-.02,.04,-8,15,19,-5),
        (9,-19,-.06,.16,10,34,42,13),(14,-49,.01,.34,16,38,61,23),
        (18,-87,.276,.54,3,25,43,19),(21,-82,.288,.55,4,23,38,16),
        (27,-89,.242,.55,1,14,34,10),(31,-89,.242,.55,1,13,34,9)]:
        if f>=21 and kind==0:
            chin=-4
            chest-=3
        if f>=18 and kind!=0:
            # Let the hips drop below the shoulders on a thick field pack.
            tilt+=11
            chest-=11
        pose('Root',tilt,0,0,(0,lift,slide))
        pose('Body',chest,spread*.16,spread*.09)
        pose('Head',chin,-spread*.42)
        expression(pose,kind,.8*(1-ease(9,23,f)),0,ease(4,9,f),.67*pulse(f,1,4,12,24),0)
        for t,q in [('L',-1),('R',1)]:
            flex=knee*(1+.31*q)
            pose('Thigh'+t,-flex,-6*q,q*spread*.23)
            pose('Leg'+t,flex*1.77)
            pose('Foot'+t,-.48*flex)
            pose('Arm'+t,4+spread*(.19+.16*q),-q*spread*.5,q*spread)
            # Roll the forearm on the way down. The hand settles with the prop
            # facing out, clear of the ground and of the sleeve.
            roll=ease(9,21,f) if q<0 else 0
            elbow=(30 if kind==0 else -11) if f>=21 else -15-.33*spread
            pose('Hand'+t,elbow*(1-roll)-14*roll,60*roll,-4*q)
            rest=(-12 if f>=21 else -spread*.23)*(1-roll)
            pose('Wrist'+t,rest+(-20 if kind==0 else -40)*roll,
                (5 if kind==0 else -5)*roll,(-10 if kind==0 else -30)*roll)
            gestures(pose,t,q,0,15+.33*spread,1.21 if q<0 else .27+.35*pulse(f,1,7,9,20),0,flex/45)
        stage(pose,rig,kind,'Fall',f,0)
    store('Fall')
    rig.animation_data.action=idle


def settle_cap(rig,mesh):
    # The back of a tall cap can hit the ground before the coat. Find the
    # smallest chin tuck that lets the back settle, then ease into it.
    import bpy, numpy as np
    scene=bpy.context.scene
    rig.animation_data.action=bpy.data.actions['Fall']
    graph=bpy.context.evaluated_depsgraph_get()
    head=rig.pose.bones['Head']
    scene.frame_set(31)
    pitch=head.rotation_euler.x
    body=mesh.vertex_groups['Body'].index
    back=[v.index for v in mesh.data.vertices if any(w.group==body and w.weight>.5 for w in v.groups)]
    def heights():
        bpy.context.view_layer.update()
        model=mesh.evaluated_get(graph)
        p=np.empty((len(model.data.vertices),3),dtype=np.float32)
        model.data.vertices.foreach_get('co',p.ravel())
        return p[:,2]
    z=heights()
    floor=z[back].min()
    if floor-z.min()<.0001:return
    lo,hi=0.,.22
    for _ in range(12):
        mid=(lo+hi)*.5
        head.rotation_euler.x=pitch+mid
        if heights().min()<floor-.00001:lo=mid
        else:hi=mid
    assert hi<.219, 'Cannot settle coat with a natural head tilt'
    samples=[]
    for frame in range(14,32):
        scene.frame_set(frame)
        t=min(1.,(frame-14)/12)
        samples.append((frame,head.rotation_euler.x+(hi+.002)*t*t*(3-2*t)))
    for frame,angle in samples:
        head.rotation_euler.x=angle
        head.keyframe_insert('rotation_euler',index=0,frame=frame)

def ground(rig,mesh,fit_cap=False):
    # Bake the measured vertical offset only after sampling the entire uncorrected clip.
    # Changing a key mid-sample would distort the next frame's interpolation.
    import bpy
    import numpy as np
    scene=bpy.context.scene
    graph=bpy.context.evaluated_depsgraph_get()
    root=rig.pose.bones['Root']
    # After the shoulders settle, rotate each limb until the boot or glove
    # rests at the same height as the back. The vest changes this per role.
    groups={g.name:[v.index for v in mesh.data.vertices
             if any(w.group==g.index and w.weight>.5 for w in v.groups)]
             for g in mesh.vertex_groups if g.name in ('Body','FootL','FootR','WristL','WristR')}
    # The extended fingers are now separate bones. Include their tips when
    # determining contact so that they do not lift the back off the floor.
    for t in ('L','R'):
        ids={g.index for g in mesh.vertex_groups if g.name.endswith(t) and
             g.name.startswith(('Thumb','Index','Middle','Ring','Little','Wrist'))}
        groups['Wrist'+t]=[v.index for v in mesh.data.vertices if any(w.group in ids for w in v.groups)]
    def positions():
        bpy.context.view_layer.update()
        model=mesh.evaluated_get(graph)
        coords=np.empty((len(model.data.vertices),3),dtype=np.float32)
        model.data.vertices.foreach_get('co',coords.ravel())
        return coords[:,2]
    if fit_cap:settle_cap(rig,mesh)
    rig.animation_data.action=bpy.data.actions['Fall']
    for frame in (21,27,31):
        scene.frame_set(frame)
        floor=float(positions()[groups['Body']].min())
        for tag in ('L','R'):
            for start,end in (('Thigh','Foot'),('Arm','Wrist')):
                joint=rig.pose.bones[start+tag]
                lo,hi=-.8,1.25
                for _ in range(13):
                    test=(lo+hi)*.5
                    joint.rotation_euler.x=test
                    z=positions()[groups[end+tag]].min()
                    if z>floor+.001:lo=test
                    else:hi=test
                joint.keyframe_insert('rotation_euler',index=0,frame=frame)
    for clip in ('Idle','Signal','Travel','Fall','Burst','Lob','Climb','Ride'):
        action=bpy.data.actions[clip]
        rig.animation_data.action=action
        samples=[]
        for f in range(1,int(action.frame_range[1])+1):
            scene.frame_set(f)
            model=mesh.evaluated_get(graph)
            coords=np.empty((len(model.data.vertices),3),dtype=np.float32)
            model.data.vertices.foreach_get('co',coords.ravel())
            samples.append(root.location.y-float(coords[:,2].min()))
        for f,y in enumerate(samples,1):
            root.location.y=y
            root.keyframe_insert('location',index=1,frame=f)
    rig.animation_data.action=bpy.data.actions['Idle']
    scene.frame_set(1)
