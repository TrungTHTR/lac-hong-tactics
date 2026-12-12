"""Measure the evaluated skinned model, including the pack and boot soles."""
import bpy as b
import pathlib,json,numpy as np
root=pathlib.Path.cwd()
result={}
for name in ('Infantry','Commander','Militia','Engineer'):
    b.ops.wm.open_mainfile(filepath=str(root/'ArtSource/vietnam'/(name+'.blend')))
    mesh=b.data.objects[name+'_LOD0']
    # The VN-04 prop shares WristL with the glove. Filter its generated region
    # out of the hand contact test so it cannot substitute for a finger.
    import sys
    sys.path.insert(0,str(root/'Tools'))
    import vietnam, vn_detail
    probe=vietnam.Sculpt(0,0)
    vn_detail.prop(probe)
    wrist=mesh.vertex_groups["WristL"].index
    left=[v.index for v in mesh.data.vertices if any(w.group==wrist and w.weight>.999 for w in v.groups)]
    prop=left[-len(probe.v):]
    assert np.allclose([mesh.data.vertices[i].co[:] for i in prop],[v[:] for v in probe.v])
    prop=set(prop)
    arm=mesh.parent
    graph=b.context.evaluated_depsgraph_get()
    clips=result[name]={}
    for clip in ('Idle','Travel','Signal','Fall'):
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
        if clip!='Fall':
            assert clips[clip]['closure']<=.0001,(name,clip)
        else:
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
(root/'QA/motion.json').write_text(json.dumps(result,indent=2))
