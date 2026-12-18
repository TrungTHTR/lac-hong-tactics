// Record actual Unity canvas frames with browser timestamps. Run Tools/vn13_film.py --vn14 after this.
const {chromium}=require('playwright'),fs=require('node:fs');
const dir='QA/tmp/vn14/film/';
fs.mkdirSync(dir,{recursive:true});
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-webgl','--disable-background-timer-throttling']});
 try {
  const p=await b.newPage({viewport:{width:1280,height:720}});
  const go=x=>p.evaluate(x),delay=x=>p.waitForTimeout(x),wait=x=>p.waitForFunction(x,null,{timeout:60000});
  await p.goto('http://127.0.0.1:8765/');await wait('ready && unity');
  await go('options.quality=2;options.resolution=1;options.muted=true;options.grid=false;apply();gallery={kind:5,nation:0};showGallery()');
  await wait('screenName==="gallery" && !dialog.innerHTML');
  await p.addStyleTag({content:'main,#labels,#ordersMap,#zones,#toast,#signal{visibility:hidden!important}'});
  const c=await p.context().newCDPSession(p);
  let title=null,start,t=0;
  const frames=[];
  c.on('Page.screencastFrame',({data,metadata,sessionId})=>{
    c.send('Page.screencastFrameAck',{sessionId}).catch(()=>{});
    if(!title)return;
    start??=metadata.timestamp;
    const path='clip-'+frames.length+'.jpg';
    fs.writeFileSync(dir+path,Buffer.from(data,'base64'));
    frames.push([path,t+metadata.timestamp-start,title]);
  });
  async function record(text,ms,action){
    title=text;start=undefined;
    await c.send('Page.startScreencast',{format:'jpeg',quality:94,maxWidth:1280,maxHeight:720,everyNthFrame:1});
    if(action)await go(action);
    await delay(ms);
    title=null;
    await c.send('Page.stopScreencast');
    t=frames.at(-1)[1]+.04;
    fs.writeFileSync(dir+'film.json',JSON.stringify(frames));
  }
  await record('VN-14   /   Xe tăng   ·   Đồ họa Cao',3470,"cmd('demo vehicle')");
  await wait('!animating');await go("home()");await wait("!state && screenName==='menu'");
  for(const [id,name,q] of [[33,'Mưa   ·   Đồ họa Vừa',1],[38,'Sương đêm   ·   Đồ họa Cao',2],[39,'Bão   ·   Đồ họa Cao',2]]){
    await go('options.quality='+q+';apply();study('+id+')');
    await wait('info?.data?.lesson==='+id+' && !dialog.innerHTML');
    await go("cmd('reset');cmd('pan 1,2.1');cmd('drag -21,-19');cmd('zoom -11')");
    await delay(3900);
    await record('VN-14   /   '+name,id===39?10700:2950);
  }
  console.log(frames.length,'frames',t,'seconds');
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
