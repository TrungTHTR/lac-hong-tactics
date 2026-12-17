const {chromium}=require('playwright'),fs=require('node:fs'),assert=require('node:assert/strict');
const side=process.argv[2]||'after', dir='QA/VN13/studio/';
fs.mkdirSync(dir,{recursive:true});
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-webgl','--force_high_performance_gpu','--autoplay-policy=no-user-gesture-required']});
 try {
 const p=await browser.newPage({viewport:{width:1600,height:1000}}),errors=[];
 p.on('pageerror',e=>errors.push(e.message));
 p.on('console',m=>{if(m.type()==='error'||/exception|shader error/i.test(m.text()))errors.push(m.text().slice(0,250))});
 await p.goto('http://127.0.0.1:8765/');
 const wait=s=>p.waitForFunction(s,null,{timeout:60000});
 await wait('ready&&unity');
 await p.evaluate(()=>{options.quality=2;options.resolution=1;options.muted=true;options.fx=true;apply()});
 await p.addStyleTag({content:'main,#labels,#zones,#ordersMap,#toast,#signal{visibility:hidden!important}'});
 for(const k of [3,2,0,4,5,6,7,8,9,10,1]){
  await p.evaluate(k=>{gallery={kind:k,nation:0};showGallery()},k);
  await wait("screenName==='gallery'&&!dialog.innerHTML&&gallery.kind==="+k);
  await p.waitForTimeout(830);
  const human=[0,2,3,4].includes(k);
  const poses=human?['167,5,1.04','143,9,3.78','223,6,1.33']:['133,22,3.62','229,24,3.65'];
  for(let i=0;i<poses.length;i++){
   await p.evaluate(s=>cmd('inspect '+s),poses[i]);await p.waitForTimeout(280);
   await p.screenshot({path:dir+side+'-'+k+'-'+i+'.jpg',quality:96,clip:{x:350,y:0,width:1250,height:1000}})
  }
  console.log(side,k)
 }
 assert.deepEqual(errors,[])
 } finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
