// Smoke-test the local review as a standalone page, without a server.
const {chromium}=require("playwright"), assert=require("node:assert/strict");
const {pathToFileURL,fileURLToPath}=require("node:url"),fs=require("node:fs");
(async()=>{
 const browser=await chromium.launch({channel:"chrome"});
 try {
  const p=await browser.newPage({viewport:{width:1440,height:960}});
  const errors=[];
  p.on('pageerror',e=>errors.push(e.message));
  p.on('requestfailed',r=>{if(!r.url().endsWith('.mp4'))errors.push(r.url())});
  await p.goto(pathToFileURL('QA/VN13/Review.html').href);
  await p.waitForFunction(()=>document.querySelector('video').duration>35);
  const vid=p.locator('video');
  const duration=await vid.evaluate(v=>v.duration);
  await vid.evaluate(v=>{v.muted=true;v.currentTime=12;return v.play()});
  await p.waitForFunction(()=>document.querySelector('video').currentTime>12.2);
  await vid.evaluate(v=>v.pause());
  const chapters=p.locator('#chapters button');
  assert(await chapters.count()>=14);
  await chapters.nth(5).click();
  await p.waitForFunction(()=>document.querySelector('video').currentTime>=10 && !document.querySelector('video').paused);
  await vid.evaluate(v=>v.pause());
  const valid=async()=>p.evaluate(async()=>{
    await Promise.all(Array.from(document.images).map(im=>im.decode()));
    return Array.from(document.images).every(im=>im.naturalWidth>=1280);
  });
  const buttons=p.locator('#kinds button');
  assert.equal(await buttons.count(),11);
  for(let i=0;i<11;i++) {
    await buttons.nth(i).click();assert(await valid());
    assert.equal(await buttons.nth(i).getAttribute('aria-pressed'),'true');
  }
  for(const size of ['large','small'])for(const scene of ['board','river']){
    await p.locator('#'+size).click();await p.locator('#'+scene).click();
    assert(await valid());
    const w=size==='large'?1920:1280;
    assert.equal(await p.locator('#high').evaluate(im=>im.naturalWidth),w);
    assert((await p.locator('#stats').innerText()).includes('FPS'));
    await p.locator('#range').fill('27');
    assert.equal(await p.locator('#cut').evaluate(div=>div.style.left),'27%');
    const refs=await p.locator('a[href]').evaluateAll(links=>links.map(l=>l.href));
    for(const href of refs)assert(fs.existsSync(fileURLToPath(href)),href);
  }
  await p.locator('#range').fill('50');
  await p.locator('#compare').scrollIntoViewIfNeeded();
  await p.screenshot({path:'QA/tmp/vn13/review-page.jpg',quality:92});
  assert.deepEqual(errors,[]);
  console.log("Review passed: 11 models, 2 scenes, 2 resolutions, links and video",duration);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
