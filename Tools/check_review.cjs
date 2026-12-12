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
    const tabs=await p.getByRole("button").all()
    assert.equal(tabs.length,4)
    for(const tab of tabs){
      await tab.click()
      await p.waitForFunction(()=>document.images.length===19&&Array.from(document.images).every(i=>i.complete&&i.naturalWidth>0))
    }
    const videos=await p.locator("video").evaluateAll(async elements=>Promise.all(elements.map(async el=>{
      el.muted=true
      await el.play()
      await new Promise(resolve=>el.requestVideoFrameCallback(resolve))
      el.pause()
      return [el.videoWidth,el.videoHeight]
    })))
    assert.deepEqual(videos,[[1440,900],[1440,900],[1280,720]])
    assert.deepEqual(errors,[])
    console.log("OK",tabs.length,videos)
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})