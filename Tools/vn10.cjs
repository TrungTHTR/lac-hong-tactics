const {chromium}=require('playwright'),assert=require('node:assert/strict');
const channel=process.argv[2]||'chrome';
(async()=>{
 const browser=await chromium.launch({channel,args:['--enable-webgl','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required']});
 const p=await browser.newPage({viewport:{width:1440,height:900}});
 const go=e=>p.evaluate(e), wait=e=>p.waitForFunction(e,null,{timeout:60000});
 const click=name=>p.getByRole("button",{name,exact:true}).first().click({timeout:9000});
 const cell=n=>p.locator("button[data-p='"+n+"']").click({timeout:9000});
 const shot=name=>p.screenshot({path:'QA/tmp/v10-'+channel+'-'+name+'.jpg',quality:90});
 const errors=[];
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(/Exception|undefined symbol/.test(m.text()) || m.type()==="error")errors.push(m.text())});
 try {
  await p.goto('http://127.0.0.1:8765/');
  await wait('ready&&unity');
  // Replay VN-10 rules from an existing version 3 record.
  await go("launch({...fresh(),version:3,tactics:true,advanced:true,seed:42,local:true})");
  await wait('state?.advanced && !animating');
  await click("Sẵn sàng"); await p.waitForTimeout(650);
  assert(await go('state.modern && info.data.version===3 && state.seed>0 && state.tiles.length===132 && state.units.filter(u=>u.k===1&&u.hp===12).length===4'));
  console.log('Map',await go('[state.seed,state.weather,state.forecast]'));
  await shot('board');
  await p.locator('.forecast').click();
  assert(await go("dialog.innerText.includes('Đá ngầm')"));await click('Đóng');
  await cell(15);await wait('info.sel>0');
  assert(await go("document.querySelectorAll('#zones polygon').length===3"));
  await cell(46); await wait("info.sel===state.board[46]");
  assert(await go("info.moves.some(m=>m.to===44 || m.to===68)"));
  await cell(44);await wait('info.frame===1 && !animating');
  assert(await go("state.board[44]>0 && state.units[state.board[44]].k===2"));
  const before=await go("JSON.stringify([state.tiles,state.weather,state.forecast])");
  await click("Kết thúc lượt");await wait('info.frame===2&&!animating');await click("Sẵn sàng");
  assert.equal(await go("JSON.stringify([state.tiles,state.weather,state.forecast])"),before);
  await go("cmd('select '+state.board[83])");await wait("info.sel>0");
  await go("cmd('play 0')");await wait("info.frame===3&&!animating");await click("Kết thúc lượt");
  await wait("info.frame===4&&!animating");await click("Sẵn sàng");
  assert.equal(await go("state.weather"),JSON.parse(before)[2]);
  await p.reload();await wait("ready && unity && mem.auto");await click("Tiếp tục");await wait("state?.advanced && info.frame===4");
  await click("Sẵn sàng");
  await go("launch(info.data,true)");await wait("screenName==='replay'&&info.frame===0");
  assert.equal(await go("JSON.stringify([state.tiles,state.weather,state.forecast])"),before);
  await go("home()");await wait("!state");
  await go("launch({...fresh(),advanced:true,tactics:true,seed:42,level:0})");
  await wait("state?.seed===42 && !animating");
  await cell(50);await wait("info.sel>0");await cell(61);
  await wait("info.frame===1 && !animating");await click("Kết thúc lượt");
  await wait("state.turn>=3 && !animating && !info.ai");
  await shot("ai");
  await go("home()");await wait("!state");
  await go("launch({...fresh(),version:2,tactics:true,local:true})");await wait("state && !state.modern");
  assert(await go("state.units.filter(u=>u.k===1&&u.hp===10).length===4"));
  await go("home()");await wait("!state");
  await go("launch({...fresh(),local:true})");await wait("state?.modern && !state.tactical");
  for (const [from,to,frame] of [[15,59,1],[87,76,2]]) {
    await cell(from);await wait("info.sel>0");await cell(to);
    await wait("!animating && info.frame==="+frame);
  }
  await cell(59);await wait("info.sel>0");
  assert(await go("info.moves.some(m=>m.to===92 && m.op===5)"));
  await cell(92); await wait("info.frame===3 && !animating");
  assert(await go("state.units.filter(u=>u.hp>0).length===37 && state.units[state.board[92]].k===7"));
  assert.deepEqual(errors,[]);
  console.log(channel,"OK setup, hotseat, terrain, guard, swim, weather, autosave, replay, AI, old rules");
 }catch(e){console.error(errors.slice(0,3),await go("[screenName,info?.frame,dialog.innerText.slice(0,130)]"));await shot('fail');throw e}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
