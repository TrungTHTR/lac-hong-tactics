"""Blender round trip check for VN-06 acting controls on the actual exported FBX."""
import bpy as b
from pathlib import Path
import json
import numpy as np

import sys
root=Path.cwd()
world='--' in sys.argv and 'world' in sys.argv[sys.argv.index('--')+1:]
countries=sorted(p.name for p in (root/'Assets/Roster').iterdir() if p.is_dir() and p.name!='vietnam') if world else ['vietnam']
for country in countries:
    report={}
    for name in ('Commander','Infantry','Militia','Engineer'):
        b.ops.wm.read_factory_settings(use_empty=True)
        path=root/'Assets/Roster'/country/(name+'.fbx')
        b.ops.import_scene.fbx(filepath=str(path))
        rig=next(o for o in b.data.objects if o.type=='ARMATURE')
        mesh=next(o for o in b.data.objects if o.name.endswith('_LOD0'))
        assert mesh.data.color_attributes, name
        layer=mesh.data.color_attributes[0]
        alpha=np.array([d.color[3] for d in layer.data])
        assert alpha.min()<.75 and alpha.max()>.94
        assert all(abs(sum(g.weight for g in v.groups)-1)<.002 and len(v.groups)<=4 for v in mesh.data.vertices)
        action=next(a for a in b.data.actions if a.name.split('|')[-1]=='Signal')
        rig.animation_data.action=action
        tracks=['Gaze','Blink','Jaw','BrowL','BrowR','SmileL','SmileR','CheekR','ClavicleR',
                'CreaseR','WristR','ThumbR','IndexR','MiddleR','RingR','LittleR','CuffL']
        samples={k:[] for k in tracks}
        for frame in range(round(action.frame_range[0]),round(action.frame_range[1])+1):
            b.context.scene.frame_set(frame)
            for k in tracks:
                # Local basis excludes motion of the parent bones.
                samples[k].append(np.array(rig.pose.bones[k].matrix_basis))
        change={k:round(float(np.ptp(v,axis=0).max()),7) for k,v in samples.items()}
        assert min(change.values())>.00001,(name,change)
        report[name]=dict(clip='Signal',keys=len(samples['Gaze']),bones=len(rig.pose.bones),
            minAlpha=round(float(alpha.min()),3),maxAlpha=round(float(alpha.max()),3),localMatrixDelta=change)
        print(name,'PASS',len(samples),'local tracks',flush=True)
    target=root/'QA/world'/(country+'-acting.json') if world else root/'QA/acting.json'
    target.write_text(json.dumps(report,indent=2))
