// Record the WebGL canvas, excluding HTML overlays and browser UI.
const {chromium} = require("playwright")
const fs = require("node:fs")
const assert = require("node:assert/strict")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--autoplay-policy=no-user-gesture-required"]})
  try{
    const page=await browser.newPage({viewport:{width:1440,height:900}})
    const errors=[]
    const cargo=process.argv.includes("--cargo")
    const action=process.argv.includes("--action")
    const fleet=process.argv.includes("--fleet")
    const stills=process.argv.includes("--stills-only")
    const frames=[]
    page.on("pageerror",e=>errors.push(e.message))
    page.on("console",e=>{if(e.type()==="error"||/exception|missingreference|shader.*Brocade/i.test(e.text()))errors.push(e.text())})
    const click=name=>page.getByRole("button",{name,exact:true}).click()
    const wait=ms=>page.waitForTimeout(ms)
    const ready=()=>page.waitForFunction("screenName==='gallery' && !animating && !dialog.innerHTML",null,{timeout:65000})
    // Avoid screenshot readback stalls when recording the final review on WebGL.
    const shot=name=>process.argv.includes("--film-only") ? Promise.resolve() : page.screenshot({path:"QA/vn/"+name+".jpg",type:"jpeg",quality:95})
    await page.goto("http://127.0.0.1:8765/?review=vn&kind="+(cargo?"5&scene=troop":fleet?7:2))
    await ready()
    if(fleet)await page.evaluate(()=>cmd("inspect 140,23,3.87"))
    else if(!action && !cargo) await click("Chân dung")
    await wait(450)
    if(!stills)await page.evaluate(async withAudio=>{
      // Prime canvas readback and the VP8 encoder before the first portrait.
      const stream=canvas.captureStream(30)
      if(withAudio){
        const ctx=new AudioContext()
        await ctx.resume()
        const bus=ctx.createMediaStreamDestination()
        const Native=window.Audio
        window.Audio=function(url){
          const audio=new Native(url)
          ctx.createMediaElementSource(audio).connect(bus)
          return audio
        }
        stream.addTrack(bus.stream.getAudioTracks()[0])
      }
      const options={mimeType:withAudio?"video/webm;codecs=vp8,opus":"video/webm;codecs=vp8",videoBitsPerSecond:7200000}
      const warmup=new MediaRecorder(stream,options)
      warmup.start()
      await new Promise(resolve=>setTimeout(resolve,3000))
      await new Promise(resolve=>{warmup.onstop=resolve;warmup.stop()})
      const recorder=new MediaRecorder(stream,options)
      const chunks=[]
      recorder.ondataavailable=e=>chunks.push(e.data)
      window.finishFilm=()=>new Promise(resolve=>{
        recorder.onstop=()=>{
          const reader=new FileReader()
          reader.onload=()=>resolve(reader.result.split(",")[1])
          reader.readAsDataURL(new Blob(chunks))
        }
        recorder.stop()
      })
      recorder.start()
    },action||cargo)
    const start=Date.now()
    if(cargo){
      const scenes=[[5,"troop"],[9,"lift"],[10,"wingtank"],[10,"wingtroop"]]
      if(process.argv.includes("--all")) scenes.push([9,"troop"],[9,"armor"],[10,"troop"],[10,"armor"],[10,"wing"])
      for(const [kind,key] of scenes){
        if(process.argv.includes("--plane-only") && kind!==9) continue
        if(await page.evaluate(()=>gallery.kind)!==kind){
          await page.locator(".studio select").nth(1).selectOption(String(kind))
          await ready()
        }
        const name="cargo-"+kind+"-"+key
        const index=await page.evaluate(k=>galleryScenes().indexOf(k),key)
        assert(index>=4)
        if(kind===5) assert.equal(await page.locator(".studio select").nth(2).inputValue(),String(index))
        await page.locator(".studio select").nth(2).selectOption(String(index))
        await click("Xem hoạt cảnh")
        await page.waitForFunction("animating")
        frames.push([name,Date.now()-start])
        const pair=["lift","wingtank","wingtroop"].includes(key)
        await wait(pair ? 4890 : 1840)
        await shot(name+"-board")
        await ready()
        // Let the open side rotate into view beyond the near corner post.
        await wait(kind===9 ? 2970 : 460)
        await shot(name)
        await wait(1020)
        console.log(name,errors)
        assert.equal(await page.evaluate(()=>!!mem.auto),false)
      }
      if(!stills)fs.writeFileSync("QA/transport.json",JSON.stringify({frames,errors},null,2))
    }else if(action){
      const results=[]
      await page.evaluate(()=>{
        const dispatch=window.delta
        window.cues=[]
        window.delta=msg=>{
          if(msg.type==="sound" && msg.k!==11)cues.push([msg.k,msg.eventId])
          if(msg.type==="animate"){ window.actionAt=performance.now(); cues.length=0 }
          dispatch(msg)
        }
      })
      for(const [k,name,target,shotAt] of [
        [2,"Infantry-burst",0,947],[2,"Infantry-lob",1,1190],
        [0,"Commander-burst",0,1140],[0,"Commander-lob",1,1190],
        [3,"Militia-burst",0,965],[3,"Militia-lob",1,1170],
        [4,"Engineer-burst",0,1345],[4,"Engineer-lob",1,1160],
        [5,"Tank-strike",1,950],[6,"Artillery-strike",1,1130],[7,"Guard-strike",2,1190],
        [8,"Missile-strike",1,1060],[9,"Plane-strike",1,1030],[10,"Navy-strike",1,1130]
      ]){
        if(await page.evaluate(()=>gallery.kind)!==k){
          await page.locator(".studio select").nth(1).selectOption(String(k))
          await ready()
        }
        await page.locator(".studio select").nth(2).selectOption(String(target))
        await wait(280)
        await click("Xem hoạt cảnh")
        await page.waitForFunction("animating")
        frames.push([name,Date.now()-start])
        await page.waitForFunction(ms=>performance.now()-actionAt>=ms,shotAt)
        await shot(name)
        await ready()
        const cues=await page.evaluate(()=>window.cues)
        const expected=target===0?(k===2?3:2):target===2?9:k===5?6:5
        assert.deepEqual(cues,[[k,2],[expected,4]])
        results.push({name,actor:k,target:expected,cues})
      }
      assert.equal(await page.evaluate(()=>!!mem.auto),false)
      console.log(frames)
      if(!stills) fs.writeFileSync("QA/actions.json",JSON.stringify({frames,results,errors},null,2))
    }else if(fleet){
      for(const [k,name,angle] of [[7,"Guard","140,23,3.87"],[8,"Missile","112,14,4.1"],
        [5,"Tank","42,22,3.85"],[6,"Artillery","35,20,3.84"],[10,"Navy","58,18,3.95"],[9,"Plane","41,18,4.15"]]){
        if(k!==7){
          await page.locator(".studio select").nth(1).selectOption(String(k))
          await ready()
          await page.evaluate(a=>cmd("inspect "+a),angle)
        }
        frames.push([name,Date.now()-start])
        const flight=page.getByRole("button",{name:"Bay một vòng",exact:true})
        assert.equal(await flight.count(),k===9?1:0)
        await wait(450)
        await shot(name+"-idle")
        await wait(k===8?2410:1180)
        await shot(name+"-active")
        if(k===9){
          await flight.click()
          await wait(1870)
          await shot("Plane-circuit")
          await wait(4940)
        }else await wait(k===7?4500:k===8?3230:k===10?3290:820)
      }
      console.log("Fleet timeline",frames)
    }else for(const [k,name] of [[2,"Infantry"],[0,"Commander"],[3,"Militia"],[4,"Engineer"]]){
      if(k!==2){
        await page.locator(".studio select").nth(1).selectOption(String(k))
        await ready()
        await click("Chân dung")
      }
      await wait(300)
      await shot(name+"-portrait")
      await wait(1390)
      await shot(name+"-look")
      await wait(720)
      await click("Biểu cảm")
      await wait(1360)
      await shot(name+"-expression")
      await wait(1220)
      await click("Bàn tay")
      await wait(800)
      await shot(name+"-hand")
      await wait(810)
      await click("Nhận lệnh")
      await wait(1590)
      await shot(name+"-signal")
      await wait(2050)
      await click("Đi bộ")
      await page.evaluate(()=>cmd("drag 48,0"))
      await wait(340)
      await shot(name+"-walk")
      await wait(1450)
      await click("Đứng nghỉ")
      await wait(480)
    }
    if(!stills){
      const data=Buffer.from(await page.evaluate(()=>finishFilm()),"base64")
      assert(data.length>200000)
      fs.writeFileSync(cargo?"QA/transport.webm":action?"QA/actions.webm":fleet?"QA/fleet.webm":"QA/motion.webm",data)
      console.log(data.length,errors)
    }
    await page.locator(".studio select").nth(1).selectOption('5')
    await ready()
    for(const button of ['Đi bộ','Bàn tay','Nhận lệnh','Biểu cảm'])
      assert.equal(await page.getByRole("button",{name:button,exact:true}).count(),0)
    console.log("Errors",errors)
    assert.deepEqual(errors,[])
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})