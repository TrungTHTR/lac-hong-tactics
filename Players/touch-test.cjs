// Run with Node and Playwright after Players/build.py.
const {chromium}=require('playwright'), path=require('node:path'), assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
 try {
  const p=await browser.newPage({isMobile:true,hasTouch:true,viewport:{width:800,height:360}});
  const origin="https://appassets.androidplatform.net";
  await p.route("**/*",route=>{
    const url=new URL(route.request().url());
    if(url.origin!==origin) return route.abort();
    return route.fulfill({path:path.join("BuildPreview/Game",url.pathname)});
  });
  await p.goto(origin+"/index.html");
  await p.waitForFunction("ready && unity");
  await p.getByRole("button",{name:"Chơi mới"}).tap();
  for(const [width,height] of [[640,320],[800,360],[915,412]]) {
    await p.setViewportSize({width,height});
    const b=await p.getByRole("button",{name:"Bắt đầu trận"}).boundingBox();
    assert(b.y>=0 && b.y+b.height<=height && b.x>=0 && b.x+b.width<=width,JSON.stringify(b));
  }
  await p.getByRole("button",{name:"Bắt đầu trận"}).tap();
  await p.waitForFunction("state && points.length");
  await p.waitForTimeout(600);
  const cdp=await p.context().newCDPSession(p);
  const emit=(type,points)=>cdp.send("Input.dispatchTouchEvent",{type,touchPoints:points.map(([x,y],id)=>({x,y,id}))});
  const position=()=>p.evaluate(()=>points.slice(0,4));
  let before=await position();
  await emit('touchStart',[[350,190],[540,190]]);
  for(let k=1;k<=6;k++)await emit("touchMove",[[350-6*k,190],[540+6*k,190]]);
  await emit('touchEnd',[]);
  await p.waitForTimeout(400);
  let after=await position();
  assert(Math.abs(after[0]-before[0])>.01);
  await emit('touchStart',[[350,190],[540,190]]);
  for(let k=1;k<=6;k++)await emit("touchMove",[[350+9*k,190],[540+9*k,190]]);
  await emit('touchEnd',[]);
  await p.waitForTimeout(400);
  assert(Math.abs((await position())[0]-after[0])>.01);
  assert(await p.evaluate(()=>info.sel===0 && info.frame===0 && !dialog.firstChild));
  console.log("Touch layout, pinch, two-finger pan and no accidental orders OK");
 } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
