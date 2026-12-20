"use strict";

// The host validates every order. Only acknowledged moves reach the local Unity match.
let room = null, joining = false;
const invited = new URLSearchParams(location.search).get("room") || "";
const codePattern = /^[0-9A-F]{8}$/;
let invitePending = codePattern.test(invited);
const myTurn = () => !room || (room.started && !room.pending && !room.lost && state?.side === room.side);
const roomStorage = "lac-hong.seat";
function savedSeat() {
  try { return JSON.parse(sessionStorage.getItem(roomStorage)); } catch { return null; }
}
function exitRoom(forget = false) {
  clearTimeout(room?.timer);
  room = null;
  if (forget) {
    try { sessionStorage.removeItem(roomStorage); } catch {}
  }
}
async function api(body) {
  const response = await fetch("/api/room", {
    method: "POST", headers: {"Content-Type": "application/json"},
    body: JSON.stringify(body), signal: AbortSignal.timeout(7000),
  });
  if (!response.ok) throw response.status;
  return response.json();
}
function roomLobby() {
  if (location.port !== "8766" && location.protocol !== "https:") {
    const url = new URL("/", location.href);
    url.port = "8766";
    return modal(t("Chơi qua IP", "Play over IP"),
      `<p>${t("Máy chủ cần chạy StartLAN.bat. Hai người mở cùng địa chỉ IP của máy chủ trong mạng LAN hoặc VPN riêng, cổng 8766.","Run StartLAN.bat on the host. Both players open the same LAN or private VPN server on port 8766.")}</p>
       <a href="${url.origin}/">${t("Mở máy chủ", "Open server")} · ${url.host}</a>`, "narrow");
  }
  const prev = savedSeat();
  const code = codePattern.test(invited) ? invited : "";
  modal(t("Chơi qua IP", "Play over IP"),
    `<small>${t("Máy chủ", "Server")} · ${location.host}</small>
    ${prev && codePattern.test(prev.code) ? btn(t("Trở lại phòng ", "Resume room ")+prev.code, "enterRoom('sync')", "on") : ""}
    <div class="row"><input id="room-code" maxlength="8" autocomplete="off" spellcheck="false"
       aria-label="${t("Mã phòng", "Room code")}" placeholder="${t("Mã phòng", "Room code")}" value="${code}"
       onkeydown="if(event.key==='Enter')enterRoom('join')">
       ${btn(t("Vào phòng", "Join room"), "enterRoom('join')", code ? "primary" : "")}</div>
    <hr><small>${t("Tạo phòng · Bạn cầm quân Đỏ", "Create room · You play Red")}</small>
    ${select(t("Bộ luật","Rules"), ruleNames(), config.advanced?3:config.minimal?2:+config.tactics,"setRule(+this.value)")}
    <div class="row">${select(sides()[0], countries(), config.red, "config.red=+this.value") + select(sides()[1], countries(), config.blue, "config.blue=+this.value")}</div>
    ${btn(t("Tạo phòng", "Create room"), "enterRoom('create')", code ? "" : "primary", "network")}`);
}
async function enterRoom(action) {
  if (room || joining) return;
  const code = $("#room-code").value.trim().toUpperCase();
  if (action === "join" && !codePattern.test(code)) return toast(t("Mã phòng gồm 8 ký tự.", "Enter an 8-character code."));
  joining = true;
  wait(t("Đang kết nối", "Connecting"));
  try {
    const data = await api({action, frame:-1, code, red:config.red, blue:config.blue, tactics:config.tactics, minimal:config.minimal, advanced:config.advanced,
      ...(action === "sync" ? savedSeat() : {})});
    room = {code:data.code, key:data.key, side:data.side, online:data.online, started:false};
    try { sessionStorage.setItem(roomStorage, JSON.stringify({code:data.code,key:data.key})); } catch {}
    if (data.paired) startRoom(data);
    else waitingRoom(data);
    schedule(room, 450);
  } catch (e) {
    if (action === "sync" && [401,404].includes(e)) exitRoom(true);
    if (e === 503 && location.protocol === "http:") return modal("VPN",
      `<p>${t("Máy chủ đang chờ kết nối Tailscale. Đăng nhập trên máy chủ, sau đó thử lại.", "Waiting for Tailscale. Sign in on the host, then retry.")}</p>
      <a href="http://127.0.0.1:8766/vpn" target="_blank" rel="noopener noreferrer">${t("Đăng nhập Tailscale","Sign in to Tailscale")}</a>
      ${btn(t("Thử lại","Retry"), "roomLobby()")}`, "narrow");
    roomLobby();
    toast(e === 409 ? t("Phòng đã đủ hai người.", "Room full.") :
      e === 404 ? t("Không tìm thấy phòng trên máy chủ này.", "Room not found on this server.") :
      t("Không vào được phòng. Kiểm tra máy chủ và mạng.", "Check the server and network."));
  } finally { joining = false; }
}
function waitingRoom(data) {
  const links = data.links ?? [location.origin+"/"];
  modal(t("Đang chờ quân Xanh", "Waiting for Blue"),
    `<small>${modeName(data.record.tactics,data.record.minimal,data.record.advanced)} · ${countries()[data.record.red]} / ${countries()[data.record.blue]}</small>
     <div class="room-number">${data.code}</div>
     <p>${t("Gửi link cho người cùng mạng riêng. Người nhận mở link rồi chọn Vào phòng.", "Share the link on your private network. Your guest should select Join room.")}</p>
     ${links.map((url,i)=>`<div class="row"><input readonly class="invite" id="ip${i}" value="${url}?room=${data.code}" onclick="this.select()">${btn(t("Sao chép","Copy"),"copyInvite("+i+")")}</div>`).join("") ||
       t("Chưa thấy IP riêng. Chạy StartLAN.bat và kiểm tra mạng.", "No private address. Run StartLAN.bat and check the network.")}
     ${btn(t("Hủy phòng","Cancel room"), "cancelRoom()")}`, "", "cancelRoom()");
}
async function copyInvite(i) {
  const input = $("#ip"+i);
  input.select();
  try {
    if (navigator.clipboard) await navigator.clipboard.writeText(input.value);
    else if (!document.execCommand("copy")) throw Error();
    toast(t("Đã sao chép link mời.", "Invite copied."));
  } catch { toast("Ctrl+C"); }
}
function cancelRoom() {
  api({action:"cancel",key:room.key,code:room.code}).catch(()=>{});
  exitRoom(true);
  closeModal();
}
function startRoom(data) {
  room.started = true;
  room.online = data.online;
  if(data.view) {
    animating=true;
    if(!state) { turn=lastFrame=-1; wait(t("Đang tải địa hình","Loading terrain")); }
    sendUnity("seat "+JSON.stringify({record:data.record,view:data.view,count:data.count,order:data.visible||{id:0}}));
  } else launch(data.record);
}
function roomBadge() {
  const status = room.lost ? t("Đang kết nối lại…","Reconnecting…") :
    !room.online ? t("Đối thủ mất kết nối","Opponent offline") :
    room.pending ? t("Đang gửi…","Sending…") :
    myTurn() ? t("Đến lượt bạn","Your turn") : t("Chờ đối thủ","Opponent's turn");
  return `<div id="seat"><small>${room.code} · ${t("Phe bạn","You")} · ${sides()[room.side]}</small><br><b>${status}</b></div>`;
}
function roomMenu() {
  modal(t("Phòng ", "Room ") + room.code,
    `<p>${t("Trận vẫn diễn ra. Có thể trở lại từ mục Chơi qua IP trong tab này.", "Play continues. Rejoin via Play over IP in this tab.")}</p>` +
    btn(t("Tiếp tục", "Resume"), "closeModal()", "primary") +
    (info?.data?.captureRevision===2 ? btn(t("Luật thế chỗ","Capture rules"),"captureGuide(captureTab(),'paused')","","book") : "") +
    btn(t("Cài đặt", "Settings"), "settings()") +
    (myTurn() ? btn(t("Đầu hàng","Resign"), "resign()", "danger") : "") +
    btn(t("Về menu","Main menu"), "home()"), "narrow");
}
function roomCommand(line) {
  if (!room) return sendUnity(line);
  const [verb, arg] = line.split(" ");
  if (verb === "pause" || verb === "undo") return;
  if (!["play","end","resign","pick","select"].includes(verb)) return sendUnity(line);
  if (!myTurn() || animating) return;
  if (verb === "select" || verb === "pick") return sendUnity(line);
  const move = verb === "end" ? {id:0,to:-1,op:4} : info.moves[Number(arg)];
  if (!move && verb !== "resign") return;
  room.pending = {frame:info.frame, move, resign:verb === "resign"};
  hud();
  if (!room.busy) schedule(room, 0);
}
function schedule(r, delay) {
  if (r !== room || !r) return;
  clearTimeout(r.timer);
  r.timer = setTimeout(()=>syncRoom(r), delay);
}
function playApproved(r, move) {
  if (move.op === 4) return sendUnity("end");
  if (info.sel !== move.id) sendUnity("select "+move.id);
  // SendMessage may be processed on the following WebGL frame.
  let attempts = 0;
  function play() {
    if (room !== r || animating) return;
    if (info.sel !== move.id && attempts++ < 30) return requestAnimationFrame(play);
    const i = info.moves.findIndex(m=>m.id===move.id && m.to===move.to && m.op===move.op);
    if (i < 0) r.reload = true;
    else sendUnity("play "+i);
  }
  play();
}
async function syncRoom(r) {
  if (r !== room || r.busy) return;
  if (r.started && (!state || animating)) return schedule(r, 250);
  r.busy = true;
  const order = r.pending;
  try {
    const frame = !r.started || r.reload ? -1 : info.frame;
    const data = await api({action:order ? "order" : "sync", code:r.code, key:r.key, frame, ...order});
    if (r !== room) return;
    r.lost = false;
    r.online = data.online;
    if (order) r.pending = null;
    if (!data.paired) return;
    if (data.record) {
      r.reload = false;
      if(!data.view) state=null;
      startRoom(data);
    } else if (data.move) {
      r.pending = null;
      playApproved(r, data.move);
    } else if (data.resign >= 0) sendUnity("resign");
  } catch (e) {
    if (r !== room) return;
    if (e === 401 || e === 404) {
      exitRoom(true);
      home();
      toast(t("Phòng đã hết hạn.", "Room expired."));
    } else if (e === 409 || e === 400) {
      r.pending = null;
      r.reload = true;
      toast(t("Đang đồng bộ lại bàn cờ.", "Resynchronizing."));
    } else {
      if (!r.lost) toast(t("Mất kết nối. Đang thử lại…", "Connection lost. Retrying…"));
      r.lost = true;
    }
  } finally {
    r.busy = false;
    if (r === room) {
      const badge = $("#seat");
      if (badge && badge.outerHTML !== roomBadge()) badge.outerHTML = roomBadge();
      schedule(r, r.lost ? 2000 : r.pending || r.reload ? 0 : 550);
    }
  }
}
