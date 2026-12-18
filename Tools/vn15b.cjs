const {chromium}=require('playwright'),assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-webgl','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required']});
 try{
 const p=await browser.newPage({viewport:{width:1440,height:810}}),errors=[];
 const go=x=>p.evaluate(x),wait=x=>p.waitForFunction(x,null,{timeout:45000}),delay=n=>p.waitForTimeout(n);
 const shot=name=>p.screenshot({path:"QA/VN15B/"+name+".jpg",quality:90});
 p.on('pageerror',e=>{console.log(e.message);errors.push(e.message)});
 p.on('console',m=>{if(m.type()==='error'||/Exception|shader error/i.test(m.text())){console.log(m.text().slice(0,130));errors.push(m.text())}});
 await p.goto("http://127.0.0.1:8765/?review=15b");
 await wait("ready && document.querySelector('.pilot-examples')");
 await go("options.quality=2;options.speed=.65;options.voiceOn=true;options.voice=.6;options.muted=false;apply()");
 await shot("library");
 const fs=require("node:fs"),dir="QA/tmp/cues15/", c=await p.context().newCDPSession(p);
 fs.mkdirSync(dir,{recursive:true});
 let recording=null;
 c.on("Page.screencastFrame",({data,metadata,sessionId})=>{
  c.send("Page.screencastFrameAck",{sessionId}).catch(()=>{});
  if(recording)recording.push({data,time:metadata.timestamp});
 });
 if(!process.env.QUICK)for(const [i,n] of Array.from({length:11},(_,i)=>i).entries())for(const k of [1,2]){
  await p.locator('.pilot-grid [data-nation="'+n+'"] .example').nth(k-1).click();
  await wait('pilotExample?.stage===2 && document.querySelector(".pilot-example .primary")');
  const before=await go("info.frame");
  assert(await go("info.data.version===7 && info.data.captureRevision===1 && pilotExample.n==="+n+" && pilotExample.k==="+k));
  await delay(300);await go("focusExample()");await delay(550);
  const film=k===1 && [3,5,6,8,9,10].includes(n);
  if(film){
   recording=[];
   await c.send("Page.startScreencast",{format:"jpeg",quality:90,maxWidth:1280,maxHeight:720,everyNthFrame:1});
   await delay(630);
  }
  await p.locator(".pilot-example .primary").click();
  await p.locator('.pilot-cue').waitFor({timeout:6000});
  await delay(400);
  const audio=await go("[speech?.src,speech?.currentTime,speech?.error?.message]");
  const voiceStart=film?await go("(Date.now()/1000)-speech.currentTime"):0;
  console.log(n,k,before,audio);
  assert(audio[0].endsWith("order-"+n+"-"+k+".ogg")&&audio[1]>0&&!audio[2]);
  await shot("order-"+n+"-"+k);
  await wait("!animating && info.frame==="+(before+1));
  assert(await go("info.data.moves.at(-1).skill==="+k));
  if(film){
   await delay(700);
   await c.send("Page.stopScreencast");
   const frames=recording;recording=null;
   assert(frames.length>4);
   const list=frames.map(({data,time},j)=>{
    const name=n+"-"+j+".jpg";
    fs.writeFileSync(dir+name,Buffer.from(data,"base64"));
    return [name,time-frames[0].time];
   });
   fs.writeFileSync(dir+n+".json",JSON.stringify({list,audio:voiceStart-frames[0].time}));
  }
  await p.locator(".pilot-example button").last().click();
  await wait("document.querySelector('.pilot-examples')");
 }
 await go("menu();setRule(3);togglePilot();");
 await shot("setup");
 await go("config.seed=1;config.red=4;config.blue=0;config.local=true;options.speed=2;setup()");
 await p.getByRole("button",{name:"Bắt đầu trận"}).click();
 await wait("state?.doctrine && document.querySelector('.handover')");
 await p.getByRole("button",{name:"Sẵn sàng"}).click();
 await go("selectPiece(state.units.find(u=>u.side===0&&u.k===4).id)");
 await wait("info.sel>0");
 assert(await go("info.moves.some(m=>m.skill===1)"));
 await shot("selected");
 await p.getByRole("button",{name:/Tuyến chắn/}).click({timeout:3500});
 await delay(450);await shot('target');
 await p.locator('.pilot-target').first().click({force:true});
 await wait("state.redWait===5 && !animating");
 await go("globalThis.saved=info.data;launch(saved)");
 await wait("!animating && state.redWait===5 && info.frame===1 && !dialog.querySelector('.meter')");
 await go('launch(saved,true)');await wait('screenName==="replay" && info.frame===0');
 await go('cmd("seek 1")');await wait("info.frame===1 && state.redWait===5");
 console.log("Live orders, save and replay passed");
 assert.deepEqual(errors,[]);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
