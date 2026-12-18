// WebGL review. Capture actual frames from a local player, without editing the board.
const {chromium}=require('playwright'),fs=require('node:fs'),assert=require('node:assert/strict');
const folder='QA/VN14/',tmp='QA/tmp/vn14/';
for(const dir of [folder,tmp])fs.mkdirSync(dir,{recursive:true});
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-webgl','--disable-background-timer-throttling']});
 const p=await b.newPage({viewport:{width:1440,height:810}}),errors=[];
 const go=x=>p.evaluate(x),delay=n=>p.waitForTimeout(n),wait=x=>p.waitForFunction(x,null,{timeout:60000});
 const shot=async(name,dir=folder)=>p.screenshot({path:dir+name+'.jpg',quality:93});
 const study=async i=>{
   await go('study('+i+')');
   await wait('info?.data?.lesson==='+i+' && !animating && !dialog.innerHTML && state?.monsoon');
 };
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{
   if(/^Hidden\/(CoreSRP\/CoreCopy|Universal Render Pipeline\/StencilDitherMaskSeed|Universal\/HDRDebugView) shader is not supported/.test(m.text())){
     console.warn(m.text().trim());return;
   }
   if(m.type()==='error'||/Exception|shader error|shader is not supported/i.test(m.text()))errors.push(m.text().slice(0,240))});
 try{
  await p.goto('http://127.0.0.1:8765/');
  await wait('unity && ready');
  await go('options.quality=2;options.resolution=1;options.muted=true;apply();menu();lessons(0)');
  assert.equal(await p.locator('.levels button').count(),16);
  await go('lessons(8)');
  assert.equal(await p.locator('.levels button').count(),24);
  await go('fieldGuide(6)');
  await p.evaluate(()=>Promise.all([...document.images].map(i=>i.decode())));
  await shot('guide');
  for(let i=0;i<10;i++){
    await go('fieldGuide('+i+')');
    assert.equal(await p.locator('.chapters .on').count(),1);
    assert(await p.locator('.field-guide section').evaluate(e=>e.scrollWidth<=e.clientWidth+2));
  }
  await go('fieldGuide(2)');
  await p.getByRole('button',{name:'Thực hành',exact:true}).click();
  await wait('info?.data?.lesson===22');
  await go("selectPiece(info.sourceId)");
  await wait("info.sel===info.sourceId");
  await go('orderMode("work");target(info.goal)');
  await delay(500);
  await shot('engineer');
  await p.locator('#orders button.primary').first().click();
  await wait('state.result===1');
  await go('home()'); await wait('!state');
  await go('gallery={kind:5,nation:0,preview:1};showGallery()');
  await wait("screenName==='gallery' && !dialog.innerHTML");
  for(const q of [2,1,0]){
    await go('options.quality='+q+';apply()');
    await delay(950);
    await go("cmd('demo vehicle')");
    await wait('animating');
    const start=Date.now();
    await delay(1260);
    let i=0;
    while(Date.now()-start<3220 && await go("animating")){
      await shot('burst-'+q+'-'+String(i++).padStart(2,'0'),tmp);
    }
    assert(i>=3);
    await wait('!animating');
    console.log('Impact',q,i);
  }
  await go("home()");await wait("screenName==='menu'");
  for(const [id,q,name] of [[39,2,'storm'],[33,1,'rain'],[38,2,'mist']]){
    await go('options.quality='+q+';apply()');
    await study(id);
    await go("cmd('drag -17,-11');cmd('zoom -4')");
    await delay(3890);
    assert.equal(await go("state.weather"),id===39?3:id===33?2:4);
    assert(await go("!document.querySelector('#mist').hidden"));
    await shot(name);
  }
  await go("options.fx=false;apply()");
  assert(await go("!document.body.dataset.sky && !document.querySelector('#mist').hidden"));
  await study(28);
  await go("selectPiece(info.sourceId)");
  await wait('info.sel>0'); await go('target(info.goal)');
  await wait('info.frame===1 && !animating');
  await go("cmd('end')");
  await wait("state.result && dialog.innerHTML");
  assert(await go("!mem.done.includes(28)"));
  await p.locator('#dialog').getByRole('button',{name:'Làm lại',exact:true}).click();
  await wait("info.frame===0 && !state.result");
  await go("selectPiece(state.board[49])"); // f5, infantry before tank
  await wait("info.sel===state.board[49]");
  await go("target(50)");
  await wait("!animating && info.frame===1");
  await go("selectPiece(info.sourceId)");
  await wait("info.sel===info.sourceId");
  await go("target(info.goal)");
  await wait("state.result===1 && mem.done.includes(28)");
  await go("home()"); await wait('!state');
  await p.setViewportSize({width:800,height:360});
  await go("document.documentElement.classList.add('touch');fieldGuide(8)");
  await delay(240);await shot('touch-guide');
  assert(await go("document.querySelector('.card').scrollWidth<=document.querySelector('.card').clientWidth+2"));
  assert(await go("document.querySelector('.field-guide .primary').getBoundingClientRect().bottom <= innerHeight"));
  assert.deepEqual(errors,[]);
  console.log('VN-14 academy, alternative win, failed turn, visibility, weather and graphics passed');
 }catch(e){console.error(errors.slice(-5),await go('document.body.innerText.slice(-300)'));await shot('failure',tmp);throw e}
 finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
