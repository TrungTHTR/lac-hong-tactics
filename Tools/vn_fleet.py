"""VN-04. Looping display poses and exhaust locators for the Vietnamese game pieces."""
import bpy
from math import sin,cos,tau
from mathutils import Vector

def sockets(k):
    if k==10:return [(0,.534,1.155)]
    if k==9:return [(q*.288,1.55,.37) for q in (-1,1)]
    return [(q*.314,1.111,.61) for q in (-1,1)]

def controls(arm,k):
    def joint(name,p):
        b=arm.edit_bones.new(name)
        b.head=p
        b.tail=Vector(p)+Vector((0,0,.08))
        b.parent=arm.edit_bones['Root']
    for i,p in enumerate(sockets(k)):joint('Vapor'+str(i),p)
    if k==7:joint('Sweep',(0,.101,1.257))
    if k==8:joint('Lift',(0,.01,1.216))

def animate(rig,k):
    scene=bpy.context.scene
    scene.frame_end=145
    for f in range(1,146,3):
        phase=tau*(f-1)/144
        def set_pose(name,x=0,y=0,z=0,h=0):
            b=rig.pose.bones[name]
            b.rotation_mode='XYZ'
            b.rotation_euler=(x,y,z)
            b.location=(0,h,0)
            b.keyframe_insert("rotation_euler",frame=f)
            b.keyframe_insert("location",frame=f)
        if k==7:set_pose('Sweep',y=phase)
        if k==8:
            rise=.5-.5*cos(phase)
            rise=rise*rise*(3-2*rise)
            set_pose('Lift',x=.19-.46*rise,h=.126*rise)
        if k==9:set_pose('Root',.031*sin(phase),0,.105*sin(phase*2),.057*sin(phase*2))
        elif k==10:set_pose('Root',.023*sin(phase*2),0,.048*sin(phase),.035*sin(phase*2+.4))
        else:set_pose('Root',.002*sin(phase*6),0,.0018*sin(phase*4),.0018*sin(phase*8))
    # Keep angular speed continuous across the 360 degree seam.
    action=rig.animation_data.action
    action.name="Travel"
    for layer in action.layers:
        for strip in layer.strips:
            for bag in strip.channelbags:
                for curve in bag.fcurves:
                    for key in curve.keyframe_points:key.interpolation='LINEAR'
    scene.frame_set(1)

def vents(s):
    if s.kind==9:return
    for x,y,z in sockets(s.kind):
        if s.kind==10:
            s.solid((x,y,z-.03),(.268,.225,.1),3,rounds=12,trim=4)
            s.solid((x,y,z+.015),(.211,.172,.028),0,rounds=12,bevel=0)
        else:
            s.solid((x,y-.067,z),(.118,.127,.217),3,(tau/4,0,0),rounds=10,trim=4)
            s.solid((x,y+.043,z),(.083,.086,.016),0,(tau/4,0,0),rounds=10,bevel=0)
