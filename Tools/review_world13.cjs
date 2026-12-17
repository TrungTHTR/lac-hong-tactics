const {chromium}=require('playwright'),assert=require('node:assert/strict'),{pathToFileURL}=require('node:url');
(async()=>{
 const b=await chromium.launch({channel:'chrome'});
 try {
  const p=await b.newPage({viewport:{width:1344,height:945}});
  const errors=[];
  p.on('pageerror',e=>errors.push(e.message));
  await p.goto(pathToFileURL('QA/VN13-1/Review.html').href);
  const tags=await p.locator('option').evaluateAll(options=>options.map(o=>o.value));
  assert.equal(tags.length,10);
  for(const tag of tags) {
    await p.selectOption('#team',tag);
    for(const key of ['0','2','faces','views','compare']){
      await p.click('[data-k="'+key+'"]');
      await p.evaluate(async()=>Promise.all([...document.images].filter(i=>!i.hidden).map(i=>i.decode())));
      assert((await p.locator('#current').getAttribute('src')).includes(tag+'-'));
    }
  }
  await p.click('#next');await p.click('[data-k="0"]');
  await p.screenshot({path:'QA/tmp/world13/gallery.png'});
  for(const key of ['0','views','faces']){
    await p.evaluate(async({tags,key})=>{
      document.body.innerHTML='';
      document.body.style='display:grid;grid-template-columns:repeat(2,1fr)';
      for(const tag of tags){
        const img=document.createElement('img');img.src=tag+'-'+key+'.jpg';
        document.body.append(img);await img.decode();
      }
    },{tags,key});
    await p.setViewportSize({width:900,height:120});
    await p.screenshot({path:'QA/tmp/world13/all-'+key+'.jpg',fullPage:true});
  }
  for (const [file,seconds] of [['motion.mp4',8],['fall.mp4',3.5]]){
    await p.goto(pathToFileURL('QA/VN13-1/Review.html').href);
    await p.click('a[href="'+file+'"]');
    await p.waitForFunction(s=>document.querySelector("video")?.duration>=s,seconds);
    await p.waitForFunction(()=>document.querySelector("video").readyState>=2);
  }
  assert.deepEqual(errors,[]);console.log('10 teams, 50 view states, both clips decoded');
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
