// Review real WebGL output at the same framing, with the in-game user controls.
const { chromium } = require("playwright")
const fs = require("node:fs")
const assert = require("node:assert/strict")
const names = "Commander Base Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy".split(" ")
const out = "QA/vn"
fs.mkdirSync(out, {recursive:true})
;(async()=>{
  const browser = await chromium.launch({channel:"chrome",headless:true,args:["--enable-webgl","--autoplay-policy=no-user-gesture-required"]})
  const p = await browser.newPage({viewport:{width:1366,height:768}})
  const report = { models:[], errors:[], galleryLink:false }
  p.on("pageerror",e=>report.errors.push(e.message))
  p.on("console",e=>{
    if(e.type()==="error" || /exception|missingreference/i.test(e.text()))report.errors.push(e.text())
  })
  p.on("response",r=>{if(r.status()>=400)report.errors.push(r.url())})
  const wait=s=>p.waitForFunction(s,null,{timeout:65000})
  const button=(name)=>p.getByRole("button",{name,exact:true})
  const snapshot=async(name)=>{
    await p.waitForTimeout(380)
    await p.screenshot({path:out+"/"+name+".jpg",type:"jpeg",quality:93})
  }
  try {
    await p.goto("http://127.0.0.1:8765/?review=vn&kind=2")
    await wait("screenName==='gallery' && gallery.nation===0 && gallery.kind===2 && !dialog.innerHTML")
    report.galleryLink=true
    assert.match(await p.title(),/Lạc Hồng/)
    for(const k of [2,0,3,4,5,6,7,8,9,10,1]) {
      if(k!==2) await p.locator(".studio select").nth(1).selectOption(String(k))
      await wait("!dialog.innerHTML && gallery.kind==="+k)
      await snapshot(names[k])
      await button("Cận cảnh").click()
      await snapshot(names[k]+"-detail")
      report.models.push(names[k])
    }
    await p.mouse.move(800,350)
    await p.mouse.down()
    await p.mouse.move(980,501,{steps:10})
    await p.mouse.up()
    await p.mouse.wheel(0,60)
    await p.waitForTimeout(150)
    await button("Đặt lại").click()
    await wait("!dialog.innerHTML")
    await button("Quay lại").click()
    await wait("screenName==='menu'")
    assert.equal(await p.evaluate(()=>!!mem.auto),false)
    assert.equal(await p.locator("h1").textContent(),"LẠC HỒNG")
    await snapshot("Menu")
    await p.getByRole("button",{name:"Chơi mới"}).click()
    await button("Bắt đầu trận").click()
    await wait("state && !info.ai && state.units.filter(u=>u.hp>0).length===38")
    await snapshot("Board")
    report.units=38
  } catch(e) {
    report.errors.push(e.stack)
    await snapshot("failure")
  } finally {
    fs.writeFileSync(out+"/report.json",JSON.stringify(report,null,2))
    console.log(report)
    await browser.close()
    if(report.errors.length)process.exitCode=1
  }
})().catch(e=>{console.error(e);process.exit(1)})