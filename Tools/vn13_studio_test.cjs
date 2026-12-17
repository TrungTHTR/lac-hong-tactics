const fs=require('fs'),{chromium}=require('playwright'),{pathToFileURL}=require('url'),assert=require('assert/strict');
(async()=>{
const b=await chromium.launch({channel:'chrome'});try{
const p=await b.newPage({viewport:{width:1500,height:1000}});
const issues=[];p.on('pageerror',e=>issues.push(e.message));
await p.goto(pathToFileURL('QA/VN13/studio/index.html').href);
const unit=p.locator('#units button');
assert.equal(await unit.count(),11);
let n=0;
for(let i=0;i<11;i++){
 await unit.nth(i).click();
 const views=p.locator('#angles button');
 for(let j=0;j<await views.count();j++){
  await views.nth(j).click();
  await p.evaluate(async()=>{for(let img of document.images)await img.decode()});
  const urls=await p.evaluate(()=>Array.from(document.images).map(img=>[img.src,img.naturalWidth]));
  assert(urls.every(t=>t[1]===1250));assert(urls[0][0]!==urls[1][0]);n++;
 }
}
assert.equal(n,26);
await unit.nth(0).click();await p.keyboard.press('ArrowRight');assert.equal(await p.locator('#current').innerText(),'Bộ binh');await p.keyboard.press('ArrowLeft');
await p.evaluate(()=>scrollTo(0,0));
await p.screenshot({path:'QA/tmp/vn13/studio-page.jpg',quality:93});
await p.locator('#watch').click();
await p.waitForFunction(()=>document.querySelector('#compareVideo').currentTime>3&&!document.querySelector('#compareVideo').paused);
await p.locator('#chapters button').nth(4).click();
await p.waitForFunction(()=>document.querySelector('#fullFilm').currentTime>7&&!document.querySelector('#fullFilm').paused);
assert.deepEqual(issues,[]);console.log(n, 'pairs, keyboard, video',await p.locator('video').evaluateAll(v=>v.map(el=>el.duration)));
} finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
