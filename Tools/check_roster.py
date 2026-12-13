import bpy as b, json, pathlib, sys, math
root=pathlib.Path.cwd()
res={}
vehicles='--vehicles' in sys.argv or '--tank' in sys.argv
if vehicles:res=json.loads((root/'QA/reimport.json').read_text())
for f in sorted((root/'Assets/Roster').glob('*/*.fbx')):
 if '--tank' in sys.argv and f.stem!='Tank':continue
 if vehicles and f.stem not in ('Tank','Artillery','Guard','Missile','Plane','Navy'):continue
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.fbx(filepath=str(f))
 models=[o for o in b.data.objects if o.type=='MESH']
 info={}
 for o in models:
  mesh=o.data
  info[o.name]=[len(mesh.loop_triangles),len(mesh.uv_layers),len(o.vertex_groups),sum(p.area<1e-10 for p in mesh.polygons),[round(x,3) for x in o.dimensions]]
 expected={'Travel','Fall'} if f.stem in ('Commander','Infantry','Militia','Engineer') else {'Scene'}
 if 'Fall' in expected:expected.update(('Idle','Signal','Burst','Lob','Climb','Ride'))
 clips={a.name.split('|')[-1] for a in b.data.actions}
 good=len(models)==3 and clips==expected and all(a[1]>0 and a[2]>0 and a[1]>=2 and a[3]==0 and max(a[-1])>0.1 for a in info.values())
 rig=next(o for o in b.data.objects if o.type=='ARMATURE')
 samples={}
 for action in b.data.actions:
  rig.animation_data.action=action
  if action.slots:rig.animation_data.action_slot=action.slots[0]
  start,end=map(int,action.frame_range)
  def pose(frame):
   b.context.scene.frame_set(frame)
   return [v for bone in rig.pose.bones for row in bone.matrix_basis for v in row]
  first=pose(start)
  delta=max(abs(x-y) for t in (.23,.47,.76) for x,y in zip(first,pose(round(start+(end-start)*t))))
  samples[action.name.split('|')[-1]]=[end-start+1,round(delta,6)]
  if f.stem!='Base':good=good and delta>1e-5
 res[f.parent.name+'/'+f.stem]=dict(passed=good,meshes=info,actions=len(b.data.actions),samples=samples)
 (root/'QA/reimport.json').write_text(json.dumps(res,indent=1))
print('FBX QA',sum(i['passed'] for i in res.values()),'/',len(res))
