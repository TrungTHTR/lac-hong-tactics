// Record the WebGL canvas, excluding HTML overlays and browser UI.
const {chromium} = require("playwright")
const fs = require("node:fs")
const assert = require("node:assert/strict")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--autoplay-policy=no-user-gesture-required"]})
  try{
    const page=await browser.newPage({viewport:{width:1440,height:900}})
    const errors=[]
    const out="QA/world/"
    const film=process.argv.includes("--film")
    const test=process.argv.includes("--test")
    const wait=ms=>page.waitForTimeout(ms)
    const frames=[],stills=[]
    const ready=()=>page.waitForFunction("screenName==='gallery' && !animating && !dialog.innerHTML",null,{timeout:95000})
    const shot=async key=>{
      await wait(290)
      await page.screenshot({path:out+key+".jpg",type:"jpeg",quality:94,clip:{x:390,y:0,width:1050,height:900}})
      stills.push(key)
    }
    page.on("pageerror",e=>errors.push(e.message))
    page.on("console",e=>{if(e.type()==="error" || /exception|missingreference|shader.*Brocade/i.test(e.text()))errors.push(e.text())})
    page.on("response",r=>{if(r.status()>=400)errors.push(r.url())})
    await page.goto("http://127.0.0.1:8765/?review=world&nation=1&kind=2&scene=vehicle")
    await ready()
    assert.deepEqual(await page.evaluate(()=>[gallery.nation,gallery.kind,gallery.preview]),[1,2,1])
    const show=async(n,k)=>{
      await page.evaluate(([nation,kind])=>{gallery={nation,kind};showGallery()},[n,k])
      await ready()
      const fields=page.locator(".studio select")
      assert.equal(await fields.nth(0).inputValue(),String(n))
      assert.equal(await fields.nth(1).inputValue(),String(k))
    }
    if(film)await page.evaluate(async withAudio=>{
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
    },true)

    if(film){
      const start=Date.now()
      const scenes=[[2,"person"],[5,"troop"],[7,"air"],[9,"fly"],[0,"signal"],[10,"wingtank"],[4,"vehicle"],[9,"lift"],[8,"vehicle"],[10,"wingtroop"],[2,"signal"]]
      for(const [i,[k,key]] of scenes.entries()){
        await show((i+1)%11,k)
        if([0,2,4].includes(k))await page.evaluate(()=>inspectModel())
        await wait(540)
        frames.push({nation:(i+1)%11,kind:k,key,ms:Date.now()-start})
        await page.evaluate(key=>cmd(["signal","fly"].includes(key)?key:"demo "+key),key)
        if(key==="signal"||key==="fly")await wait(key==="fly"?6660:3810)
        else {
          await page.waitForFunction("animating")
          await ready()
        }
        await wait(k===9 && key==="lift"?2770:810)
        console.log(i,key,errors)
        assert.equal(await page.evaluate(()=>!!mem.auto),false)
      }
      const filmData=Buffer.from(await page.evaluate(()=>finishFilm()),"base64")
      assert(filmData.length>500000)
      fs.writeFileSync(out+"film.webm",filmData)
      fs.writeFileSync(out+"film.json",JSON.stringify({frames,errors},null,2))
      fs.writeFileSync(out+"chapters.js","window.chapters="+JSON.stringify(frames.map(f=>f.ms/1000))+";\n")
    } else {
      for(let n=0;n<=(test?1:10);n++){
        for(const k of (test?[2,5,9,10]:[0,2,3,4,5,6,7,8,9,10,1])){
          await show(n,k)
          const human=[0,2,3,4].includes(k)
          await page.evaluate(view=>cmd("inspect "+view),human?"151,9,4.05":k===1?"146,24,4.12":k===9?"139,32,4.6":"137,26,3.99")
          await shot(n+"-"+k)
          if(human){
            await page.evaluate(()=>cmd("inspect 168,4,.83"))
            await shot(n+"-"+k+"-face")
          }
        }
        console.log(n,stills.length,errors)
        if(!test)fs.writeFileSync(out+"stills.json",JSON.stringify({stills,errors},null,2))
      }
    }
    assert.deepEqual(errors,[])
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})
