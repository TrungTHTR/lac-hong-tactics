// Use actual legal moves in local WebGL matches. No edits to the board state.
const {chromium}=require("playwright")
const fs=require("node:fs")
const assert=require("node:assert/strict")
;(async()=>{
 const b=await chromium.launch({channel:"chrome"})
 const errors=[],runs=[]
 const world=process.argv.includes("--world"),vn13=process.argv.includes("--vn13")
 const dir=world?"QA/world/":vn13?"QA/tmp/vn13/":"QA/vn/"
 fs.mkdirSync(dir,{recursive:true})
 const p=await b.newPage({viewport:{width:1440,height:900}})
 const wait=expr=>p.waitForFunction(expr,null,{timeout:40000})
 const cell=s=>s.charCodeAt(0)-97+11*(Number(s.slice(1))-1)
 p.on("pageerror",e=>errors.push(e.message))
 p.on("console",m=>{if(m.type()==="error" || /exception|missingreference/i.test(m.text()))errors.push(m.text())})
 const check=async(count)=>{
   const list=await p.evaluate(()=>state.units.filter(u=>u.carrier && u.hp>0).map(u=>[u.id,u.carrier,u.pos,state.units[u.carrier].pos]))
   assert.equal(list.length,count)
   for(const a of list)assert.equal(a[2],a[3])
   return list
 }
 const shot=async key=>{
   await p.waitForTimeout(280)
   await p.screenshot({path:dir+"board-"+key+".jpg",type:"jpeg",quality:94})
 }
 async function match(key,moves,n){
   const pair=world?{red:runs.length%5*2+1,blue:runs.length%5*2+2}:{red:0,blue:0}
   await p.evaluate(pair=>{options.speed=3;apply();launch({...fresh(),local:true,...pair})},pair)
   await wait("info && info.frame===0 && state && !animating && !dialog.innerHTML")
   assert.deepEqual(await p.evaluate(()=>({red:info.data.red,blue:info.data.blue})),pair)
   let i=0
   for(const [a,z,op,sub] of moves){
     const id=await p.evaluate(([a,sub])=>sub?state.units.find(u=>u.pos===a && u.carrier).id:state.board[a],[cell(a),sub])
     assert(id,a)
     await p.evaluate(x=>cmd("select "+x),id)
     await wait("info.sel==="+id)
     const moves=await p.evaluate(()=>info.moves)
     const index=moves.findIndex(m=>m.to===cell(z)&&m.op===op)
     assert(index>=0,JSON.stringify({a,z,op,id,moves}))
     await p.evaluate(j=>cmd("play "+j),index)
     await wait("!animating && info.frame==="+(++i))
     if(key==="tank" && i===1) await shot("joined")
   }
   const passengers=await check(n)
   assert.equal(await p.locator("#labels .riders").count(),new Set(passengers.map(p=>p[1])).size)
   await shot(key)
   if(key==="air" || key==="airwing" || key==="tank" || key==="deck"){
     const [x,z]=key==="air"?[0,-3.5]:key==="tank"?[0,-1.5]:[-3,-2.5]
     await p.evaluate(([x,z])=>{cmd("zoom -15");cmd("pan "+x+","+z);cmd("drag -28,-24")},[x,z])
     await shot(key+"-near")
   }
   const record=await p.evaluate(()=>mem.auto.data)
   await p.waitForFunction(()=>mem.auto)
   await p.reload()
   await wait("ready && unity && mem.auto")
   await p.evaluate(()=>launch(mem.auto.data))
   await wait("state && info.frame==="+i)
   assert.deepEqual(await check(n),passengers)
   await p.evaluate(r=>launch(r,true),record)
   await wait("screenName==='replay' && info.frame===0")
   await check(0)
   for(const frame of [i,0,i]){
     await p.evaluate(f=>cmd("seek "+f),frame)
     await wait("info.frame==="+frame)
     await check(frame?n:0)
   }
   runs.push({key,moves,passengers,pair})
   console.log(key,passengers)
   await p.evaluate(()=>home())
   await wait("!state")
 }
 try{
   await p.goto("http://127.0.0.1:8765/")
   await wait("ready && unity")
   const first=[["g5","f4",3],["g8","f9",3],["f4","f5",0]]
   await match("tank",first,2)
   await match("exit",[...first,["f9","f8",0],["f5","e5",0,true]],1)
   await match("air",[["e2","f3",0],["e11","f10",0],["f4","f3",3],["f9","f10",3],
     ["g5","g4",0],["g8","g9",0],["g4","f3",3]],3)
   await match("sea",[["e2","b2",3],["e11","b11",3],["b2","a2",0]],2)
   const mirror=path=>path.flatMap(([a,b,op])=>{
     const reflect=s=>s[0]+(13-Number(s.slice(1)))
     return [[a,b,op],[reflect(a),reflect(b),op]]
   })
   await match("deck",mirror([["e4","e5",0],["f4","d4",0],["d4","c4",3],["e2","c4",3]]),4)
   await match("airwing",mirror([["c5","c4",3],["e2","c4",3]]),4)
   assert.deepEqual(errors,[])
 }catch(e){
    console.error(await p.evaluate(()=>[screenName,ready,!!unity,!!mem.auto,document.body.innerText.slice(0,200)]))
    console.error(errors.slice(0,3))
    errors.push(e.message)
    throw e
 }
 finally{
   fs.writeFileSync((world||vn13?dir:"QA/")+"transport-board.json",JSON.stringify({runs,errors},null,2))
   await b.close()
 }
})().catch(e=>{console.error(e);process.exit(1)})
