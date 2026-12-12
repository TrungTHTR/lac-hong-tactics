"""VN02. In-place cycles at 24 fps. Axes follow the upright rest bones."""
from math import sin,cos,radians,pi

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
    for f in range(1,98):
        p=2*pi*(f-1)/96
        w=sin(p)
        glance=(.5-.5*cos(p))**3
        pose('Root',loc=(.013*w,-.003,.003*cos(p)))
        pose('Body',2+1.2*w,3*style+4*glance,1.3*w,loc=(0,.006*w,0))
        pose('Head',-2+2.2*cos(p),style*(-7+23*glance),-2*w)
        pose('Blink',blink=1-.97*max(0,1-abs(f-38-kind*3)/2))
        for t,q in [('L',-1),('R',1)]:
            flex=4+q*(1+1.4*w)
            pose('Thigh'+t,-flex,-5*q,2*q)
            pose('Leg'+t,2*flex)
            pose('Foot'+t,-flex)
            pose('Arm'+t,6+4*q+2*sin(p-.35),-5*q,q*(7+w))
            pose('Hand'+t,-8-8*style-5*q+2*cos(p),q*3,-4*q)
            pose('Wrist'+t,4+3*w,6*q,2*q)
    idle=store('Idle')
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
        pose('Body',4+style+cos(2*p),-10*cos(p-.19),2*sin(p))
        pose('Head',-3-cos(2*p-.33),5*cos(p-.3),-sin(p))
        pose('Blink')
        for t,q in [('L',-1),('R',1)]:
            a,b,c=keys[(step+(6 if q>0 else 0))%12]
            pose('Thigh'+t,a,-3*q,1.4*q)
            pose('Leg'+t,b)
            pose('Foot'+t,c-a-b)
            pose('Arm'+t,5-18*q*cos(p-.23)*style,-8*q,q*(8+sin(2*p)))
            pose('Hand'+t,-15-9*q*cos(p-.56),5*q,-4*q)
            pose('Wrist'+t,4+6*q*sin(p-.46),q*6)
    store('Travel')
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
        pose('Blink',blink=1 if f<=4 else .05)
        for t,q in [('L',-1),('R',1)]:
            flex=knee*(1+.31*q)
            pose('Thigh'+t,-flex,-6*q,q*spread*.23)
            pose('Leg'+t,flex*1.77)
            pose('Foot'+t,-.48*flex)
            pose('Arm'+t,4+spread*(.19+.16*q),-q*spread*.5,q*spread)
            pose('Hand'+t,(10+q*6 if f>=21 and kind==0 else -15-.33*spread),0,-4*q)
            pose('Wrist'+t,-spread*.23)
    store('Fall')
    rig.animation_data.action=idle


def ground(rig,mesh):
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
    def positions():
        bpy.context.view_layer.update()
        model=mesh.evaluated_get(graph)
        coords=np.empty((len(model.data.vertices),3),dtype=np.float32)
        model.data.vertices.foreach_get('co',coords.ravel())
        return coords[:,2]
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
    for clip in ('Idle','Travel','Fall'):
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
