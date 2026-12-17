"""Measure contacts and per-frame jumps on VN-05 skinned animation, including in-between frames."""
from pathlib import Path
import bpy,json,sys
root=Path.cwd()
vn13='--' in sys.argv and 'vn13' in sys.argv[sys.argv.index('--')+1:]
tag=sys.argv[sys.argv.index('--world')+1] if '--world' in sys.argv else ''
output=root/'QA/tmp/world13'/tag if tag else root/('QA/tmp/vn13' if vn13 else 'QA')
output.mkdir(exist_ok=True,parents=True)
sys.path.insert(0,str(root/'Tools'))
from vn_pose import B,CONTACT,PALM
from mathutils import Vector
report={}
for name in ('Commander','Infantry','Militia','Engineer'):
    bpy.ops.wm.open_mainfile(filepath=str(root/('ArtSource/Highlands' if vn13 or tag else 'ArtSource/vietnam')/tag/(name+'.blend')))
    rig=bpy.data.objects["Rig"]
    rows=report[name]={}
    bones=rig.pose.bones
    def at(joint,offset):
        return bones[joint].matrix@(B.transposed()@offset)
    for clip in ('Idle','Signal','Travel','Burst','Lob','Climb','Ride'):
        action=bpy.data.actions[clip]
        rig.animation_data.action=action
        prev=None
        slips=[0,0]
        jumps=[0,0]
        last=int(action.frame_range[1])
        for f in range(1,last+1):
            bpy.context.scene.frame_set(f)
            current=[]
            for i,side in enumerate('LR'):
                p=at('Wrist'+side,PALM[side])
                current.append(p)
                if i==0 or clip in ('Travel','Idle','Burst','Climb','Ride') or f in (1,last):
                    slips[i]=max(slips[i],(at('Carry',CONTACT[side])-p).length)
                if prev:jumps[i]=max(jumps[i],(prev[i]-p).length)
            prev=current
        assert max(slips)<.0001,(name,clip,slips)
        rows[clip]=dict(frames=last,slipMM=[round(v*1000,3) for v in slips],maxStepMM=[round(v*1000,3) for v in jumps])
        print(name,clip,rows[clip],flush=True)
(output/'gestures.json').write_text(json.dumps(report,indent=2))
