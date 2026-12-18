"use strict";

// Track gestures over both the 3D surface and the projected piece buttons.
{
  const fingers = new Map();
  let tap, moved, boardTouch=false;
  function pair() {
    const [a,b] = fingers.values();
    return {x:(a.x+b.x)/2, y:(a.y+b.y)/2, gap:Math.hypot(a.x-b.x,a.y-b.y)};
  }
  function choose(x,y) {
    if (pilotExample || !state || animating || dialog.firstChild) return;
    // Use the closest visible command, including small far-side pieces.
    let best, distance = 21;
    for (const el of labels.querySelectorAll("button[data-p]")) {
      const rect = el.getBoundingClientRect();
      const d = Math.hypot(x-rect.left-rect.width/2,y-rect.top-rect.height/2);
      if (d < distance) { best=el; distance=d; }
    }
    if (best) best.click();
    else cmd("pick "+x/innerWidth+","+(1-y/innerHeight));
  }
  function gesture(e) {
    if (e.pointerType !== "touch") return;
    const id=e.pointerId, pos={x:e.clientX,y:e.clientY};
    if (e.type==="pointerdown") {
      boardTouch=e.target===canvas || labels.contains(e.target);
      if (!boardTouch) return;
      canvas.setPointerCapture(id);
      fingers.set(id,pos);
      if (fingers.size===1) { tap=pos; moved=false; }
      else { moved=true; tap=null; }
    } else if (!fingers.has(id)) return;
    e.preventDefault();
    e.stopImmediatePropagation();
    if (e.type==="pointermove") {
      if (fingers.size>2 || (fingers.size===1 && !tap)) return;
      const before=fingers.size===2 && pair(), prev=fingers.get(id);
      fingers.set(id,pos);
      if (!moved && Math.hypot(tap.x-pos.x,tap.y-pos.y)<7) return;
      moved=true;
      if (before) {
        const now=pair();
        if (screenName==="gallery") cmd("zoom "+(before.gap-now.gap)*.012);
        else boardGesture(before,now,Math.max(24,before.gap)/Math.max(24,now.gap));
      } else if (fingers.size===1) {
        cmd("drag "+(pos.x-prev.x)*.38+","+(prev.y-pos.y)*.38);
      }
    } else if (e.type!=="pointerdown") {
      fingers.delete(id);
      if (e.type==="pointerup" && !moved && !fingers.size) choose(pos.x,pos.y);
    }
  }
  for (const event of ["pointerdown","pointermove","pointerup","pointercancel","lostpointercapture"])
    window.addEventListener(event,gesture,{capture:true,passive:false});
  // A tap can open a confirmation dialog under the finger before WebView
  // dispatches its compatibility click. Only a fresh tap may confirm.
  window.addEventListener("touchstart",e=>{
    if (e.target===canvas || labels.contains(e.target)) e.preventDefault();
  },{capture:true,passive:false});
  window.addEventListener("click",e=>{
    if (boardTouch && e.isTrusted && e.detail && e.pointerType!=="mouse") {
      e.preventDefault();
      e.stopImmediatePropagation();
    }
  },true);
  window.addEventListener("blur",()=>fingers.clear());
  document.addEventListener("visibilitychange",()=>{
    if (handheld && document.hidden && !pilotExample) {
      fingers.clear();
      if (state && !animating && !dialog.firstChild && !state.result && !room) pauseGame();
    }
  });
}
