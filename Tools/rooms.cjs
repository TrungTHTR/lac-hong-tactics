const { chromium } = require("playwright");
const assert = require("node:assert/strict");
const url = process.argv[2] || "http://127.0.0.1:8766/";
const errors = [];
require("fs").mkdirSync("QA/tmp", {recursive:true});
async function launch(channel) {
  const browser = await chromium.launch({channel, args:["--enable-webgl","--enable-unsafe-swiftshader","--disable-background-timer-throttling"]});
  const page = await browser.newPage({viewport:{width:1440,height:900}});
  page.on("pageerror", e=>errors.push(e.message));
  page.on("console", m=>{ if (/Exception|undefined symbol/i.test(m.text())) errors.push(m.text()); });
  page.setDefaultTimeout(90000);
  return page;
}
const wait = (page, s)=>page.waitForFunction(s);
const click = (page, name)=>page.getByRole("button",{name,exact:true}).first().click();
const at = (p, n)=>p.locator('[data-p="'+n+'"]');
const board = (p,n)=> wait(p, "state && info.frame==="+n+" && !animating");
const open = async(p,link)=>{await p.goto(link); await wait(p,"ready && unity");};
(async()=>{
  const a = await launch("chrome"), b = await launch("msedge");
  const both = async n => {
    await Promise.all([board(a,n),board(b,n)]);
    const left=await a.evaluate(()=>state), right=await b.evaluate(()=>state);
    if(left.advanced) {
      assert.deepEqual(left.tiles,right.tiles);
      assert.equal(left.turn,right.turn);
      assert.equal(left.weather,right.weather);
      if(n===1) assert.equal(right.board[61],right.tiles[61]===6?0:17);
    } else assert.deepEqual(left,right);
  };
  try {
    await open(a,url);
    for (const mode of (process.env.LH_ADVANCED?[3]:process.env.LH_ONLY_MINIMAL?[2]:[0,1,2,3])) {
      const tactical=mode===1||mode===3;
      await click(a,"Chơi qua IP");
      await a.locator("select").first().selectOption(String(mode));
      await click(a,"Tạo phòng");
      const code = await a.locator(".room-number").innerText();
      console.log("Room created",mode);
      const link = (await a.locator(".invite").evaluateAll(items => items.map(i=>i.value)))
          .find(link=>link.startsWith(process.argv[3] || "http://"));
      if (process.argv[3]) assert.equal(link,process.argv[3]+"?room="+code);
      if (!tactical || mode===3) await open(b,link || url+"?room="+code);
      else {
        await click(b,"Chơi qua IP");
        await b.locator("#room-code").fill(code.toLowerCase());
      }
      await click(b,"Vào phòng");
      await both(0);
      assert.equal(await a.evaluate(()=>info.data.captureRevision),2);
      await click(a,"Menu");
      await click(a,"Luật thế chỗ");
      await a.locator(".rule-tabs button").last().click();
      assert.equal(await a.locator(".rule-drills").count(),0);
      await click(a,"Tiếp tục");
      await both(0);
      const request = async(p,fields)=>p.evaluate(async fields=>{
        try {await api({code:room.code,key:room.key,frame:0,action:"order",...fields}); return 200;}
        catch(e){return e;}
      },fields);
      assert.equal(await request(a,{action:"join"}),409);
      assert.equal(await request(a,{key:"wrong"}),401);
      assert.equal(await request(b,{resign:true}),409);
      assert.equal(await request(a,{move:{id:1,to:131,op:0}}),400);
      if(mode===3) {
        assert(await a.evaluate(()=>state.frontier && state.perspective===1 && state.board[127]===0));
        assert(await b.evaluate(()=>state.frontier && state.perspective===2 && state.board[6]===0));
      } else assert.equal(await a.locator("#labels .piece").count(),mode===2?26:38);
      assert.equal(await a.locator("#labels .unit-name").count(),0);
      assert.equal(await a.locator("#labels .piece").evaluateAll(nodes =>
        nodes.every(node=>!/[A-Za-z]/.test(node.textContent))),true);
      if(mode!==3) await at(b,50).click();
      assert.equal(await b.evaluate(()=>info.sel),0);
      await at(a,50).click();
      await wait(a,"info.sel>0");
      assert.equal(await a.locator(".unit-name").innerText(),"Dân quân");
      await a.screenshot({path:"QA/tmp/room-"+(tactical?"tactical":"classic")+".png"});
      await at(a,61).click();
      assert.equal(await a.locator("#dialog .card").count(),0);
      await both(1);
      assert.equal(await a.locator(".undo-action,.undo-menu").count(),0);
      assert.equal(await b.locator(".undo-action,.undo-menu").count(),0);
      await a.evaluate("sendUnity('undo')");
      await both(1);
      assert.equal(await request(a,{resign:true}),409);
      if (tactical) {
        await click(a,"Kết thúc lượt");
        await both(2);
      }
      console.log("Order synchronized");
      if (!tactical || mode===3) {
        await b.reload();
        await wait(b,"ready && unity");
        if (!await b.locator("#room-code").count()) await click(b,"Chơi qua IP");
        await click(b,"Trở lại phòng "+code);
        await both(tactical?2:1);
        console.log("Seat restored");
      }
      await at(b,mode===2?83:mode===3?83:79).click();
      await wait(b,"info.sel>0");
      await b.evaluate(()=>cmd("play 0"));
      await both(tactical ? 3 : 2);
      const active = tactical ? b : a;
      await click(active,"Menu");
      await click(active,"Đầu hàng");
      await click(active,"Xác nhận");
      for (const p of [a,b]) {
        await wait(p,"state?.result && !room");
        assert.equal(await p.evaluate(()=>state.result),tactical?1:2);
        await click(p,"Về menu");
        await wait(p,"!state && screenName==='menu'");
      }
      console.log("Result synchronized");
    }
    assert.deepEqual(errors,[]);
    console.log("Rooms OK");
  } catch(e) {
    console.error(errors,e);
    for(const p of [a,b]) {
      console.log(await p.evaluate(()=>[screenName,state?.side,info?.sel,info?.frame,animating,document.querySelector("aside").innerText]));
      await p.screenshot({path:"QA/tmp/room-failure-"+(p===a?"a":"b")+".png"});
    }
    process.exitCode=1;
  } finally {
    for(const p of [a,b]) await p.context().browser().close();
  }
})().catch(e=>{console.error(e); process.exit(1);});
