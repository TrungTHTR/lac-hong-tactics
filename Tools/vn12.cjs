const {chromium}=require('playwright'),assert=require('node:assert/strict');
const channel=process.argv[2]||'chrome';
(async()=>{
 const browser=await chromium.launch({channel,args:['--enable-webgl','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required']});
 const p=await browser.newPage({viewport:{width:1440,height:900}});
 const go=e=>p.evaluate(e), wait=e=>p.waitForFunction(e,null,{timeout:65000});
 const click=name=>p.getByRole("button",{name,exact:true}).first().click({timeout:9000});
 const cell=n=>p.locator("button[data-p='"+n+"']").click({timeout:8000});
 const shot=async name=>{await p.waitForTimeout(500);await p.screenshot({path:'QA/tmp/v12-'+channel+'-'+name+'.jpg',quality:91})};
 const errors=[];
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(/Exception|undefined symbol/.test(m.text()) || m.type()==="error")errors.push(m.text())});
 const frame=n=>wait("!animating && info.frame==="+n);
 async function pass(n){
   await click('Kết thúc lượt');await frame(n);await click('Sẵn sàng');
 }
 async function guard(cellId,n) {
  await cell(cellId);await wait("info.sel>0");
  await click("Cảnh giới");
  await wait("document.querySelector('#ordersMap circle')");
  if(!n && await go("info.data.local")) await shot("watch");
  await click("Cảnh giới · 1 lệnh");await frame(n+1);
  assert(await go("state.units[state.board["+cellId+"]].watching"));
 }
 try{
  await p.goto("http://127.0.0.1:8765/");
  await wait("ready&&unity");
  await click("Chơi mới");await click("Hai người");
  await p.locator('select').first().selectOption('3');
  await go("config.seed=1931");
  await click("Bắt đầu trận");await wait("state?.monsoon");await click("Sẵn sàng");
  assert(await go("info.data.version===5&&state.weather===3&&state.surface.includes(2)&&!rainBed.paused"));
  await p.locator(".forecast").click();
  assert(await go("dialog.innerText.includes('Ngập nông')"));await click("Đóng");
  await guard(47,0);
  await p.reload();await wait("ready&&unity&&mem.auto");await click("Tiếp tục");
  await wait("state?.monsoon&&info.frame===1");await click("Sẵn sàng");
  assert(await go("state.units[16].watching && state.steps===1"));
  const next=await go("state.outlook");
  await pass(2);await guard(80,2);await pass(4);
  assert.deepEqual(await go("state.surface"),next);
  assert(await go("state.weather===0 && !state.units[16].watching && (!rainBed||rainBed.paused)"));
  const aircraft=await go('state.board[15]');
  await cell(15);await wait("info.sel>0");
  const dest=await go("info.moves.find(m=>m.op===0 && m.to===59)?.to");
  assert(Number.isInteger(dest));
  await p.locator("button[data-p='"+dest+"']").hover();await wait("document.querySelector('#ordersMap path')");
  await shot("flight");await cell(dest);await frame(5);await pass(6);
  await guard(80,6);await pass(8);
  assert(await go("state.night&&state.weather===4&&info.stride["+aircraft+"]===4"));
  await p.waitForTimeout(3900);await shot("mist");
  await guard(47,8);await pass(10);await guard(80,10);await pass(12);
  assert(await go("state.night&&state.weather===2&&info.stride["+aircraft+"]===3&&!rainBed.paused"));
  await p.waitForTimeout(3900);await shot("rain");
  await go("cmd('resign')");await wait("state.result>0");await click("Xem lại");
  await wait("screenName==='replay' && info.frame===0");
  await go("cmd('seek 1')");await frame(1);
  assert(await go("state.units[16].watching && state.weather===3"));
  await click("Xanh");await wait("state.perspective===2");
  assert.equal(await p.locator(".history").count(),0);
  await go("home()");await wait("!state");
  await go("launch({...fresh(),version:5,tactics:true,advanced:true,seed:42,level:2})");
  await wait("state?.monsoon&&!animating");await guard(47,0);await click("Kết thúc lượt");
  await wait("state.turn>=3 && !animating && !info.ai");
  assert(await go("!state.units[16].watching"));
  assert.deepEqual(errors,[]);
  console.log(channel,"VN-12 overwatch, v5 persistence, climate cycle, flight, replay, AI passed");
 }catch(e){console.error(errors.slice(0,4),await go("[screenName,info?.frame,state?.turn,info?.sel,dialog.innerText.slice(0,140)]"));await shot("fail");throw e}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
