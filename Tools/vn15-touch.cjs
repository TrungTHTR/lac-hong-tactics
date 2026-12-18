const {chromium}=require('playwright'),assert=require('node:assert/strict');
(async()=>{
const b=await chromium.launch({channel:'chrome',args:['--enable-webgl','--enable-unsafe-swiftshader']});
try{
const p=await b.newPage({hasTouch:true,isMobile:true,viewport:{width:844,height:390}});
p.on("pageerror",e=>console.log(e.message));
await p.goto("http://127.0.0.1:8765/");
await p.waitForFunction("ready&&unity",null,{timeout:60000});
await p.evaluate('setRule(3);togglePilot()');
const shot=name=>p.screenshot({path:"QA/VN15-1/"+name+".jpg",quality:91});
await shot("touch-setup");
await p.locator('.match-options select').nth(2).selectOption("1");
await p.locator('.match-options select').nth(3).selectOption("3");
await p.getByRole('button',{name:"Bắt đầu trận"}).tap();
await p.waitForFunction("state?.doctrine&&points.length");
console.log(await p.evaluate("[state.redNation,state.blueNation]"));
await p.evaluate("selectPiece(state.units.find(u=>u.side===0&&u.k===2).id)");
await p.getByRole('button',{name:/Tiền sát/}).tap();await shot("touch-board");
await p.getByRole('button',{name:/Kích hoạt/}).tap();
await p.waitForFunction("state.redWait===5 && !animating");
await p.getByRole("button",{name:"Kết thúc lượt"}).tap();
await p.waitForFunction("!info.ai && state.turn===3 && !animating",null,{timeout:60000});
assert(await p.evaluate("state.redWait===4 && mem.auto.data.version===6"));
await p.reload();
await p.waitForFunction("ready&&mem.auto&&unity",null,{timeout:60000});
await p.getByRole("button",{name:"Tiếp tục"}).tap();
await p.waitForFunction("state?.redWait===4 && state.turn===3");
console.log("Touch, US backup, AI turn, autosave and reload passed");
}finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
