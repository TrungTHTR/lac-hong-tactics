// Validate the portable review page including actual video decode from disk.
const {chromium}=require("playwright")
const assert=require("node:assert/strict")
const {pathToFileURL}=require("node:url")
;(async()=>{
  const browser=await chromium.launch({channel:"chrome"})
  try{
    const p=await browser.newPage()
    const errors=[]
    p.on("pageerror",e=>errors.push(e.message))
    p.on("requestfailed",req=>{if(!req.url().endsWith(".webm"))errors.push(req.url())})
    await p.goto(pathToFileURL(process.argv[2]||"QA/Review.html").href)
    const tabs=await p.locator("#actors button").all()
    const views=await p.locator("#views button").all()
    const fleet=await p.locator("#vehicles button").all()
    assert.equal(views.length,4)
    assert.equal(fleet.length,6)
    const loaded=()=>p.waitForFunction(()=>document.images.length===21&&Array.from(document.images).every(i=>i.complete&&i.naturalWidth>0))
    let scenes=0
    for(const carrier of await p.locator("#carriers button").all()){
      await carrier.click()
      for(const key of await p.locator("#manifest option").evaluateAll(opts=>opts.map(o=>o.value))){
        await p.selectOption("#manifest",key)
        await loaded()
        assert((await p.locator("#live").getAttribute("href")).endsWith("scene="+key))
        scenes++
      }
    }
    assert.equal(scenes,9)
    for(const tab of fleet){
      await tab.click()
      await loaded()
    }
    assert.equal(tabs.length,4)
    for(const tab of tabs){
      await tab.click()
      for(const view of views){
        await view.click()
        await loaded()
      }
    }
    await p.selectOption("#speed",".5")
    assert.equal(await p.locator("#reel").evaluate(v=>v.playbackRate),.5)
    const audio=require("node:fs").readFileSync(new URL("actions.webm",p.url()))
    assert(audio.includes(Buffer.from("A_OPUS")))
    assert(require("node:fs").readFileSync(new URL("transport.webm",p.url())).includes(Buffer.from("A_OPUS")))
    const videos=[]
    for(const item of await p.locator("video").all()) videos.push(await item.evaluate(async el=>{
      el.muted=true
      await el.play()
      await new Promise(resolve=>el.requestVideoFrameCallback(resolve))
      el.pause()
      return [el.videoWidth,el.videoHeight]
    }))
    assert.deepEqual(videos,[[1440,900],[1440,900],[1440,900],[1440,900],[1280,720]])
    assert.deepEqual(errors,[])
    console.log("OK",tabs.length,videos)
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})