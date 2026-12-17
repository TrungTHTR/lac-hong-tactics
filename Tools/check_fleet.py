"""Check VN-06 exports, including motion after FBX conversion and LOD bindings."""
from pathlib import Path
import bpy, json, numpy as np
import sys
root=Path.cwd()
vn13='--' in sys.argv and 'vn13' in sys.argv[sys.argv.index('--')+1:]
tag=sys.argv[sys.argv.index('--world')+1] if '--world' in sys.argv else ''
output=root/'QA/tmp/world13'/tag if tag else root/('QA/tmp/vn13' if vn13 else 'QA')
output.mkdir(exist_ok=True,parents=True)
world='--' in sys.argv and 'world' in sys.argv[sys.argv.index('--')+1:]
assert not (world and vn13), 'vn13 is a Vietnam-only set'
countries=sorted(p.name for p in (root/'Assets/Roster').iterdir() if p.is_dir()) if world else ['vietnam']
for country in countries:
    report={}
    for name in ('Tank','Artillery','Guard','Missile','Plane','Navy'):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        fbx=root/'Assets/Highlands'/tag/('Rain'+name+'.fbx') if vn13 or tag else root/'Assets/Roster'/country/(name+'.fbx')
        bpy.ops.import_scene.fbx(filepath=str(fbx))
        rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
        sockets=[b.name for b in rig.pose.bones if b.name.startswith('Vapor')]
        assert len(sockets)==(1 if name=='Navy' else 2),name
        joint={'Guard':'Sweep','Missile':'Lift'}.get(name,'Root')
        for lod in range(3):
            mesh=bpy.data.objects[name+'_LOD'+str(lod)]
            group=mesh.vertex_groups[joint].index
            assert any(w.group==group and w.weight>.99 for v in mesh.data.vertices for w in v.groups)
        action=rig.animation_data.action
        first,last=map(round,action.frame_range)
        assert last-first==144
        pose=[]
        for frame in range(first,last+1):
            bpy.context.scene.frame_set(frame)
            pose.append(np.array(rig.pose.bones[joint].matrix_basis))
        drift=float(np.max(np.abs(pose[0]-pose[-1])))
        assert drift<.0001,(name,drift)
        motion=float(np.ptp(pose,axis=0).max())
        assert motion>{'Sweep':1.98,'Lift':.31}.get(joint,.001),name
        if joint=='Sweep':
            # Continuous unwrapped angle, one full turn in the local bone plane.
            turns=float(np.ptp(np.unwrap([np.arctan2(m[0,2],m[0,0]) for m in pose]))/(2*np.pi))
            assert abs(turns-1)<.001,turns
        report[name]=dict(sockets=sockets,channel=joint,frames=len(pose),
            delta=round(motion,6),loopError=round(drift,7))
        print(name,report[name])
    target=root/'QA/world'/(country+'-fleet.json') if world else output/'fleet.json'
    target.write_text(json.dumps(report,indent=2))
