import bpy as b, json, pathlib, sys, math
root=pathlib.Path.cwd()
res={}
for f in sorted((root/'Assets/Roster').glob('*/*.fbx')):
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.fbx(filepath=str(f))
 models=[o for o in b.data.objects if o.type=='MESH']
 info={}
 for o in models:
  mesh=o.data
  info[o.name]=[len(mesh.loop_triangles),len(mesh.uv_layers),len(o.vertex_groups),sum(p.area<1e-10 for p in mesh.polygons),[round(x,3) for x in o.dimensions]]
 expected={'Travel','Fall'} if f.stem in ('Commander','Infantry','Militia','Engineer') else {'Scene'}
 if f.parent.name=='vietnam' and 'Fall' in expected:expected.update(('Idle','Signal','Burst','Lob','Climb','Ride'))
 clips={a.name.split('|')[-1] for a in b.data.actions}
 good=len(models)==3 and clips==expected and all(a[1]>0 and a[2]>0 and (f.parent.name!="vietnam" or a[1]>=2) and a[3]==0 and max(a[-1])>0.1 for a in info.values())
 res[f.parent.name+'/'+f.stem]=dict(passed=good,meshes=info,actions=len(b.data.actions))
 (root/'QA/reimport.json').write_text(json.dumps(res,indent=1))
print('FBX QA',sum(i['passed'] for i in res.values()),'/',len(res))
