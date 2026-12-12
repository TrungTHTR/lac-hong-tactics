"""Sample LOD0 prop intersections with sleeves and torso. Excludes fingers and triangles crossing groups."""
from pathlib import Path
import json
import bpy
import numpy as np
from mathutils.bvhtree import BVHTree
report={}
for name in ['Infantry','Commander','Militia','Engineer']:
    bpy.ops.wm.open_mainfile(filepath=str(Path.cwd()/'ArtSource/vietnam'/(name+'.blend')))
    report[name]={}
    obj=bpy.data.objects[name+'_LOD0']
    rig=obj.parent
    graph=bpy.context.evaluated_depsgraph_get()
    bone=[obj.vertex_groups[max(v.groups,key=lambda g:g.weight).group].name for v in obj.data.vertices]
    tris=[tuple(t.vertices) for t in obj.data.loop_triangles]
    def faces(groups):
        ids=np.array([t for t in tris if all(bone[j] in groups for j in t)])
        vertices,ix=np.unique(ids,return_inverse=True)
        return vertices,ix.reshape((-1,3))
    buckets=[faces(groups) for groups in [('Carry',),('ArmL','HandL','CreaseL','ArmR','HandR','CreaseR'),('Body','Head','ClavicleL','ClavicleR')]]
    for clip,frames in [('Ride',[1,17,38,60]),('Climb',[1,7,13,18,22,29,35,41]),('Idle',[1,24,50,73]),('Travel',[1,7,13,19]),('Burst',[1,7,12,17,24,32,38,46]),('Lob',[1,10,17,25,35,43]),('Signal',[15,39,56,76])]:
        rig.animation_data.action=bpy.data.actions[clip]
        checks=[]
        for frame in frames:
            bpy.context.scene.frame_set(frame)
            mesh=obj.evaluated_get(graph).data
            xyz=np.empty((len(mesh.vertices),3),np.float32)
            mesh.vertices.foreach_get('co',xyz.ravel())
            p,a,c=[BVHTree.FromPolygons(xyz[v],ix,all_triangles=True) for v,ix in buckets]
            checks.append((len(p.overlap(a)),len(p.overlap(c))))
        report[name][clip] = dict(frames=frames, sleevePairs=sum(a for a,c in checks), torsoPairs=sum(c for a,c in checks))
        assert not any(a or c for a,c in checks), (name,clip,checks)
Path("QA/cloth.json").write_text(json.dumps(report,indent=2))
print("VN-06 cloth OK",sum(len(clip["frames"]) for row in report.values() for clip in row.values()))
