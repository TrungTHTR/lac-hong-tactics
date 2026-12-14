const {chromium}=require('playwright'),assert=require('node:assert/strict');
const channel=process.argv[2]||'chrome';
(async()=>{
 const browser=await chromium.launch({channel,args:['--enable-webgl','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required']});
 const p=await browser.newPage({viewport:{width:1440,height:900}});
 const go=e=>p.evaluate(e), wait=e=>p.waitForFunction(e,null,{timeout:35000});
 const click=name=>p.getByRole("button",{name,exact:true}).first().click({timeout:9000});
 const cell=n=>p.locator("button[data-p='"+n+"']").click({timeout:8000});
 const shot=async name=>{await p.waitForTimeout(500);await p.screenshot({path:'QA/tmp/v11-'+channel+'-'+name+'.jpg',quality:91})};
 const errors=[];
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(/Exception|undefined symbol/.test(m.text()) || m.type()==="error")errors.push(m.text())});
 const frame=n=>wait("!animating && info.frame==="+n);
 async function pass(n){
   await click('Kết thúc lượt');await frame(n);await click('Sẵn sàng');
 }
 async function blue(n){
   await cell(83);await wait("info.sel>0");
   await go("cmd('play '+info.moves.findIndex(m=>m.op===0))");await frame(n);await pass(n+1);
 }
 try {
  await p.goto('http://127.0.0.1:8765/');
  await wait("ready&&unity");
  await click('Chơi mới'); await click('Hai người');
  await p.locator('select').first().selectOption('3');
  await go("config.seed=42;config.version=4");
  await click('Bắt đầu trận');await wait('state?.frontier');await click('Sẵn sàng');
  assert(await go("info.data.version===4&&state.board[127]===0&&state.board[6]===1&&state.sight.length===132&&state.perspective===1"));
  await shot('dawn');
  const site=await go("[36,37,41,42,43].find(p=>!state.tiles[p]&&!state.board[p])");
  assert(site);
  const eng=site<40?47:53;
  console.log('construction',eng,site);
  await cell(eng);await wait("info.sel>0");await click('Công trình');await cell(site);
  await shot('choices');
  await p.locator('#orders button').filter({hasText:'Xây công sự'}).click({timeout:7000});await frame(1);
  assert(await go("state.tiles["+site+"]===9"));
  await pass(2);
  assert(await go("state.tiles["+site+"]===0 && state.perspective===2"));
  await cell(83);await wait('info.sel>0');await cell(72);await frame(3);await pass(4);
  await cell(eng);await wait("info.sel>0");await click('Công trình');await cell(site);
  await p.locator('#orders button').filter({hasText:'Xây công sự'}).click({timeout:7000});
  await frame(5);assert(await go("state.tiles["+site+"]===8 && state.durability["+site+"]===8"));
  await pass(6);await cell(72);await wait("info.sel>0");await cell(83);await frame(7);await pass(8);
  assert(await go("state.night && state.phase===2 && nightSounds && !nightSounds.paused"));
  await shot('night');
  await cell(eng);await wait("info.sel>0");await click("Công trình");await cell(site);
  await p.locator('#orders button').filter({hasText:'Phá địa hình'}).click({timeout:7000});
  await frame(9);assert(await go("state.durability["+site+"]===5"));
  await p.reload();await wait("ready&&unity&&mem.auto");await click("Tiếp tục");
  await wait("state?.night&&info.frame===9");await click("Sẵn sàng");
  assert(await go("state.durability["+site+"]===5"));
  await go("cmd('resign')");await wait("state.result>0");await click('Xem lại');
  await wait("screenName==='replay'&&info.frame===0");
  await go("cmd('seek 5')");await frame(5);
  assert(await go("state.board[127]!==0 && state.tiles["+site+"]===8"));
  await click("Xanh");await wait("state.perspective===2");
  assert(await go("state.tiles["+site+"]===0 && !state.board[6] && !document.querySelector('.history')"));
  await click("Đỏ");await wait("state.perspective===1");
  assert(await go("state.tiles["+site+"]===8 && !state.board[127]"));
  await click("Toàn bàn");await wait("state.perspective===0");assert(await p.locator('.history').count());await shot('replay');
  await go("home()");await wait("!state");
  await go("launch({...fresh(),version:4,tactics:true,advanced:true,seed:42,level:2})");
  await wait("state?.frontier&&!animating");
  await cell(50);await wait("info.sel>0");await cell(61);await frame(1);await click("Kết thúc lượt");
  await wait("state.turn>=3 && !animating && !info.ai");await shot('ai');
  assert.deepEqual(errors,[]);
  console.log(channel,"VN-11 fog, field works, day/night, persistence, replay, AI OK");
 }catch(e){console.error(errors.slice(0,5),await go("[screenName,info?.frame,state?.turn,dialog.innerText.slice(0,110)]"));await shot('fail');throw e}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
