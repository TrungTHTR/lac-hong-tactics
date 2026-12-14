const {chromium}=require('playwright'),assert=require('node:assert/strict');
const channel=process.argv[2]||'chrome';
(async()=>{
 const browser=await chromium.launch({channel,args:['--enable-webgl','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required']});
 const p=await browser.newPage({viewport:{width:1440,height:900}});
 const go=e=>p.evaluate(e), wait=e=>p.waitForFunction(e,null,{timeout:65000});
 const click=name=>p.getByRole("button",{name,exact:true}).first().click({timeout:9000});
 const cell=n=>p.locator("button[data-p='"+n+"']").click({timeout:8000});
 const shot=async name=>{await p.waitForTimeout(500);await p.screenshot({path:'QA/tmp/reaction-'+channel+'-'+name+'.jpg',quality:91})};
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

  await go("launch({...fresh(),version:5,local:true,tactics:true,advanced:true,seed:1931})");
  await wait("state?.monsoon");await click("Sẵn sàng");
  await cell(50);await wait("info.sel>0");await cell(61);await frame(1);await pass(2);
  await guard(80,2);await pass(4);
  await guard(61,4);await pass(6);
  await cell(83);await wait("info.sel>0");
  const predicted=await go("info.returnDamage[info.moves.findIndex(m=>m.to===72)]");
  assert(predicted>0);await shot('before');
  await cell(72);await frame(7);
  assert(await go("state.reaction===17 && state.reactionDamage==="+predicted+"&&!state.units[17].watching"));
  await shot('after');
  await p.reload();await wait("ready&&unity&&mem.auto");await click("Tiếp tục");
  await wait("state?.monsoon&&info.frame===7");await click("Sẵn sàng");
  assert(await go("state.reaction===17 && state.reactionDamage==="+predicted+"&&!state.units[17].watching"));
  assert.deepEqual(errors,[]);
  console.log("Overwatch response, preview and reload passed, HP lost",predicted);
 }catch(e){console.error(errors.slice(0,4),await go("[screenName,info?.frame,state?.turn,info?.sel,dialog.innerText.slice(0,140)]"));await shot("fail");throw e}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
