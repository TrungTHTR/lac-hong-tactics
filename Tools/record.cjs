// Official academy captures. No state edits, only UI actions on a running Unity build.
// node Tools/record.cjs [stills|0..14] then python Tools/films.py
const {chromium}=require("playwright"),fs=require("node:fs"),assert=require("node:assert/strict");
const dir="Web/academy/", work="QA/tmp/academy/";
for(const d of [dir,work])fs.mkdirSync(d,{recursive:true});
const sq=s=>s.charCodeAt(0)-97+11*(Number(s.slice(1))-1);
(async()=>{
 const b=await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader","--disable-background-timer-throttling","--autoplay-policy=no-user-gesture-required"]});
 const p=await b.newPage({viewport:{width:1280,height:720}});
 const errors=[];
 p.on("pageerror",e=>{console.error(e.message);errors.push(e.message)});
 p.on("console",m=>{if(m.type()==="error"||/Exception|undefined symbol/.test(m.text())){console.error(m.text().slice(0,300));errors.push(m.text())}});
 const wait=e=>p.waitForFunction(e,null,{timeout:60000});
 const go=s=>p.evaluate(s);
 const delay=ms=>p.waitForTimeout(ms);
 const caption=async(text,ms=1100)=>{
    await p.evaluate(t=>document.querySelector("#subtitle").textContent=t,text);await delay(ms);
 };
 const start=async(opts={})=>{
    await go("if(state||screenName==='gallery')home()");
    await wait("screenName==='menu'");
    await p.evaluate(o=>launch({...fresh(),local:true,...o}),opts);
    await wait("state && info.frame===0 && points.length && !animating && !dialog.innerHTML");
    await delay(400);
 };
 const select=async s=>{
    const id=await go("state.board["+sq(s)+"]");
    await go("selectPiece("+id+",true)");
    await wait("info.sel==="+id);
 };
 const order=async(a,z,op=0)=>{
    const from=await go("info.frame");
    if(await go("state.board["+sq(a)+"]!==info.sel"))await select(a);
    const i=await go("info.moves.findIndex(m=>m.to==="+sq(z)+" && m.op==="+op+")");
    assert(i>=0,JSON.stringify([a,z,op,await go("info.moves")]));
    await go("target("+sq(z)+")");
    if(await go("!!document.querySelector('#orders,#dialog button.primary')")){
      await delay(540);
      const btn=p.locator('#orders button.primary,#orders button.danger,#dialog button.primary,#dialog button.danger');
      const choice=await go("info.moves.filter(m=>m.to==="+sq(z)+").findIndex(m=>m.op==="+op+")");
      await btn.nth(choice).click();
    }
    await wait("!animating && info.frame==="+(from+1));
    await delay(330);
 };
 let frames=[],recording=false,stamp;
 try{
   await p.goto("http://127.0.0.1:8765/");
   await wait("ready && unity");
   await go("options.quality=2;options.speed=1;options.resolution=1;options.muted=true;apply()");
   await p.evaluate(()=>{
     const text=document.createElement("div"); text.id="subtitle";
     text.style.cssText="position:absolute;bottom:1%;left:50%;transform:translateX(-50%);width:max-content;max-width:90%;padding:.52em 1em;background:#051923ee;border-left:4px solid #fbd08a;pointer-events:none;font:600 23px Segoe UI;color:#fff;z-index:9";
     document.body.append(text);
   });
   await p.addStyleTag({content:"#subtitle:empty{display:none}"});
   const c=await p.context().newCDPSession(p);
   c.on("Page.screencastFrame",({data,metadata,sessionId})=>{
     c.send("Page.screencastFrameAck",{sessionId}).catch(()=>{});
     if(recording)frames.push({data,time:metadata.timestamp});
   });
   async function clip(i,fn){
     if(process.argv[2] && !process.argv.slice(2).includes(String(i)))return;
     console.log("chapter",i);
     await fn[0]();
     frames=[]; recording=true;
     await c.send("Page.startScreencast",{format:"jpeg",quality:91,maxWidth:1280,maxHeight:720,everyNthFrame:1});
     await fn[1]();
     await delay(400);
     recording=false;
     await c.send("Page.stopScreencast");
     assert(frames.length>3);
     let timeline=[];
     for(const [n,f] of frames.entries()){
       const file=i+"-"+n+".jpg";
       fs.writeFileSync(work+file,Buffer.from(f.data,"base64"));
       timeline.push([file,f.time-frames[0].time]);
     }
     fs.writeFileSync(work+i+".json",JSON.stringify(timeline));
     console.log("frames",frames.length,"seconds",timeline.at(-1)[1]);
     await caption("",0);
   }
   const checkStart=async()=>{
     await start({minimal:true});
     await go("options.speed=4;apply()");
     await order("g2","c6");await order("h8","h7");
     await go("options.speed=1;apply()");
   };
   await clip(0,[()=>start(),async()=>{
     await select("g1");await caption("Đỏ đi trước. Chọn Tư lệnh ở g1 rồi chạm f1.");
     await order("g1","f1");
     await caption("Đến lượt Xanh. Mỗi bên đi một nước.",700);
     await order("g12","f12");
     await caption("Từ f1, chọn Sở chỉ huy f2 để vào trú ẩn.");
     await order("f1","f2",3);
     await caption("Đồn còn đứng vững, Tư lệnh không thể bị chiếu hay bắt.");
   }]);
   await clip(1,[()=>start({lesson:1}),async()=>{
     await select("e4");await caption("Dân quân có thể đi chéo một ô.");
     await caption("Chạm f5 để bắt quân. Không cần xác nhận.",900);
     await order("e4","f5",1);
     await caption("Quân thắng chiếm ô vừa bắt.",1100);
   }]);
   await clip(2,[()=>start(),async()=>{
     await caption("Sông nằm giữa hai hàng 6 và 7.");
     await order("g5","g6"); await order("g8","g7");
     await select("g6");await caption("Dân quân có thể qua sông ở cột g.");
     await order("g6","g7",1);
     await caption("Quân nặng cần qua cầu f, h hoặc nhờ Công binh.");
   }]);
   await clip(3,[()=>start(),async()=>{
     await select("d3");await caption("Chọn Pháo binh d3 rồi chọn Công binh d5.");
     await order("d3","d5",3);
     await caption("Công binh mở cầu phao. Xanh đi một nước.");
     await order("k8","k7");
     await go("selectPiece(state.board[47])");
     await caption("Chọn Công binh để đi cùng, chọn Pháo binh để tách.");
     await p.locator("#dialog button").filter({hasText:"Cả nhóm"}).click();
     await delay(430);
     await caption("Các ô sáng cho biết tầm đi của quân đã chọn.");
     await go("closeModal()");
     if(await go("info.sel!==state.board[47]"))await select("d5");
     await order("d5","d6");
   }]);
   await clip(4,[async()=>{await start();await order("e2","e6");await order("k8","k7")},async()=>{
     await select("e6");await caption("Tên lửa giữ vùng tròn bán kính hai ô.",1700);
     await caption("Dấu × báo mất máy bay, kể cả khi chỉ bay xuyên qua.",1800);
     await order("e6","g8",5);
     await caption("Máy bay rơi tại ô đầu tiên trong vòng. Mục tiêu an toàn.",1600);
   }]);
   await clip(5,[checkStart,async()=>{
     await select("c6");await caption("Đến c8 để chiếu Tư lệnh Xanh trên đường chéo.");
     await order("c6","c8");assert(await go("state.check"));
     await caption("Cả hai phe cùng thấy báo chiếu.",1900);
     await select("g12");await caption("Xanh phải giải chiếu. Hết cách giải là chiếu hết.");
     await order("g12","h12");
   }]);
   await clip(6,[checkStart,async()=>{
     await caption("Quân tạo thế chiếu được phong Anh hùng.");
     await order("c6","c8");await caption("Ngôi sao sáng trên quân đang chiếu.",2200);
     await order("g12","h12");
     await select("c8");await go("cmd('zoom -8');cmd('pan -2,1.5')");
     await caption("Huy hiệu được giữ đến cuối ván. Chỉ số không đổi.",2300);
   }]);
   await clip(7,[()=>start({tactics:true}),async()=>{
     await caption("Chế độ Chiến thuật cho ba quân khác nhau hành động.");
     await order("g5","g6");await order("f4","f6");
     await select("e2");await caption("Lệnh thứ ba thuộc về máy bay.",1300);
     await order("e2","e6");
     await caption("Sau lệnh thứ ba, quyền đi chuyển sang Xanh.",1250);
     await order("g8","g7");await go("cmd('end')");await wait("state.side===0 && !animating");
     await select("g6");await caption("Sát thương và máu còn lại hiển thị trên mục tiêu.",1700);
     await order("g6","g7",1);
     await caption("Quân còn máu vẫn giữ ô.",1300);
   }]);
   await clip(8,[()=>start({minimal:true}),async()=>{
     await caption("Tối giản có 13 quân mỗi phe, vẫn đủ 11 loại.",1500);
     await select("e4");await caption("Hai Xe tăng ở e4 và i4. Không quân đứng ở g2.",1600);
     await order("e4","e6");await caption("Một nước mỗi lượt. Bắt hoặc chiếu hết Tư lệnh để thắng.",1600);
   }]);
   const field=(id)=>async()=>{await start({lesson:id,tactics:true});await delay(550)};
   for(const [index,lesson,from,to,gun,goal,first,second] of [
     [9,40,"h5","h8","f10","i10","Không chiến · Hạ máy bay địch tại h8.","Máy bay phải chiếm h8. Từ đây đã thấy Tư lệnh ở i10."],
     [10,41,"b3","b6","d6","d9","Đấu tàu · Đánh chìm tàu ở b6.","Tàu bắt buộc tiến vào b6 và phát hiện mục tiêu d9."],
     [11,42,"b3","c4","d5","d8","Hải quân · Cột c là bờ biển.","Chiếm c4 sau khi hạ quân trên bờ. Đã thấy d8."],
     [12,43,"d4","g4","f9","i6","Pháo binh · Bắn qua quân chắn ở f4.","Pháo chiếm g4. Quân chắn vẫn còn ở f4."]
   ]){
     await clip(index,[field(lesson),async()=>{
       await select(from);await caption(first,1850);
       await order(from,to,1);assert(await go("state.board["+sq(to)+"] && state.board["+sq(goal)+"]"));
       await caption(second,2100);await select(gun);
       await caption("Pháo "+gun+" kết thúc trận bằng đòn đánh vào "+goal+".",1750);
       await order(gun,goal,1);assert(await go("state.result===1"));await delay(650);
     }]);
   }
   await clip(13,[field(35),async()=>{
     await select("g6");await caption("Tư lệnh trú trong Sở chỉ huy g8. Đồn còn 5 HP.",2000);
     await order("g6","g8",1);
     assert(await go("state.units[state.board["+sq("g8")+"]].k===0"));
     await caption("Đồn bị phá. Tư lệnh vẫn còn đủ 8 HP và giữ ô g8.",2000);
     await select("d8");await caption("Dành hai lệnh còn lại cho Pháo binh và Dân quân.",1600);
     await order("d8","g8",1);await order("h7","g8",1);assert(await go("state.result===1"));
   }]);
   await clip(14,[()=>start({lesson:4}),async()=>{
     await select("d4");await caption("Pháo ở d4 có thể bắn vượt qua Bộ binh d5.",2000);
     await caption("Cửa sông d7 nằm ngoài hai cột biển a và b.",2150);
     await order("d4","d7",1);
     assert(await go("state.board["+sq("d4")+"]===0 && state.units[state.board["+sq("d7")+"]].k===6"));
     await caption("Hạ Xe tăng, Pháo phải chiếm d7.",2000);
   }]);
   if(!process.argv[2]||process.argv.slice(2).includes("stills")){
     await go("home()");await wait("screenName==='menu'");
     for(let i=0;i<11;i++){
       await go("gallery.kind="+i+";showGallery()");
       await wait("screenName==='gallery' && !dialog.firstChild");
       await go("cmd('inspect 148,"+([0,2,3,4].includes(i)?13:28)+",4.25')");
       await delay(600);
       await p.screenshot({path:dir+"unit-"+i+".jpg",type:"jpeg",quality:92,clip:{x:430,y:18,width:740,height:684}});
     }
   }
   assert.deepEqual(errors,[]);
 } catch(e){await p.screenshot({path:work+"problem.png"});throw e}
 finally{await b.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
