mergeInto(LibraryManager.library,{
 Dispatch:function(s){window.delta(JSON.parse(UTF8ToString(s)));},
 HudUnit:function(buf){
    var face=window.lhFace;
    if(!face || !face.node.isConnected || face.node.hidden || !face.rect) return 0;
    HEAPF32.set(face.rect,buf>>2);
    return face.id;
 },
 ProjectBoard:function(buf){window.project(HEAPF32.subarray(buf>>2,(buf>>2)+264));}
});