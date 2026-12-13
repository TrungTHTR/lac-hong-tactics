// Exercise the on-screen controls, not just the underlying match object.
const {chromium}=require('playwright'), assert=require('node:assert/strict'),fs=require("node:fs");
(async()=>{
 const channel=process.argv[2]||"chrome";
 const browser=await chromium.launch({channel,args:["--enable-webgl","--enable-unsafe-swiftshader","--autoplay-policy=no-user-gesture-required"]});
 const p=await browser.newPage({viewport:{width:1366,height:768}});
 const errors=[], seen=[];
 const wait=e=>p.waitForFunction(e,null,{timeout:45000});
 const go=e=>p.evaluate(e);
 const click=s=>p.getByRole("button",{name:s,exact:true}).first().click({timeout:8500});
 const shot=name=>p.screenshot({path:"QA/tmp/v08-"+channel+"-"+name+".png"});
 const cell=s=>s.charCodeAt(0)-97+11*(Number(s.slice(1))-1);
 const at=s=>p.locator('button[data-p="'+cell(s)+'"]').click({timeout:6400});
 const order=async(a,z)=>{
   const f=await go("info.frame");
   await at(a);await wait("info.sel===state.board["+cell(a)+"]");
   await at(z);
   assert.equal(await go("dialog.childElementCount"),0);
   await wait("!animating&&info.frame==="+(f+1));
 };
 p.on("pageerror",e=>errors.push(e.message));
 p.on("console",m=>{if(m.type()==="error"||/Exception/.test(m.text()))errors.push(m.text())});
 p.on("response",r=>{if(r.status()>=400)errors.push(r.url());if(r.url().includes("voices"))seen.push(r.url())});
 try{
   await p.goto("http://127.0.0.1:8765/");
   await wait("ready&&unity");
   await click("Tắt âm thanh");assert(await go("silent && !music.volume"));
   await click("Cài đặt");
   await p.locator(".preferences select").nth(1).selectOption("1");
   await p.locator("input[onchange*='prefs.water']").uncheck();
   await shot("settings");
   await click("Hoàn tất");
   await p.reload();await wait("ready && unity");
   assert(await go("silent && !options.water && options.quality===1 && options.resolution===.85"));
   await click("Bật âm thanh");await click("Cài đặt");await click("Nghe thử thoại");
   await wait("speech && speech.currentTime>0");
   await click("Hoàn tất");
   await click("Luật và video");
   for(let i=0;i<9;i++){
     if(i)await p.locator(".academy nav button").nth(i).click();
     await wait("document.querySelector('video')?.readyState>=2");
     await go("document.querySelector('video').play()");
     await p.waitForTimeout(390);
     console.log(i,await go("Array.from(document.querySelectorAll('video'),v=>[v.currentTime,v.paused,v.duration,v.error?.message,v.getVideoPlaybackQuality().totalVideoFrames])"));
     await wait("document.querySelector('video')?.currentTime>0.15");
     if(i===4)await shot("academy");
     assert(await go("document.querySelector('video').duration>4"));
     await go("document.querySelector('video').currentTime=2.8");
     await wait("!document.querySelector('video').seeking");
   }
   await click("Luật từng quân");
   await wait("document.querySelectorAll('.help img').length===11 && [...document.querySelectorAll('.help img')].every(i=>i.naturalWidth>200)");
   await shot("manual");await click("Đóng");
   await click("Chơi mới");await click("Hai người");await p.locator("select").first().selectOption("2");
   await p.locator("select").nth(1).selectOption("3");
   await click("Bắt đầu trận");
   await wait("state?.minimal && state.units.filter(u=>u.hp>0).length===26");
   await order("g2","c6"); await order("h8","h7"); await order("c6","c8");
   assert(await go("state.check && state.units[state.board[79]].hero && document.querySelector('.medal.active') && !!document.querySelector('#signal strong')"));
   await shot("check");
   await order("g12","h12");
   assert(await go("!state.check && state.units[state.board[79]].hero && !document.querySelector('.medal.active')"));
   assert(seen.some(url=>url.includes("voices/3-9-")));
   await p.reload();await wait("ready && unity && mem.auto");await click("Tiếp tục");
   await wait("state?.minimal && info.frame===4 && state.units[state.board[79]].hero");
   await go("launch(info.data,true)");await wait("screenName==='replay' && info.frame===0");
   await go("cmd('seek 3')");await wait("state.check && document.querySelector('.medal.active')");
   await go("cmd('seek 2')");await wait("!state.check && !document.querySelector('.medal')");
   await go("home()");await wait("!state");await go("launch({...fresh(),version:2,local:true})");await wait("state&&info.frame===0");
   await order("e2","e6");await order("k8","k7");await at("e6");
   await wait("info.sel && document.querySelector('#zones polygon') && document.querySelector('.risk')");
   await at("e9");
   assert(await go("!!document.querySelector('#orders') && !dialog.firstChild"));
   await click("Hủy");
   await at("g8");await wait("info.frame===3 && !animating");
   assert(await go("state.units.filter(u=>u.hp>0).length===37 && state.units[state.board[83]].side===1 && info.data.moves[2].op===5"));
   assert.deepEqual(errors,[]);
   console.log(channel,"Settings, 9 videos, 11 photos, selection audio, minimal, check, hero, replay, direct play, action bar and flight OK");
 }catch(e){console.error(errors.slice(0,4),await go("[screenName,info?.frame,dialog.innerText.slice(0,150)]"));await shot("error");throw e}
 finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
