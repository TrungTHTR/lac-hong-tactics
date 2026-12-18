const {chromium}=require("playwright"), assert=require("node:assert/strict");
(async()=>{
 const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
 try {
  for(const touch of [false,true]){
   const p=await browser.newPage({isMobile:touch,hasTouch:touch,viewport:touch?{width:844,height:390}:{width:1440,height:810}});
   const errors=[];
   p.on("pageerror",e=>{console.error(e);errors.push(e.message)});
   const go=s=>p.evaluate(s),wait=s=>p.waitForFunction(s,null,{timeout:45000});
   const click=loc=>touch?loc.tap():loc.click();
   await p.goto("http://127.0.0.1:8765/?review=15b");
   await wait("ready && document.querySelector('.pilot-examples')");
   await go("mem.auto={marker:15};options.speed=2;options.en="+touch+";apply();pilotLibrary()");
   for(const n of (touch?[10,9,8,6,5,3]:[3,5,6,8,9,10,0,1,2,4,7])){
    await click(p.locator('.pilot-grid [data-nation="'+n+'"] .example').first());
    for(const k of [1,2]){
     await wait('pilotExample?.stage===2 && document.querySelector(".pilot-example:not(.debrief) .primary")');
     assert(await go("pilotExample.n==="+n+" && pilotExample.k==="+k));
     const frame=await go("info.frame");
     await click(p.locator(".pilot-example .primary"));
     await wait("!animating && document.querySelector('.debrief') && info.frame==="+(frame+1));
     const panel=p.locator(".debrief"),txt=await panel.innerText();
     console.log(touch?"en":"vi",n,k,txt.split("\n")[1]);
     assert(txt.includes(touch?"Counter · ":"Khắc chế · ")&&!/undefined|NaN/.test(txt));
     assert(await go("mem.auto.marker===15 && info.data.moves.at(-1).skill==="+k));
     if(n===5&&k===1 || n===10&&k===2){
      await p.waitForTimeout(1400);
      await p.screenshot({path:"QA/VN15B/debrief-"+(touch?"touch-":"")+n+".jpg",quality:91});
     }
     assert(await panel.evaluate(e=>e.scrollWidth<=e.clientWidth+1 && e.scrollHeight<=e.clientHeight+1 && e.getBoundingClientRect().top>=0));
     await click(k===1?panel.locator(".alternate"):panel.locator("button").last());
    }
    await wait("document.querySelector('.pilot-examples')");
   }
   assert.deepEqual(errors,[]);
   await p.close();
  }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
