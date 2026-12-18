const {chromium}=require('playwright'),assert=require('node:assert/strict');
(async()=>{
 require("node:fs").mkdirSync("QA/CaptureRules",{recursive:true});
 const browser=await chromium.launch({channel:'chrome',args:['--enable-webgl','--enable-unsafe-swiftshader']});
 try {
  for(const mobile of [false,true]){
   const page=await browser.newPage({hasTouch:mobile,isMobile:mobile,viewport:mobile?{width:844,height:390}:{width:1366,height:768}});
   const faults=[];
   page.on('pageerror',e=>faults.push(e.message));
   await page.goto('http://127.0.0.1:8765/');
   const wait=q=>page.waitForFunction(q,null,{timeout:60000});
   await wait("ready && unity");
   await page.evaluate("options.en="+mobile+";apply();menu()");
   const shortcut=page.locator(".tools .capture-link");
   assert(await shortcut.evaluate(button=>{
     const r=button.getBoundingClientRect();
     return r.right<=innerWidth && r.top>=0 && button.contains(document.elementFromPoint(r.left+r.width/2,r.top+r.height/2));
   }));
   await page.screenshot({path:"QA/CaptureRules/menu"+(mobile?"-touch":"")+".jpg",quality:90});
   await shortcut.click();
   await page.locator(".rule-tabs button").nth(1).click();
   assert.equal(await page.locator(".rule-drills button").count(),4);
   await page.locator(".capture-guide .split button").first().click();
   await page.locator('nav button[onclick="academy()"]').click();
   assert.equal(await page.evaluate("chapters().length"),15);
   for(let i=0;i<15;i++){
    await page.locator(".academy nav button").nth(i).click();
    await wait("document.querySelector('#lesson-video')?.currentTime>.08");
    const metadata=await page.evaluate(()=>{
     const v=document.querySelector('#lesson-video'),nav=document.querySelector('.academy nav'),active=nav.querySelector('.on');
     return [v.videoWidth,v.videoHeight,v.duration,v.poster,active.getBoundingClientRect().top>=nav.getBoundingClientRect().top-1];
    });
    assert(metadata[0]===960 && metadata[1]===540 && metadata[2]>4 && metadata[3].endsWith("/"+i+".jpg") && metadata[4],JSON.stringify(metadata));
    if(i===14)await page.screenshot({path:"QA/CaptureRules/academy-"+i+(mobile?"-touch":"")+".jpg",quality:90});
   }
   await page.locator(".academy .capture-link").click();
   assert(await page.locator(".rule-tabs button").nth(2).evaluate(b=>b.classList.contains("on")));
   for(let i=0;i<4;i++){
    await page.locator(".rule-tabs button").nth(i).click();
    const card=page.locator(".capture-guide");
    assert.equal(await card.locator(".rule-drills button").count(),[1,4,4,2][i]);
    await page.waitForFunction("document.querySelector('.capture-sheet img')?.naturalWidth>0");
    assert(await card.evaluate(e=>e.scrollWidth<=e.clientWidth+1));
    if(i===2)await page.screenshot({path:"QA/CaptureRules/guide"+(mobile?"-touch":"")+".jpg",quality:92});
   }
   await page.locator(".capture-guide .split button").first().click();
   await page.locator(".academy section .row button").first().click();
   await wait("info?.data?.lesson===4");
   await page.evaluate("pauseGame()");
   await page.locator('button[onclick*="captureGuide"]').click();
   assert(await page.locator(".rule-tabs button").nth(2).evaluate(b=>b.classList.contains("on")));
   assert.equal(await page.locator(".rule-drills, .capture-sheet figure button").count(),0);
   await page.locator(".capture-sheet .primary").click();
   assert(await page.evaluate("info.data.lesson===4 && info.frame===0 && !dialog.firstChild"));
   await page.evaluate("home()");
   await wait("!state");
   await page.evaluate("lessons(0)");
   assert.equal(await page.locator(".levels button").count(),17);
   await page.locator(".card .row button").first().click();
   await page.locator(".rule-tabs button").last().click();
   await page.locator(".rule-drills button").first().click();
   await wait("state && info?.data?.lesson===48 && !state.tactical");
   await page.evaluate("home()");
   await wait("!state");
   await page.evaluate("lessons(8)");
   assert.equal(await page.locator(".levels button").count(),33);
   await page.locator(".card .row button").first().click();
   await page.locator(".rule-tabs button").nth(2).click();
   await page.locator(".capture-guide .split button").first().click();
   await page.locator(".levels button").last().click();
   await wait("info?.data?.lesson===49");
   await page.evaluate("selectPiece(state.board[12])");
   await wait("info.sel && document.querySelector('.capture-summary')");
   assert((await page.locator(".capture-summary").innerText()).includes("b4"));
   assert((await page.locator(".capture-summary").innerText()).includes(mobile?"Advance or stay":"Tiến hoặc giữ ô"));
   await page.evaluate("target(34)");
   await page.screenshot({path:"QA/CaptureRules/sea-lane"+(mobile?"-touch":"")+".jpg",quality:92});
   await page.locator("#orders button").nth(1).click();
   await wait("!animating && info.frame===1");
   assert(await page.evaluate("state.board[12] && !state.board[34]"));
   await page.evaluate("selectPiece(state.board[22])");
   await wait("info.sel===state.board[22]");
   assert((await page.locator(".capture-summary").innerText()).includes("c5"));
   await page.evaluate("target(46)");
   await wait("state.result===1 && mem.done.includes(49)");
   assert(await page.evaluate("state.board[46] && !state.board[22]"));
   await page.evaluate("home()");
   await wait("!state");
   for(const [id,coord,vi,en] of [
     [4,"d7","Phải thế chỗ","Must advance"],
     [7,"e5","Chưa hạ","Survives"],
     [35,"g8","Phá đồn","Break HQ"],
     [40,"h8","Phải thế chỗ","Must advance"],
     [41,"b6","Phải thế chỗ","Must advance"],
     [42,"c4","Phải thế chỗ","Must advance"],
     [44,"b4","Bắn tại chỗ","Fire in place"],
     [46,"f7","Phải thế chỗ","Must advance"],
     [47,"e3","Bắn tại chỗ","Fire in place"],
     [48,"g10","Phá đồn","Break HQ"]
   ]){
     await page.evaluate(i=>study(i),id);
     await wait("info?.data.lesson==="+id+" && info.sourceId && !animating");
     await page.evaluate("selectPiece(info.sourceId,true)");
     await wait("info.sel && info.sel===info.sourceId");
     const lines=await page.locator(".capture-summary > div").allTextContents();
     assert(lines.some(line=>line.includes(coord)&&line.includes(mobile?en:vi)),id+" "+lines);
   }
   assert.deepEqual(faults,[]);
   console.log(mobile?"Mobile EN":"Desktop VI","15 chapters played, practice link and 33 puzzles verified");
   await page.close();
  }
 } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
