// Capture the real WebGL renderer and game audio. No live user data or save slots are touched.
const { chromium } = require("playwright")
const fs = require("node:fs")
const assert = require("node:assert/strict")

;(async () => {
  const browser = await chromium.launch({
    channel: process.argv[2] || "chrome", headless: true,
    args: ["--enable-webgl", "--disable-background-timer-throttling", "--autoplay-policy=no-user-gesture-required"]
  })
  const p = await browser.newPage({ viewport: { width: 1280, height: 720 } })
  const report = { demos: [], errors: [], events: [], camera: [] }
  const wait = s => p.waitForFunction(s, null, { timeout: 75000 })
  const snap = async name => {
    // Keep the captured frame even if Windows briefly locks the previous screenshot.
    const png = await p.screenshot()
    for (let attempt = 0; ; attempt++) {
      try {
        await fs.promises.writeFile("QA/"+name+".png", png)
        return
      } catch (e) {
        if (attempt >= 24 || !["EBUSY","EPERM","UNKNOWN"].includes(e.code)) throw e
        await p.waitForTimeout(90)
      }
    }
  }
  p.on("pageerror", e => report.errors.push(e.message))
  p.on("console", e => {
    if (e.type() === "error" || /Exception|shader.*(?:Tide|Plume)|MissingReference/i.test(e.text())) report.errors.push(e.text())
  })
  p.on("response", r => { if (r.status() >= 400) report.errors.push(r.url()) })
  try {
    await p.goto("http://127.0.0.1:8765/")
    await wait("ready && unity")
    await p.evaluate(async () => {
      options.shake = false
      apply()
      const ctx = new AudioContext()
      await ctx.resume()
      const bus = ctx.createMediaStreamDestination()
      const Native = window.Audio
      window.Audio = function (url) {
        const a = new Native(url)
        ctx.createMediaElementSource(a).connect(bus)
        return a
      }
      window.capture = () => {
        let stream = canvas.captureStream(30)
        stream.addTrack(bus.stream.getAudioTracks()[0])
        const recorder = new MediaRecorder(stream, { mimeType: "video/webm;codecs=vp8,opus", videoBitsPerSecond: 4500000 })
        const chunks = window.chunksForReview = []
        recorder.ondataavailable = e => chunks.push(e.data)
        recorder.start()
        window.finish = () => new Promise(resolve => {
          recorder.onstop = () => {
            const reader = new FileReader()
            reader.onload = () => resolve(reader.result.split(",")[1])
            reader.readAsDataURL(new Blob(chunks))
          }
          recorder.stop()
        })
      }
      const original = window.delta
      window.events = []
      window.delta = msg => {
        if (msg.type === "animate") window.startTime = performance.now()
        if (msg.type === "sound") events.push([msg.k,msg.eventId])
        original(msg)
      }
    })
    await p.evaluate(()=>study(3))
    await wait("state && info.data.lesson===3")
    await p.evaluate(()=>{options.grid=false;apply();cmd("zoom -12");cmd("pan -3.4,0");cmd("drag -24,-20")})
    await p.waitForTimeout(500)
    await p.evaluate(()=>capture())
    await p.waitForTimeout(2200)
    await p.evaluate(()=>{cmd("reset");cmd("zoom -14");cmd("pan 5.6,-1");cmd("drag 49,-25")})
    await p.waitForTimeout(1900)
    await p.evaluate(()=>home())
    await wait("!state")
    for (const [kind, title, shots] of [
      [9, "plane", [[1050,"launch"], [1790,"burst"]]],
      [7, "guard", [[1030,"salvo"]]],
      [4, "engineer", [[2100,"knees"], [2890,"settle"]]],
      [10,"navy",[[480,"tide"]]]
    ]) {
      await p.evaluate(k => {gallery={nation:0,kind:k};showGallery()},kind)
      await wait("screenName==='gallery' && !dialog.innerHTML && !animating")
      await p.waitForTimeout(380)
      if (kind===4) await snap("kit")
      if (kind===4) await p.waitForTimeout(900)
      if(kind===9) await p.locator(".studio select").nth(2).selectOption("1")
      if(kind===4 || kind===10) await p.locator(".studio select").nth(2).selectOption("3")
      await p.getByRole("button",{name:"Xem hoạt cảnh"}).click()
      await wait("animating")
      for (const [time, name] of shots) {
        await wait("performance.now()-startTime>="+time)
        await snap(name)
      }
      await wait("!animating && screenName==='gallery'")
      report.demos.push(title)
      console.log("Recorded",title)
    }
    const data = await p.evaluate(()=>finish())
    fs.writeFileSync("QA/review.webm",Buffer.from(data,"base64"))
    report.events = await p.evaluate(()=>window.events.filter(e=>e[0]!==11))
    assert.deepEqual(report.events,[[9,2],[5,4],[7,2],[9,4],[9,2],[4,4],[9,2],[10,4]])
    await p.evaluate(()=>{ options.quality=0;apply();cmd("demo") })
    await wait("animating")
    await p.keyboard.press("Space")
    await wait("!animating")
    assert.equal(await p.evaluate(()=>!!mem.auto),false)
    await p.evaluate(()=>{options.quality=2;apply();home()})
    await wait("screenName==='menu'")
    for(const [lesson, cinema] of [[7,true],[4,true],[1,true],[4,false],[0,true]]) {
      await p.evaluate(([i,cinema])=>{options.cinema=cinema;apply();study(i)},[lesson,cinema])
      await wait("state && info.data.lesson==="+lesson+" && !state.result")
      await p.evaluate(()=>cmd("select "+info.sourceId))
      await wait("info.moves.length>0")
      await wait("points.length===264")
      await p.waitForTimeout(220)
      const before = await p.evaluate(()=>points.slice())
      await p.evaluate(()=>cmd("play "+info.moves.findIndex(m=>m.to===info.goal)))
      await wait("animating")
      const zoom = cinema && (lesson===4 || lesson===1)
      await wait("performance.now()-startTime>="+(zoom?1420:lesson?610:300))
      const changed = await p.evaluate(before=>points.some((x,i)=>Math.abs(before[i]-x)>.01),before)
      report.camera.push({lesson,cinema,changed})
      assert.equal(changed,zoom)
      await snap("tmp/study-"+lesson+"-"+cinema)
      await wait("state.result && !animating")
      assert.deepEqual(await p.evaluate(()=>window.events.filter(e=>e[0]!==11).at(-1)), lesson===7?[2,3]:lesson===4?[5,4]:lesson===0?[2,1]:[2,4])
    }
    await p.evaluate(()=>{home()})
    await wait("screenName==='menu'")
    await p.evaluate(()=>study(3))
    await wait("state && info.data.lesson===3")
    await p.evaluate(()=>{options.grid=false;apply();cmd("zoom -12");cmd("pan -3.4,0");cmd("drag -24,-20")})
    await p.waitForTimeout(650)
    await snap("shore")
    await p.waitForTimeout(560)
    await snap("tmp/delayed")
    assert(!fs.readFileSync("QA/shore.png").equals(fs.readFileSync("QA/tmp/delayed.png")))
    await p.evaluate(()=>{cmd("reset");cmd("zoom -14");cmd("pan 5.6,-1");cmd("drag 49,-25")})
    await p.waitForTimeout(550)
    await snap("grove")
    report.video = await p.evaluate(async () => {
      const el = document.createElement("video")
      el.muted=true
      const frame = new Promise((resolve,reject)=>{
        el.onloadeddata=()=>resolve([el.videoWidth,el.videoHeight])
        el.onerror=()=>reject(new Error("WebM decode failed"))
      })
      el.src=URL.createObjectURL(new Blob(chunksForReview,{type:"video/webm"}))
      return frame
    })
    assert.deepEqual(report.video,[1280,720])
  } catch(e) {
    report.errors.push(e.stack)
    await snap("tmp/review-error")
  } finally {
    fs.writeFileSync("QA/review.json",JSON.stringify(report,null,2))
    console.log(report)
    await browser.close()
    if (report.errors.length) process.exitCode=1
  }
})().catch(e=>{console.error(e);process.exit(1)})