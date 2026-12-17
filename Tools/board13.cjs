// Capture the real board from both sides after two legal moves, including a quality change and replay.
const {chromium}=require('playwright'), assert=require('node:assert/strict');
const out='QA/VN13-1/';
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-webgl','--disable-background-timer-throttling']});
 try{
  const p=await b.newPage({viewport:{width:1600,height:900}});
  const errors=[];
  p.on('pageerror',e=>errors.push(e.message));
  p.on('console',m=>{if(m.type()==='error'||/exception|shader error/i.test(m.text())) errors.push(m.text())});
  const test=s=>p.waitForFunction(s,null,{timeout:60000});
  await p.goto('http://127.0.0.1:8765/');
  await test('ready && unity');
  assert((await p.locator('body').innerText()).includes('VN · 13-1'));
  await p.evaluate(()=>{
   options.quality=2;options.muted=true;options.resolution=1;options.speed=2;apply();
   launch({...fresh(),local:true,red:1,blue:7});
  });
  await test('state && !animating && info.frame===0 && state.units.filter(u=>u.hp>0).length===38');
  const shot=async(name,x,z,yaw,dist)=>{
    await p.evaluate(([x,z,yaw,dist])=>{
      cmd('reset');cmd('pan '+x+','+z);cmd('drag '+yaw+',-24');cmd('zoom '+(dist-19.6));
    },[x,z,yaw,dist]);
    await p.waitForTimeout(950);
    await p.screenshot({path:out+name+'.jpg',quality:94});
  };
  await shot('opening',1,0,-32,14);
  const move=async(from,to,n)=>{
    await p.evaluate(from=>cmd('select '+state.board[from]),from);
    await test('info.sel===state.board['+from+']');
    const index=await p.evaluate(to=>info.moves.findIndex(m=>m.to===to && m.op===0),to);
    assert(index>=0);
    await p.evaluate(i=>cmd('play '+i),index);
    await test('!animating && info.frame==='+n+' && state.board['+to+']');
  };
  await move(50,61,1);await move(83,72,2);
  await shot('opponents',1,0,-64,5.1);
  for(const q of [0,1,2]){
    await p.evaluate(q=>{options.quality=q;apply()},q);
    await shot('quality-'+q,1,0,114,5.6);
  }
  await p.evaluate(()=>launch(mem.auto.data,true));
  await test("screenName==='replay' && info.frame===0");
  await p.evaluate(()=>cmd('seek 2'));
  await test('info.frame===2 && state.board[61] && state.board[72]');
  await shot('replay',1,0,-64,5.1);
  assert.deepEqual(errors,[]);
  console.log('USA vs Japan, 38 pieces, two moves, rotation, Low/Medium/High and replay OK');
 }finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
