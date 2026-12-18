const {chromium}=require("playwright"),assert=require("node:assert/strict"),fs=require("fs");
const dir="QA/VN15-3";
fs.mkdirSync(dir,{recursive:true});
(async()=>{
 const browser=await chromium.launch({channel:process.env.EDGE?"msedge":"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
 const faults=[];
 try{
  for(const mobile of process.env.PHONE?[true]:process.env.PC?[false]:[false,true]){
   const page=await browser.newPage({hasTouch:mobile,isMobile:mobile,viewport:mobile?{width:844,height:390}:{width:1440,height:810}});
   const go=s=>page.evaluate(s),wait=s=>page.waitForFunction(s,null,{timeout:80000});
   const click=selector=>page.locator(selector).first()[mobile?"tap":"click"]({timeout:7000});
   const shot=async file=>{
     await page.waitForTimeout(660);
     await page.screenshot({path:dir+"/"+(mobile?"phone":"pc")+"-"+file+".jpg",quality:94});
   };
   page.on("pageerror",e=>{faults.push(e.message);console.log(e.stack?.slice(0,380))});
   page.on("console",m=>{if(/Exception|undefined symbol|INVALID_OPERATION|Failed to load|OUT_OF_MEMORY/i.test(m.text())){console.log(m.text().slice(0,140));faults.push(m.text())}});
   await page.goto("http://127.0.0.1:8765/");
   await wait("ready && unity");
   await go("options.speed=3; options.quality="+(mobile?0:2)+";apply();launch({...fresh(),advanced:true,tactics:true,version:7,seed:1})");
   await wait("state?.doctrine && points.length && !animating && !info.ai");
   await shot("field");
   assert.equal(await page.locator(".unit-dock,.panel.left").count(),0);
   const selectVN=async()=>{
     await go("selectPiece(state.units.find(u=>u.hp && !u.side && u.k===2 && u.pos%11>2 && !state.tiles[u.pos] && !state.surface[u.pos]).id,true)");
     await wait("info.sel");
     assert(await go("!!document.querySelector('.ability.national')"),await go("document.querySelector('main').innerText"));
   };
   await selectVN();
   await shot("unit");
   console.log(await go("[innerWidth,innerHeight,document.querySelector('main').innerText,window.lhFace?.rect,state.weather,state.forecast]"));
   if(process.env.FAST){await page.close();continue;}
   await click(".sky-pair");await page.locator(".sky-detail").waitFor();
   await shot("weather");
   await click("#dialog .split button");
   await click(".unit-info");await page.locator(".unit-sheet").waitFor();await click("#dialog .split button");
   const layout=async()=>{
     const problems=await go(`[...document.querySelectorAll('.command-bar button,.unit-dock button,.nav-lens button,.nav-game button,.initiative')].flatMap(b=>{
       const r=b.getBoundingClientRect();
       if(!r.width)return [];
       const mid=document.elementFromPoint(r.x+r.width/2,r.y+r.height/2);
       return r.x<0||r.right>innerWidth+.5||r.bottom>innerHeight+.5||!b.contains(mid)?[[b.className,b.innerText,mid?.className,r.x,r.y]]:[];
     })`);
     assert.deepEqual(problems,[]);
   };
   await layout();
   if(mobile){
     for(const [width,height] of [[640,320],[800,360],[915,412],[844,390]]){
       await page.setViewportSize({width,height});await page.waitForTimeout(180);
       await layout();
     }
     await go("options.quality=1;apply();hud()");
     await shot("medium");
     const box=await page.locator(".ability.national").first().boundingBox();
     const session=await page.context().newCDPSession(page);
     await session.send("Input.dispatchTouchEvent",{type:"touchStart",touchPoints:[{x:box.x+10,y:box.y+10}]});
     await page.waitForTimeout(570);
     await session.send("Input.dispatchTouchEvent",{type:"touchEnd",touchPoints:[]});
     assert(await go("!skillMode && !!document.querySelector('#toast').textContent"));
   }
   await click(".ability.national");await shot("skill");
   await click(".order-tip .primary");await wait("state.redWait===5 && !animating");
   assert.equal(await page.locator(".unit-dock").count(),0);
   console.log("VN skill, forecast, info and layout passed");
   await go("home()");await wait("!state");
   for (const i of [0,1,2]){
     await go("config=fresh();setRule("+i+");config.local=true;launch(config)");
     await wait("state && points.length && !animating");
     assert.equal(await page.locator(".sky-pair,.unit-dock").count(),0);
     await go("selectPiece(state.units.find(u=>u.hp && !u.side && u.k===2).id,true)");await wait("info.sel>0");
     assert.equal(await page.locator(".life").count(),i===1?1:0);
     await layout();
     if(!i)await shot("classic");
     await click(".nav-game button:first-child");await page.locator("#dialog .history").waitFor();await click("#dialog .split button");
     await go("home()");await wait("!state");
   }
   await go("study(49)");await wait("info.data.lesson===49 && !!state");
   await click(".task-title");assert.equal(await page.locator(".objective.folded").count(),1);
   await click(".task-title");await go("selectPiece(state.board[12])");
   await wait("info.sel && document.querySelector('.capture-summary')");
   await shot("lesson");
   await page.close();
  }
  assert.deepEqual(faults,[]);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
