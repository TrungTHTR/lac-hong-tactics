const {chromium}=require("playwright")
const fs=require("node:fs")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome",headless:true,args:["--enable-webgl","--disable-background-timer-throttling"]})
  const page=await browser.newPage({viewport:{width:1280,height:800}})
  fs.mkdirSync("QA/CaptureRules",{recursive:true})
  const errors=[], report={lessons:0, puzzles:0, gallery:0, previews:0, sequences:[], errors}
  page.on("pageerror",e=>errors.push(e.message))
  page.on("console",m=>{if(m.type()==="error"||/Exception|Failed to load/i.test(m.text())) errors.push([m.text(), m.location().url].filter(Boolean).join(" "))})
  const save=()=>fs.writeFileSync("QA/CaptureRules/interaction.json",JSON.stringify(report,null,2))
  const wait=expression=>page.waitForFunction(expression,null,{timeout:35000})
  try{
    await page.goto("http://127.0.0.1:8765/")
    await wait("ready && unity!=null")
    await page.evaluate(()=>{options.en=true;options.speed=4;options.cinema=false;apply();menu()})
    const list=await page.evaluate(()=>[...trainingIds,...puzzleIds])
    if(list.length!==50 || new Set(list).size!==50)throw Error("Lesson list")
    for(const i of list){
      await page.evaluate(i=>study(i),i)
      await wait("state && !state.result && info.data.lesson==="+i)
      const sequence=[]
      for(let j=0;j<3;j++){
        await page.evaluate(()=>{hint();selectPiece(info.sourceId,true)})
        await wait("info.sel===info.sourceId && info.moves.length>0")
        const move=await page.evaluate(()=>{
          const move=info.moves.findIndex(m=>m.to===info.goal && m.op===info.goalOrder)
          if(move<0)throw Error("Missing legal hint for "+info.data.lesson)
          const order=[coordinate(info.source),coordinate(info.goal),info.goalOrder]
          if(info.goalOrder===11)orderMode("watch")
          else {
            if(info.goalOrder>=6)orderMode("work")
            target(info.goal)
          }
          const choices=[...document.querySelectorAll("#dialog button,#orders button,.unit-dock button,.order-tip button")]
          const pick=choices.find(b=>b.getAttribute("onclick")?.includes("cmd('play "+move+"')"))
          if(pick)pick.click()
          else if(info.goalOrder>=6)throw Error("Work or watch action not found")
          return order
        })
        sequence.push(move)
        await wait("!animating && info.frame==="+(j+1))
        if(await page.evaluate(()=>!!state.result))break
      }
      await wait("state.result===1 && mem.done.includes("+i+")")
      if(i===48 && !await page.evaluate(()=>state.check && state.units[state.board[105]].k===0))throw Error("HQ check");
      if(i===49 && JSON.stringify(sequence)!==JSON.stringify([["b2","b4",2],["a3","c5",1]]))throw Error("Sea lane solution")
      if(i===4 && sequence[0][2]!==1)throw Error("River shot");
      if(i>=28 && i!==48 && sequence.length<2)throw Error("Trivial puzzle "+i)
      if(i===48 || i<8 || (i>=20&&i<28))report.lessons++
      else report.puzzles++
      report.sequences.push({i,sequence})
      save()
    }
    await page.reload()
    await wait("ready && mem.done?.length===50")
    await page.evaluate(()=>home())
    await wait("!state")
    report.replays = {}
    for(const name of ["classic","tactical"]){
      const file = "QA/samples/"+name+".json"
      if(!fs.existsSync(file)) continue
      await page.evaluate(()=>historyPage())
      await page.locator("input[type=file]").setInputFiles(file)
      await wait("state && state.result && screenName==='board'")
      report.replays[name] = await page.evaluate(()=>({winner:state.result,turn:state.turn,moves:info.frame}))
      await page.evaluate(()=>launch(info.data,true))
      await wait("screenName==='replay' && info.frame===0")
      await page.evaluate(()=>cmd("seek "+info.data.moves.length))
      await wait("state.result>0 && info.frame===info.data.moves.length")
      await page.evaluate(()=>home())
      await wait("!state")
      save()
    }
    if(!process.argv.includes('--courses-only'))for(let n=0;n<11;n++){
      for(let k=0;k<11;k++){
        await page.evaluate(([nation,kind])=>{gallery={nation,kind};showGallery()},[n,k])
        await wait('screenName==="gallery" && !dialog.innerHTML')
        await page.evaluate(()=>new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(()=>r(true)))))
        const flights=await page.getByRole("button",{name:"Fly a circuit",exact:true}).count()
        if(flights!==(k===9 ? 1 : 0)) throw Error("Unexpected flight control for "+n+"/"+k)
        if(await page.locator(".studio select").count()!==(k!==1?3:2))
          throw Error("Wrong preview options for "+n+"/"+k)
        await page.getByRole("button",{name:"★ Hero",exact:true}).click()
        await page.evaluate(()=>new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(()=>r(true)))))
        if(await page.locator(".studio button.on").count()===0)throw Error("Missing hero toggle")
        report.gallery++
        await page.getByRole("button",{name:"Preview action"}).click()
        await wait("animating")
        await page.keyboard.press("Space")
        await wait('!animating && screenName==="gallery"')
        report.previews++
      }
      save()
    }
  }catch(e){console.error(await page.evaluate(()=>[typeof info==="undefined" ? null : info?.data?.lesson,typeof info==="undefined" ? null : info?.frame,document.body.innerText.slice(-320)]));errors.push(e.message);await page.screenshot({path:"QA/tmp/interaction.png"})}
  finally{save();console.log(report);await browser.close();if(errors.length)process.exitCode=1}
})().catch(e=>{console.error(e);process.exit(1)})

