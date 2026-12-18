const {chromium}=require("playwright"),assert=require("node:assert/strict"),fs=require("node:fs");
const folder="QA/tmp/camera/";
fs.mkdirSync(folder,{recursive:true});
(async()=>{
 const b=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
 try{
 for(const mobile of [false,true]){
  const p=await b.newPage({isMobile:mobile,hasTouch:mobile,viewport:mobile?{width:915,height:412}:{width:1440,height:810}});
  const go=x=>p.evaluate(x),pause=n=>p.waitForTimeout(n),shot=n=>p.screenshot({path:folder+n+".jpg",quality:93});
  const errors=[];
  p.on("pageerror",e=>errors.push(e.message));
  p.on("console",m=>{
   if(m.type()==="error"||/Exception|shader error|not supported/i.test(m.text())) {
    console.log(m.text().slice(0,190));
    if(!/^Hidden\/(CoreSRP\/CoreCopy|Universal Render Pipeline\/StencilDitherMaskSeed|Universal\/HDRDebugView) shader/.test(m.text()))errors.push(m.text().slice(0,120));
   }
  });
  // Count actual offscreen multisample requests in the WebGL player.
  await p.addInitScript(()=>{
    window.msaa=[];
    const proto=WebGL2RenderingContext.prototype, allocate=proto.renderbufferStorageMultisample;
    proto.renderbufferStorageMultisample=function(...args){
      const result=allocate.apply(this,args);
      if(args[3]>=600 && args[4]>=300) window.msaa.push([args[1],this.getRenderbufferParameter(args[0],this.RENDERBUFFER_SAMPLES)]);
      return result;
    };
  });
  await p.goto("http://127.0.0.1:8765/");
  await p.waitForFunction("unity && ready",null,{timeout:80000});
  await go('options.quality=2;options.resolution=1;options.muted=true;apply();launch({...fresh(),local:true})');
  await p.waitForFunction('state && points.length && screenName==="board"',null,{timeout:60000});
  await pause(1000);
  const point=()=>go("points.slice(262,264)");
  const initial=await point();
  console.log({mobile,initial});
  if(!mobile){
   await shot("board");
   await go('cmd("zoom -12")');await pause(450);
   await p.keyboard.down("w");await p.keyboard.down("ArrowRight");
   try{await p.waitForFunction('Math.abs(points[262]-.5)<.015 && Math.abs(points[263]-.5)<.04',null,{timeout:7500})}
   finally{await p.keyboard.up("w");await p.keyboard.up("ArrowRight");console.log("corner",await point());await shot("corner")}
   await p.keyboard.down("a");await pause(1220);await p.keyboard.up("a");await pause(500);
   await shot("north");
   await go('options.shadows=false;apply()');await pause(650);await shot("shadow-off");
   for(const level of [0,1,2]){await go("options.shadows=true;options.quality="+level+";apply()");await pause(900);await shot("preset"+level)}
   await go('cmd("reset")');await pause(600);
   assert(Math.abs((await point())[0]-initial[0])<.01);
   await go('cmd("drag 180,0")');await pause(400);const flipped=await point();
   await p.keyboard.down("ArrowUp");await pause(550);await p.keyboard.up("ArrowUp");await pause(400);
   assert((await point())[1]>flipped[1]);
   await go('pauseGame()');await pause(300);const paused=await point();
   await p.keyboard.down("d");await pause(400);await p.keyboard.up("d");assert.deepEqual(await point(),paused);
  }else{
   const cdp=await p.context().newCDPSession(p);
   const send=(type,arr)=>cdp.send("Input.dispatchTouchEvent",{type,touchPoints:arr.map(([x,y],id)=>({x,y,id}))});
   await send("touchStart",[[345,190],[525,190]]);
   for(let i=1;i<=8;i++)await send("touchMove",[[345-i*8,190],[525+i*8,190]]);
   await send("touchEnd",[]);await pause(500);
   const zoom=await point();console.log({zoom});
   assert(zoom[0]>initial[0]+.04);
   await send("touchStart",[[345,148],[525,148]]);
   for(let i=1;i<=10;i++)await send("touchMove",[[345-i*6,148+i*12],[525-i*6,148+i*12]]);
   await send("touchEnd",[]);await pause(550);
   const pan=await point();console.log({pan});await shot("touch");
   assert(pan[0]<zoom[0]-.02 && pan[1]>zoom[1]+.1);
   assert(await go("!info.sel && !info.data.moves.length && !dialog.firstChild"));
  }
  console.log("MSAA requested/actual",await go("Array.from(new Set(msaa.map(x=>x.join('/'))))"));
  assert.deepEqual(errors,[]);await p.close();
 }
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
