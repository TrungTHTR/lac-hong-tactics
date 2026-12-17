"""Measure the evaluated skinned model, including the pack and boot soles."""
import bpy as b
import pathlib,json,numpy as np
root=pathlib.Path.cwd()
import sys
vn13='--' in sys.argv and 'vn13' in sys.argv[sys.argv.index('--')+1:]
tag=sys.argv[sys.argv.index('--world')+1] if '--world' in sys.argv else ''
output=root/'QA/tmp/world13'/tag if tag else root/('QA/tmp/vn13' if vn13 else 'QA')
output.mkdir(exist_ok=True,parents=True)
result={}
for name in ('Infantry','Commander','Militia','Engineer'):
    b.ops.wm.open_mainfile(filepath=str(root/('ArtSource/Highlands' if vn13 or tag else 'ArtSource/vietnam')/tag/(name+'.blend')))
    mesh=b.data.objects[name+'_LOD0']
    # A dedicated prop group keeps the wrist contact independent of its silhouette.
    carry=mesh.vertex_groups['Carry'].index
    prop={v.index for v in mesh.data.vertices if any(w.group==carry for w in v.groups)}
    assert prop
    arm=mesh.parent
    if tag:
        for socket in ('CarryFx','CastFx'):
            assert socket in arm.pose.bones,(name,socket)
    graph=b.context.evaluated_depsgraph_get()
    clips=result[name]={}
    for clip in ('Idle','Travel','Signal','Burst','Lob','Climb','Ride','Fall'):
        action=b.data.actions[clip]
        arm.animation_data.action=action
        frames=[]
        for f in range(1,int(action.frame_range[1])+1):
            b.context.scene.frame_set(f)
            model=mesh.evaluated_get(graph)
            pos=np.empty((len(model.data.vertices),3),dtype=np.float32)
            model.data.vertices.foreach_get('co',pos.ravel())
            if f==1:start=pos
            assert np.isfinite(pos).all()
            frames.append(round(float(pos[:,2].min()),4))
        clips[clip]=dict(minZ=frames,closure=round(float(np.abs(pos-start).max()),6),
            height=round(float(np.ptp(pos[:,2])),4))
        assert max(map(abs,frames)) <= .001,(name,clip,frames)
        if clip in ('Idle','Travel','Signal','Ride'):
            assert clips[clip]['closure']<=.0001,(name,clip)
        elif clip=='Fall':
            assert clips[clip]['height']<.8,name
            contacts={}
            for key in ('FootL','FootR','Body','WristL','WristR'):
                group=mesh.vertex_groups[key].index
                indices=[v.index for v in mesh.data.vertices
                    if any(w.group==group and w.weight>.5 for w in v.groups)]
                if key.startswith("Wrist"):
                    fingers={g.index for g in mesh.vertex_groups if g.name.endswith(key[-1])
                        and g.name.startswith(("Wrist","Thumb","Index","Middle","Ring","Little"))}
                    indices=[v.index for v in mesh.data.vertices if v.index not in prop and any(w.group in fingers for w in v.groups)]
                    key="Glove"+key[-1]
                contacts[key]=round(float(pos[indices,2].min()),4)
            print('Contact',name,contacts)
            assert max(map(abs,contacts.values()))<.004,(name,contacts)
            clips[clip]['contacts']=contacts
        print(name,clip,min(frames),max(frames),clips[clip]['closure'],clips[clip]['height'])
(output/'motion.json').write_text(json.dumps(result,indent=2))
