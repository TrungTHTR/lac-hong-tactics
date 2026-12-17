// Internal QA, fixed legal positions, no gameplay state or time injection.
const {chromium}=require("playwright"), fs=require("node:fs"), assert=require("node:assert/strict");
const ordnance=process.argv[2]==='sortie';
const out='QA/VN13/', temp=ordnance?'QA/tmp/vn13/sortie/':'QA/tmp/vn13/', url='http://127.0.0.1:8765/';
fs.mkdirSync(out,{recursive:true}); fs.mkdirSync(temp,{recursive:true});
const names='Commander Base Infantry Militia Engineer Tank Artillery Guard Missile Plane Navy'.split(' ');
const mode=process.argv[2]||'review';
const hd=mode==='hd';
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--enable-webgl','--enable-unsafe-swiftshader','--force_high_performance_gpu','--disable-background-timer-throttling','--autoplay-policy=no-user-gesture-required']});
 const p=await browser.newPage({viewport:hd?{width:1920,height:1080}:{width:1280,height:720}});
 const go=s=>p.evaluate(s), delay=ms=>p.waitForTimeout(ms), wait=s=>p.waitForFunction(s,null,{timeout:60000});
 const report={models:[],fps:[],errors:[]};
 const shot=async n=>{ await delay(320);await p.screenshot({path:(mode==='probe'||ordnance?temp:out)+n+'.jpg',quality:94}) };
 const log=s=>console.log(s);
 p.on('pageerror',e=>{log(e.message);report.errors.push(e.message)});
 p.on('console',msg=>{let s=msg.text();if(/exception|shader error|unsupported shader|invalidoperation|undefined symbol/i.test(s)||msg.type()==='error'){log(s.slice(0,300));report.errors.push(s.slice(0,300))}});
 await p.addInitScript(()=>{
    // Count only display frames with WebGL drawing commands from the Unity canvas.
    const proto=WebGL2RenderingContext.prototype;
    let drew=false;
    window.samples=[];
    for(const method of ['drawArrays','drawElements','drawElementsInstanced','drawArraysInstanced']){
       let f=proto[method];
       proto[method]=function(...args){
         if(this.canvas.id==='game')drew=true;
         return f.apply(this,args)
       }
    }
    function tick(t){if(drew)window.samples.push(t);drew=false;requestAnimationFrame(tick)}
    requestAnimationFrame(tick);
 });
 const quality=async q=>{
    await p.evaluate(q=>{options.quality=q;options.resolution=[.70,.85,1][q];options.grid=false;options.muted=true;options.fx=true;options.shadows=true;options.water=true;apply()},q);
    await delay(780)
 };
 async function bench(label){
   await delay(1400);
   await go('samples.length=0');
   await delay(6000);
   const stats=await p.evaluate(()=>{
     let v=samples.slice(),dt=v.slice(1).map((t,i)=>t-v[i]).sort((a,b)=>a-b);
     return {quality:options.quality,scale:options.resolution,n:v.length,ms:Math.round(v.at(-1)-v[0]),fps:+(1000*(v.length-1)/(v.at(-1)-v[0])).toFixed(1),p95ms:+dt[Math.floor(dt.length*.95)].toFixed(1)}
   });
   log({label,...stats});report.fps.push({label,...stats})
 }
 async function match(seed){
    if(await go("screenName!=='menu'")){await go('home()');await wait("screenName==='menu'")}
    await p.evaluate(seed=>launch({...fresh(),local:true,version:5,advanced:true,tactics:true,seed}),seed);
    await wait("state?.monsoon && points.length && info?.data?.seed==="+seed);
    await p.getByRole('button',{name:'Sẵn sàng',exact:true}).click({timeout:10000});
    await wait("!dialog.innerHTML && !animating");
    await delay(650);
    log(await go("JSON.stringify({seed:state.seed,w:state.weather,m:state.tiles.map((t,i)=>t===2||t===1||t===6?[i,t]:null).filter(Boolean),red:state.units.filter(u=>u.id&&u.side===0).map(u=>[u.k,u.pos])})"));
 }
 const model=async k=>{
    await p.evaluate(k=>{gallery={kind:k,nation:0};showGallery()},k);
    await wait("screenName==='gallery'&&!dialog.innerHTML&&gallery.kind==="+k);
    await delay(340)
 };
 async function frame(x,z,angle=-14,dist=5.5){
    await p.evaluate(([x,z,a,d])=>{cmd('reset');cmd('pan '+x+','+z);cmd('drag '+a+',-19');cmd('zoom '+(d-19.6))},[x,z,angle,dist]);
    await delay(320)
 }
 try{
   await p.goto(url);await wait('ready && unity');
   report.gpu=await go("(()=>{let g=document.querySelector('#game').getContext('webgl2');return [g.drawingBufferWidth,g.drawingBufferHeight,g.getParameter(g.getExtension('WEBGL_debug_renderer_info').UNMASKED_RENDERER_WEBGL)]})()");
   log(report.gpu);
   await quality(2);
   const seed=Number(process.env.SEED||22191);
   report.seed=seed;
   if(mode==='film'||ordnance){
      const c=await p.context().newCDPSession(p);
      const timeline=[];
      let capture=false, start, t=0, title='';
      c.on("Page.screencastFrame",({data,metadata,sessionId})=>{
        c.send('Page.screencastFrameAck',{sessionId}).catch(()=>{});
        if(!capture)return;
        if(start===undefined)start=metadata.timestamp;
        const name='film-'+timeline.length+'.jpg';
        fs.writeFileSync(temp+name,Buffer.from(data,'base64'));
        timeline.push([name,t+metadata.timestamp-start,title]);
      });
      await p.addStyleTag({content:'main,#labels,#zones,#ordersMap,#toast,#signal{visibility:hidden!important}'});
      async function record(label,duration,perform){
        log(label);
        title=label;start=undefined;capture=true;
        await c.send("Page.startScreencast",{format:"jpeg",quality:95,maxWidth:1280,maxHeight:720,everyNthFrame:1});
        await perform(); await delay(duration);
        capture=false;
        await c.send("Page.stopScreencast");
        t=timeline.at(-1)[1]+.04;
        fs.writeFileSync(temp+"film.json",JSON.stringify(timeline));
      }
      if(ordnance) {
        // Play a legal local game. The second flight enters the Guard circle on e8.
        await go("options.cinema=false;options.speed=1;apply();launch({...fresh(),local:true})");
        await wait("state?.board[15] && info.frame===0 && !animating");
        async function order(from,to,op,n,label,ms){
          await p.evaluate(from=>{if(dialog.firstChild) closeModal();cmd("select "+state.board[from])},from);
          await wait("info.sel===state.board["+from+"]");
          const i=await go("info.moves.findIndex(m=>m.to==="+to+" && m.op==="+op+")");
          assert(i>=0,JSON.stringify([from,to,op,await go("info.moves")]));
          const play=()=>go("cmd('play "+i+"')");
          if(label) await record(label,ms,play);else await play();
          await wait("!animating && info.frame==="+n);
        }
        await order(15,59,0,1);
        await order(90,89,0,2); // Move the Navy away from c8 before striking.
        const jet=await go("state.board[59]");
        await frame(-2,2.18,-15,6.9);
        await order(59,79,2,3,"Không quân   /   Thả bom và quay về",2080);
        assert(await go("state.board[59]==="+jet+" && !state.board[79]"));
        await order(87,76,0,4);
        await frame(-1,2.28,-16,7.1);
        await order(59,92,5,5,"Vùng cấm   /   Phòng không đánh chặn",2620);
        assert(await go("!state.units["+jet+"].hp && state.board[92]"));
        await go('if(dialog.firstChild)closeModal();home()');await wait("screenName==='menu'");
        for(const [k,label,scene] of [[9,"Không quân   /   Cận cảnh thả bom","vehicle"],
          [5,"Xe tăng   /   Đạn pháo","vehicle"],[6,"Pháo binh   /   Đường đạn cầu vồng","vehicle"],
          [8,"Tên lửa   /   Vệt phụt","vehicle"],[2,"Bộ binh   /   Loạt đạn","person"],
          [7,"Phòng không   /   Sóng âm","air"]]){
          await model(k);
          await record(label,3490,()=>go("cmd('demo "+scene+"')"));
          await wait("!animating");
        }
      } else {
      await match(seed);
      await frame(1.19,-1.26,-13,5.92);
      await record("Thung lũng   /   Cao",800,async()=>{for(let j=0;j<48;j++){await go("cmd('drag 0.42,0')");await delay(34)}});
      const unit=await go("state.units.filter(u=>u.k===2&&u.id&&u.side===0).at(-1)");
      await go("cmd('select "+unit.id+"')");await wait('info.sel>0');
      const move=await go("info.moves.findIndex(m=>m.op===0)");
      if(move>=0) {
        await frame(unit.pos%11-5,Math.floor(unit.pos/11)-5.3,-18,4);
        await record("Bộ binh   /   Hành quân",1750,()=>go("cmd('play "+move+"')"));
        await wait("!animating && info.frame===1")
      }
      await go('home()');await wait("screenName==='menu'");
      for(const [k,label,act,duration] of [[0,'Tư lệnh','signal',2800],[2,'Bộ binh','walk',2000],[3,'Dân quân','signal',2650],[4,'Công binh','walk',1900],[5,'Xe tăng   /   Đón quân','demo troop',3950],[6,'Pháo binh','inspect 142,24,3.4',1700],[7,'Phòng không','inspect 142,24,3.6',2350],[8,'Tên lửa','inspect 139,25,3.45',2650],[9,'Không quân','fly',6400],[10,'Hải quân','inspect 123,23,3.1',2400],[1,'Sở chỉ huy','demo shelter',3560],
        [4,'Công binh   /   Vượt sông','demo pontoon',3470],
        [10,'Hải quân   /   Tiếp nhận máy bay','demo wing',3420],
        [9,'Không quân   /   Hiệu ứng trong trận','demo vehicle',3540]]){
        await model(k);
        if(k===3 || k===0 || k===2 || (k===4 && act==='walk')){
          await go("cmd('inspect 163,6,1.22')");
          await delay(270);
          await record(label+'   /   Chân dung',2850,async()=>{});
          await model(k)
        }
        if(k===5){
          await go("cmd('inspect 137,23,3.37')");
          await delay(250);
          await record("Xe tăng   /   Chất liệu",1950,async()=>{});
        }
        await record(label,duration,()=>go("cmd('"+act+"')"));
        await wait("!animating");
      }
      await go('home()');await wait("screenName==='menu'");
      await match(1931);await frame(1.19,-1.26,-13,5.92);await delay(850);
      await record("Mưa bão   /   Cao",2300,async()=>{});
      }
      log([timeline.length,t]);
      report.duration=t;
      report.scenes=Array.from(new Set(timeline.map(v=>v[2])));
   } else if(mode==='probe'){
      await match(seed);await shot('probe-board');
      await frame(1.19,-1.26,-13,5.92);await shot('probe-river');
      await frame(1,-3,14,4.2);await shot('probe-close');
      await go('home()');await wait("screenName==='menu'");
      await model(3);await shot('probe-militia');await go("cmd('inspect 158,6,1.35')");await shot('probe-face');
      await model(5);await shot('probe-tank')
   }else if(mode==='benchmark'||hd){
      await match(seed);
      for(const q of (hd?[1,2]:[1,2,0,2])){
        await quality(q);await go("cmd('reset')");await shot((hd?'hd-':'')+'board-'+q);
        if(q) await bench('board');
        await frame(1.19,-1.26,-13,5.92);await shot((hd?'hd-':'')+'river-'+q);
        if(q) await bench('river');
        assert.equal(await go("info.frame"),0);
        assert.equal(await go("state.seed"),seed);
      }
   }else if(mode==='review'){
      for(const k of [0,2,3,4,5,6,7,8,9,10,1]){
        await model(k);await shot(names[k]);report.models.push(k)
      }
      await go('home()');await wait("screenName==='menu'");
      await match(1931);await frame(1.19,-1.26,-13,5.92);
      await delay(1300);await shot("storm");
      await match(seed);
      await frame(1.19,-1.26,-13,5.92);
      await p.addStyleTag({content:'main,#labels,#ordersMap,#zones{visibility:hidden!important}'});
      await shot("valley");
      await frame(2.5,-1.2,24,4.8);await shot("karst");
      await frame(1.15,-2.3,6,4.5);await shot("column");
      await match(3219);
      await frame(1.45,-1.4,-16,5.55);await shot("daylight");
      await frame(1.1,-1.1,16,4.4);await shot("bridge");
   }
   assert.deepEqual(report.errors,[]);
 }catch(err){await shot('failure');throw err}
 finally{
    if(hd&&report.fps.length===4)fs.writeFileSync(out+'hd.js','const fullHD='+JSON.stringify(report)+';');
    if(mode==='benchmark'&&report.fps.length===6)fs.writeFileSync(out+'report.js','const results='+JSON.stringify(report)+';');
    fs.writeFileSync((mode==='probe'||ordnance?temp:out)+mode+'.json',JSON.stringify(report,null,2));
    await browser.close()
 }
})().catch(e=>{console.error(e);process.exitCode=1});
