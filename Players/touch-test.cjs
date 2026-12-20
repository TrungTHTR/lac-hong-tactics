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
  await p.waitForFunction("ready && unity",null,{timeout:60000});
  assert(await p.evaluate(()=>packaged && handheld));
  await p.evaluate(()=>pilotLibrary());
  assert.equal(await p.locator(".pilot-grid .example").count(),22);
  for(const [n,k] of [[9,1],[10,2]]){
    await p.locator('.pilot-grid [data-nation="'+n+'"] .example').nth(k-1).tap();
    await p.waitForFunction("pilotExample?.stage===2");
    await p.locator(".pilot-example .primary").tap();
    await p.locator(".debrief").waitFor();
    assert(await p.evaluate(([nation,skill])=>info.data.version===7 && pilotExample.n===nation &&
      info.data.moves.at(-1).skill===skill,[n,k]));
    await p.locator(".debrief button").last().tap();
    await p.locator(".pilot-grid").waitFor();
  }
  await p.evaluate(()=>menu());
  console.log("Offline WebGL library, Ridge trail and Bunker breach OK");
  await p.getByRole("button",{name:"Cài đặt",exact:true}).tap();
  await p.locator(".preferences select").nth(1).selectOption("1");
  await p.locator("input[onchange*='prefs.muted']").check();
  await p.getByRole("button",{name:"Hoàn tất"}).tap();
  assert(await p.evaluate(()=>silent && options.quality===1));
  await p.getByRole("button",{name:"Luật và video"}).tap();
  await p.locator(".academy nav button").nth(4).tap();
  await p.waitForFunction("document.querySelector('video')?.currentTime>.15");
  await p.screenshot({path:"QA/tmp/mobile-film.png"});
  await p.getByRole("button",{name:"Đóng"}).tap();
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
  await p.locator("button[data-p='50']").tap();
  await p.waitForFunction("info.sel===state.board[50]");
  await p.locator("button[data-p='61']").tap();
  await p.waitForFunction("info.frame>=1 && !dialog.firstChild");
  await p.waitForFunction("info.frame===2 && !animating && info.canUndo",null,{timeout:60000});
  await p.locator(".undo-action").tap();
  await p.waitForFunction("info.undone && !info.frame && !mem.auto.data.moves.length");
  assert(await p.evaluate(()=>state.board[50] && !state.board[61] && !info.canUndo));
  console.log("Offline touch undo after AI reply OK");
  console.log("Mobile settings, academy playback, touch layout, pinch, pan, direct move and no accidental orders OK");
 } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
