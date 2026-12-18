// Use the normal match HUD, independent of the training playback controls.
const {chromium}=require("playwright"),assert=require("node:assert/strict");
(async()=>{
 const b=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
 try{
  const page=await b.newPage({viewport:{width:1440,height:810}}),errors=[];
  page.on("pageerror",e=>errors.push(e.message));
  const go=e=>page.evaluate(e),wait=e=>page.waitForFunction(e,null,{timeout:60000});
  await page.goto("http://127.0.0.1:8765/");await wait("ready && unity");
  await go("options.speed=4;options.cinema=false;options.muted=true;apply()");
  for(const n of [3,5,6,8,9,10]){
   for(const k of [1,2]){
    await go("globalThis.fixture=pilotExamples['"+n+"-"+k+"'];launch({...fixture.data,local:true})");
    await wait("document.querySelector('.handover') && state?.doctrine");
    await page.getByRole("button",{name:"Sẵn sàng"}).click();
    await go("selectPiece(fixture.order.id,true)");
    await wait("info.sel===fixture.order.id && info.moves.some(m=>m.skill===fixture.order.skill)");
    const button=page.locator("button[onclick='chooseSkill("+k+")']");
    await button.click();await wait("skillMode===fixture.order.skill");
    await button.click();await wait("!skillMode");
    assert(await go("!state.redWait || state.side===1"));
    await button.click();
    const dest=await go("fixture.order.to");
    if(await go("fixture.order.op===11")){
      await page.getByRole("button",{name:/Kích hoạt/}).click();
    }else{
      const target=page.locator("[data-p='"+dest+"'] .pilot-target");
      await target.waitFor({timeout:4000});
      if(await go("fixture.order.op===2"))assert((await target.innerText()).includes("HP"));
      await target.click({force:true});
    }
    await wait("!animating && info.frame===fixture.data.moves.length+1");
    assert(await go("info.data.moves.at(-1).skill===fixture.order.skill && (fixture.side?state.blueWait:state.redWait)>0"));
    await go("globalThis.prev=info.data;launch(prev,true)");
    await wait("screenName==='replay' && !info.frame");
    await go("cmd('seek '+prev.moves.length)");
    await wait("info.frame===prev.moves.length && (fixture.side?state.blueWait:state.redWait)>0");
    await go("home()");await wait("!state && screenName==='menu'");
    console.log("HUD, cancel, order, replay",n,k);
   }
  }
  assert.deepEqual(errors,[]);
 } finally {await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
