const {chromium}=require('playwright'),assert=require('node:assert/strict');
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-webgl','--enable-unsafe-swiftshader']});
 try {
  for(const mobile of [false,true]){
   const page=await browser.newPage({hasTouch:mobile,isMobile:mobile,viewport:mobile?{width:844,height:390}:{width:1366,height:768}});
   const faults=[];
   page.on('pageerror',e=>faults.push(e.message));
   await page.goto('http://127.0.0.1:8765/');
   const wait=q=>page.waitForFunction(q,null,{timeout:60000});
   await wait("ready && unity");
   await page.evaluate("options.en="+mobile+";apply();menu();academy()");
   assert.equal(await page.evaluate("chapters().length"),15);
   for(let i=0;i<15;i++){
    await page.locator(".academy nav button").nth(i).click();
    await wait("document.querySelector('#lesson-video')?.currentTime>.08");
    const metadata=await page.evaluate(()=>{
     const v=document.querySelector('#lesson-video'),nav=document.querySelector('.academy nav'),active=nav.querySelector('.on');
     return [v.videoWidth,v.videoHeight,v.duration,v.poster,active.getBoundingClientRect().top>=nav.getBoundingClientRect().top-1];
    });
    assert(metadata[0]===960 && metadata[1]===540 && metadata[2]>4 && metadata[3].endsWith("/"+i+".jpg") && metadata[4],JSON.stringify(metadata));
    if(i===10 || i===13)await page.screenshot({path:"QA/VN15-1/academy-"+i+(mobile?"-touch":"")+".jpg",quality:90});
   }
   await page.locator(".academy section button").first().click();
   await wait("info?.data?.lesson===4");
   await page.evaluate("home()");
   await wait("!state");
   await page.evaluate("lessons(8)");
   assert.equal(await page.locator(".levels button").count(),28);
   await page.locator(".levels button").last().click();
   await wait("info?.data?.lesson===43");
   assert.deepEqual(faults,[]);
   console.log(mobile?"Mobile EN":"Desktop VI","15 chapters played, practice link and 28 puzzles verified");
   await page.close();
  }
 } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
