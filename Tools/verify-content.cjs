const {chromium}=require("playwright")
const fs=require("node:fs")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome",headless:true,args:["--enable-webgl","--disable-background-timer-throttling"]})
  const page=await browser.newPage({viewport:{width:1280,height:800}})
  const errors=[], report={lessons:0, puzzles:0, gallery:0, previews:0, errors}
  page.on("pageerror",e=>errors.push(e.message))
  page.on("console",m=>{if(m.type()==="error"||/Exception|Failed to load/i.test(m.text())) errors.push(m.text())})
  const save=()=>fs.writeFileSync("QA/interaction.json",JSON.stringify(report,null,2))
  const wait=expression=>page.waitForFunction(expression,null,{timeout:35000})
  try{
    await page.goto("http://127.0.0.1:8765/")
    await wait("ready && unity!=null")
    await page.evaluate(()=>{options.en=true;options.speed=4;options.cinema=false;apply();menu()})
    for(let i=0;i<20;i++){
      await page.evaluate(i=>study(i),i)
      await wait("state && !state.result && info.data.lesson==="+i)
      await page.evaluate(()=>{hint();cmd("select "+info.sourceId)})
      await wait("info.moves.length>0")
      await page.evaluate(()=>{
        target(info.goal)
        const buttons=[...document.querySelectorAll("#dialog button.primary,#dialog button.danger,#orders button.primary,#orders button.danger")]
        if(!buttons.length)return
        const stay=buttons.find(b=>b.textContent.includes("Stay"))
        ;(stay||buttons[0]).click()
      })
      await wait("state.result===1 && mem.done.includes("+i+")")
      if(i<8)report.lessons++
      else report.puzzles++
      save()
    }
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
    for(let n=0;n<11;n++){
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
  }catch(e){errors.push(e.message);await page.screenshot({path:"QA/tmp/interaction.png"})}
  finally{save();console.log(report);await browser.close();if(errors.length)process.exitCode=1}
})().catch(e=>{console.error(e);process.exit(1)})

