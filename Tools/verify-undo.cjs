const {chromium}=require("playwright");
const assert=require("node:assert/strict");
const fs=require("node:fs");
const out="QA/Undo";
fs.mkdirSync(out,{recursive:true});
(async()=>{
  const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
  const errors=[];
  try{
    for(const mobile of [false,true]){
      const p=await browser.newPage({hasTouch:mobile,isMobile:mobile,viewport:mobile?{width:844,height:390}:{width:1366,height:768}});
      p.on("pageerror",e=>{errors.push(e.message);console.error(e)});
      p.on("console",m=>{if(/Exception|undefined symbol/.test(m.text()))errors.push(m.text().slice(0,200))});
      const run=code=>p.evaluate(code);
      const wait=async code=>{
        try{await p.waitForFunction(code,null,{timeout:60000})}
        catch(e){console.log("Waiting for",code,await run("document.body.innerText.slice(-500)"));throw e}
      };
      const hit=selector=>p.locator(selector).first()[mobile?"tap":"click"]({timeout:12000});
      const shot=name=>p.screenshot({path:out+"/"+name+".jpg",quality:92});
      const setup=async()=>{
        await wait("ready && unity");
        await run("options.speed=4;options.cinema=false;options.muted=true;apply()");
      };
      const start=async data=>{
        if(await run("!!state")){await run("home()");await wait("!state")}
        await run("launch({...fresh(),"+data+"})");
        await wait("state && info.frame===0 && !info.ai && points.length && !animating");
        await p.waitForTimeout(400);
      };
      const undo=async (frame,button=".undo-action")=>{
        await hit(button);
        await wait("info.undone && info.frame==="+frame+" && !animating && !info.sel");
      };
      await p.goto(process.argv[2] || "http://127.0.0.1:8765/");
      await setup();
      if(!mobile){
        await start("level:0");
        assert(await p.locator(".undo-action").isDisabled());
        const opening=await run("state");
        await hit("[data-p='50']");await wait("info.sel===state.board[50]");
        await hit("[data-p='61']");await wait("!info.ai && !animating && info.frame===2 && info.canUndo");
        await shot("ai-reply");
        await run("manualSave(1)");
        await p.keyboard.press("Control+z");
        await wait("info.undone && info.frame===0 && mem.auto.data.moves.length===0");
        assert.deepEqual(await run("state"),opening);
        assert.equal(await run("mem[1].data.moves.length"),2);
        await p.reload();await setup();await wait("mem.auto && mem[1]");
        await hit("nav button[onclick='launch(mem.auto.data)']");
        await wait("state && info.frame===0");
        assert.deepEqual(await run("state"),opening);
        await run("launch(mem[1].data,true)");
        await wait("screenName==='replay'");
        await run("cmd('seek 2')");
        await wait("info.frame===2");
        await run("cmd('undo')");
        assert.equal(await run("info.frame"),2);
        assert.equal(await p.locator(".undo-action").count(),0);
        console.log("AI response, Ctrl+Z, autosave, manual slot, replay passed");
        await start("local:true,minimal:true");
        await run("selectPiece(state.board[50])");await wait("info.sel && info.moves.length");
        await run("cmd('play '+info.moves.findIndex(m=>m.op===0))");
        await wait("!animating && info.frame===1");
        await hit(".nav-game button:last-child");
        await undo(0,"#dialog .undo-menu");
        assert(await run("state.side===0 && !dialog.firstChild"));
        console.log("Minimal, pause menu and local side restored");
      }
      await start("tactics:true,advanced:true,version:7,seed:1");
      const original=await run("state");
      const skill=async()=>{
        await run("selectPiece(state.units.find(u=>u.hp && !u.side && u.k===2 && u.pos%11>2 && !state.tiles[u.pos] && !state.surface[u.pos]).id,true)");
        await hit(".ability.national");await hit(".order-tip .primary");
        await wait("!animating && state.redWait===5 && info.frame===1");
      };
      await skill();
      await p.waitForTimeout(350);
      await shot(mobile?"touch":"desktop");
      if(mobile)for(const [width,height] of [[640,320],[800,360],[915,412],[844,390]]){
        await p.setViewportSize({width,height});
        await p.waitForTimeout(160);
        for(const en of [false,true]){
          await run("options.en="+en+";hud()");
          assert(await run(`[...document.querySelectorAll(".command-bar button,.command-bar .initiative")].every(b=>{
            const r=b.getBoundingClientRect();
            return r.width>0 && r.x>=0 && r.right<=innerWidth+1 && b.contains(document.elementFromPoint(r.x+r.width/2,r.y+r.height/2))
          })`),"header "+width+" en="+en);
        }
      }
      await run("options.en=false;hud()");
      await undo(0);
      assert.deepEqual(await run("state"),original);
      await skill();
      await hit(".command-bar .primary");
      await wait("!animating && !info.ai && state.turn===3 && info.canUndo");
      await undo(0);
      assert.deepEqual(await run("state"),original);
      console.log("Skill, end turn, AI turn, visibility and weather restored",mobile);
      if(mobile){
        await start("local:true,tactics:true,advanced:true,version:7,seed:1");
        await hit(".handover .primary");
        await skill();
        await hit(".command-bar .primary");
        await wait("!animating && state.side===1 && document.querySelector('.handover')");
        await undo(0,".handover .undo-menu");
        assert(await run("state.side===0 && !!document.querySelector('.handover')"));
        await hit(".handover .primary");
        console.log("Pass-and-play privacy restored");
      }
      await run("study(49)");
      await wait("state && info.data.lesson===49 && !animating");
      const guide=await run("[info.source,info.goal,info.goalOrder]");
      await run("selectPiece(state.board[12],true)");await wait("info.sel && info.moves.length");
      await run("target(34)");await hit("#orders button:nth-of-type(2)");
      await wait("!animating && info.frame===1");
      await run("selectPiece(state.board[22],true)");await wait("info.sel && info.moves.length");
      await run("target(46)");await wait("!animating && state.result===1 && mem.done.includes(49)");
      await undo(1,"#dialog .undo-menu");
      assert(await run("state.board[46] && state.board[22] && info.goal===46 && !state.result"));
      await undo(0);
      assert.deepEqual(await run("[info.source,info.goal,info.goalOrder]"),guide);
      assert(await run("mem.done.includes(49) && state.board[34] && !info.canUndo"));
      console.log("Puzzle takeback, hint and progress passed",mobile);
      await p.close();
    }
    assert.deepEqual(errors,[]);
  } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
