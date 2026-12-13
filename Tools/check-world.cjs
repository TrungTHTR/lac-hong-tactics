const {chromium}=require("playwright")
const {pathToFileURL}=require("node:url")
const assert=require("node:assert/strict")
;(async()=>{
 const b=await chromium.launch({channel:"chrome"})
 try{
  const p=await b.newPage({viewport:{width:1400,height:950}})
  const errors=[]
  p.on("pageerror",e=>errors.push(e.message))
  p.on("response",r=>{if(r.status()>=400)errors.push(r.url())})
  await p.goto(pathToFileURL(process.argv[2]||"QA/World.html").href)
  const report=await p.evaluate(async()=>{
    const images=new Set()
    const check=async selector=>{
      for(const image of document.querySelectorAll(selector)){
        await image.decode()
        if(image.naturalWidth<900)throw Error(image.src)
        images.add(image.src)
      }
    }
    document.querySelectorAll("details").forEach(d=>d.open=true)
    for(const el of document.images)el.loading="eager"
    await check("#boards img")
    for(const country of document.querySelectorAll("#nations button")){
      country.click()
      await check("#list img")
      for(const item of document.querySelectorAll("#list button")){
        item.click()
        if(!document.getElementById("face").hidden){
          document.getElementById("face").click()
          await check("#display img")
          document.getElementById("full").click()
        }
      }
      for(const choice of document.querySelectorAll("#sheets button")){choice.click();await check("#sheet")}
    }
    const movie=document.querySelector("video")
    if(!movie.videoWidth)throw Error("Video unavailable")
    return {images:images.size,video:[movie.videoWidth,movie.videoHeight]}
  })
  assert.equal(report.images,183)
  assert.equal(await p.locator("#chapters button").count(),10)
  assert.deepEqual(errors,[])
  await p.reload()
  await p.locator("#face").click()
  await p.screenshot({path:"QA/tmp/compare.jpg",quality:90})
  await p.locator("#all").click()
  assert.equal(await p.locator("#display figure").count(),10)
  await p.evaluate(()=>Promise.all([...document.querySelectorAll("#display img")].map(i=>i.decode())))
  await p.locator("#display").screenshot({path:"QA/world/portraits.jpg",quality:94})
  await p.setViewportSize({width:412,height:812})
  assert(await p.evaluate(()=>document.body.scrollWidth<=innerWidth))
  console.log(report)
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exit(1)})
