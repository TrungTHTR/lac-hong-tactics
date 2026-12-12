// Record the WebGL canvas, excluding HTML overlays and browser UI.
const {chromium} = require("playwright")
const fs = require("node:fs")
const assert = require("node:assert/strict")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome",args:["--enable-webgl","--autoplay-policy=no-user-gesture-required"]})
  try{
    const page=await browser.newPage({viewport:{width:1440,height:900}})
    const errors=[]
    page.on("pageerror",e=>errors.push(e.message))
    page.on("console",e=>{if(e.type()==="error"||/exception|missingreference|shader.*Brocade/i.test(e.text()))errors.push(e.text())})
    const click=name=>page.getByRole("button",{name,exact:true}).click()
    const wait=ms=>page.waitForTimeout(ms)
    const ready=()=>page.waitForFunction("screenName==='gallery' && !animating && !dialog.innerHTML",null,{timeout:65000})
    const shot=name=>page.screenshot({path:"QA/vn/"+name+".jpg",type:"jpeg",quality:95})
    await page.goto("http://127.0.0.1:8765/?review=vn&kind=2")
    await ready()
    await click("Chân dung")
    await wait(450)
    await page.evaluate(()=>{
      const recorder=new MediaRecorder(canvas.captureStream(30),{mimeType:"video/webm;codecs=vp8",videoBitsPerSecond:7200000})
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
    })
    for(const [k,name] of [[2,"Infantry"],[0,"Commander"],[3,"Militia"],[4,"Engineer"],[5,"Tank"],[9,"Plane"],[10,"Navy"]]){
      if(k!==2){
        await page.locator(".studio select").nth(1).selectOption(String(k))
        await ready()
        await click(k<5?"Chân dung":"Cận cảnh")
      }
      await wait(610)
      if(k<5){
        await shot(name+"-portrait")
        await wait(k===2?3200:1300)
        await click("Đi bộ")
        await page.evaluate(()=>cmd("drag 48,0"))
        await wait(340)
        await shot(name+"-walk")
        await wait(k===2?2400:1050)
        await click("Đứng nghỉ")
        await wait(480)
      }else{
        assert.equal(await page.getByRole("button",{name:"Đi bộ"}).count(),0)
        await page.evaluate(()=>cmd("spin"))
        await wait(2450)
      }
    }
    const data=Buffer.from(await page.evaluate(()=>finishFilm()),"base64")
    assert(data.length>200000)
    fs.writeFileSync("QA/motion.webm",data)
    console.log(data.length,errors)
    assert.deepEqual(errors,[])
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})