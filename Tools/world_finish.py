"""Finish the miniature trim after changing hull proportions. Called by world_roster.py."""
import bmesh
from mathutils.bvhtree import BVHTree
from mathutils import Vector
from collections import defaultdict
from world_style import profiles,humans

def refine(mesh,k,n,lod):
    # Give the narrow edges of cloth badges their own dark piping UVs.
    uv=mesh.uv_layers[0].data
    for f in mesh.polygons:
        if len(f.vertices)!=4:continue
        if not all(uv[j].uv.x>.875 and .375<uv[j].uv.y<.5 for j in f.loop_indices):continue
        bounds=list(zip(*(uv[j].uv[:] for j in f.loop_indices)))
        if any(max(a)-min(a)<.00001 for a in bounds):
            for j,(u,v) in zip(f.loop_indices,[(0,0),(1,0),(1,1),(0,1)]):
                uv[j].uv=(.16+.043*u,.04+.012*v)
    if k==9 and n>=0:
        # Keep thin wing inlays on the same plane as the primary swept surface.
        width,height,sweep,_=list(profiles.values())[n][-2]
        for v in mesh.vertices:
            p=v.co
            span=min(1,max(0,(abs(p.x)-.29)/(1.23*width)))
            p.z-=span**2*(height-1)*1.39
            p.z+=abs(p.x)*.36*(height-1)
    if k in (5,6,7,8) and n>=0:
        width=list(profiles.values())[n][-2][0]
        for v in mesh.vertices:
            x,y,z=v.co
            if abs(x)/width>.856 and abs(x)/width<.892 and .569<z<.587 and abs(y)>.26:
                v.co.x*=.996
    mesh.update()
    if k==9 and n in (6,8):
        # Lower the isolated trim on the raised fairing.
        graph=defaultdict(set)
        for a,c in (e.vertices for e in mesh.edges):
            graph[a].add(c)
            graph[c].add(a)
        seen=set()
        for v in mesh.vertices:
            if v.index in seen or abs(v.co.y-.428)>.25:continue
            group=set()
            todo=[v.index]
            while todo:
                idx=todo.pop()
                if idx in group:continue
                group.add(idx)
                todo.extend(graph[idx]-group)
            seen.update(group)
            if len(group)!=8:continue
            mid=sum((mesh.vertices[i].co for i in group),Vector())/8
            if abs(mid.y-.428)<.001 and abs(mid.x)<.001 and .615<mid.z<.622:
                for idx in group:mesh.vertices[idx].co.z-=.016
    eps=.00005 if k in humans else .001
    return separate(mesh,eps)

def separate(mesh,eps,rest=None):
    # Separate only overlapping finish surfaces. Preserve seams and original face normals.
    for step in range(10):
        pts=[v.co.copy() for v in mesh.vertices]
        bm=bmesh.new()
        if rest is None:
            bm.from_mesh(mesh)
        else:
            import bpy
            bpy.context.view_layer.update()
            bm.from_object(rest,bpy.context.evaluated_depsgraph_get())
            bm.transform(rest.matrix_world)
            pts=[v.co.copy() for v in bm.verts]
            assert len(pts)==len(mesh.vertices)
        src=bm.faces.layers.int.new('base')
        for face in bm.faces:face[src]=face.index
        if rest is not None:
            original=bm
            bm=original.copy()
            original.free()
            src=bm.faces.layers.int['base']
        bmesh.ops.triangulate(bm,faces=bm.faces[:])
        if rest is None:bm.normal_update()
        tri=[tuple(v.index for v in t.verts) for t in bm.faces]
        normals=[t.normal.copy() for t in bm.faces]
        face_ids=[t[src] for t in bm.faces]
        bm.free()
        tree=BVHTree.FromPolygons(pts,tri,all_triangles=True)
        moves={}
        for i,(a,c,d) in enumerate(tri):
            normal=normals[i]
            mid=(pts[a]+pts[c]+pts[d])/3
            for pos in (mid,mid.lerp(pts[a],.6),mid.lerp(pts[c],.6),mid.lerp(pts[d],.6)):
                for point,other,j,dist in tree.find_nearest_range(pos,eps):
                    if i==j or normal.dot(other)<.999 or set(tri[i]).intersection(tri[j]):continue
                    aa,cc,dd=[pts[h] for h in tri[j]]
                    q=pos-other*other.dot(pos-aa)
                    if any((v-u).cross(q-u).dot(other)<-1e-9 for u,v in ((aa,cc),(cc,dd),(dd,aa))):continue
                    face=max((i,j),key=lambda t:face_ids[t])
                    delta=normals[face]*eps*(1.65+.29*step)
                    if rest is not None:delta=rest.matrix_world.to_3x3().inverted()@delta
                    for idx in mesh.polygons[face_ids[face]].vertices:
                        moves[idx]=delta
        if not moves:break
        for i,v in moves.items():mesh.vertices[i].co+=v
        mesh.update()
    return eps
