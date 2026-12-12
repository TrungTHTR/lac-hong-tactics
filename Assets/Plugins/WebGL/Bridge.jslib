mergeInto(LibraryManager.library,{
 Dispatch:function(s){window.delta(JSON.parse(UTF8ToString(s)));},
 ProjectBoard:function(buf){window.project(HEAPF32.subarray(buf>>2,(buf>>2)+264));}
});