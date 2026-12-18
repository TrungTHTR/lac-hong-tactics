"use strict";
const packaged = ["appassets.androidplatform.net","lachong.example"].includes(location.hostname);
const handheld = location.hostname === "appassets.androidplatform.net" || matchMedia("(pointer: coarse)").matches;
if (handheld) document.documentElement.classList.add("touch");
const $ = (s) => document.querySelector(s),
  main = $("main"),
  dialog = $("#dialog"),
  labels = $("#labels"),
  canvas = $("canvas");
let unity,
  db,
  mem = {},
  state = null,
  screenName = "boot",
  ready = false,
  progress = 0,
  rotating,
  animating = false,
  info = null,
  preview = [],
  silent = false,
  turn = -1,
  points = [],
  toastId;
const options = Object.assign(
  {
    en: false,
    quality: handheld ? 0 : 2,
    speed: 1,
    grid: true,
    cinema: true,
    shake: true,
    contrast: false,
    sfx: 0.68,
    music: 0.35, voice: .85, muted:false, musicOn:true, sfxOn:true, voiceOn:true,
    sensitivity:1, fps:60, resolution:handheld ? .85 : 1, shadows:true, fx:true, water:true,
  },
  JSON.parse(localStorage.getItem("delta.options") || "{}"),
);
silent=options.muted;
const t = (a, b) => (options.en ? b : a),
  sendUnity = (s) => unity?.SendMessage("Match", "Command", s),
  cmd = (s) => roomCommand(s);
const countries = () =>
  t(
    "Việt Nam|Hoa Kỳ|Liên Xô|Anh|Đức|Pháp|Trung Quốc|Nhật Bản|Hàn Quốc|Ấn Độ|Israel",
    "Vietnam|United States|Soviet Union|United Kingdom|Germany|France|China|Japan|South Korea|India|Israel",
  ).split("|");
const kinds = () =>
  t(
    "Tư lệnh|Sở chỉ huy|Bộ binh|Dân quân|Công binh|Xe tăng|Pháo binh|Phòng không|Tên lửa|Không quân|Hải quân",
    "Commander|Headquarters|Infantry|Militia|Engineer|Tank|Artillery|Air guard|Missile|Air force|Navy",
  ).split("|");
const short = () =>
  t(
    "TL SH BB DQ CB XT PB PK HL KQ HQ",
    "CO HQ IN MI EN TK AR AG MS AF NV",
  ).split(" ");
const names = () =>
  t(
    "Di chuyển|Tiến vào|Bắn tại chỗ|Cõng quân|Kết thúc lượt|Rơi trong vùng cấm|Đắp bao cát|Xây công sự|Sửa chữa|Phá địa hình|Khôi phục cầu|Cảnh giới",
    "Move|Advance|Stay|Embark|End turn|Downed|Sandbags|Build fort|Repair|Clear terrain|Restore bridge|Overwatch",
  ).split("|");
const modeName = (b,minimal=false,advanced=false) => advanced ? t("Chiến thuật nâng cao","Advanced tactics") : minimal ? t("Tối giản","Minimal") :
  b ? t("Chiến thuật", "Tactical") : t("Cổ điển", "Classic");
const sides = () => t("Đỏ Xanh", "Red Blue").split(" ");
const coordinate = (p) => "abcdefghijk"[p % 11] + (1 + Math.floor(p / 11));
const paths = {
  network: "M9 2H15V8H9ZM12 8V12M5 16V12H19V16M2 16H8V22H2ZM16 16H22V22H16Z",
  play: "M6 3 21 12 6 21Z",
  book: "M12 6 Q7 2 2 5V20Q7 17 12 20Q17 17 22 20V5Q17 2 12 6V20",
  study: "M2 9 12 4 22 9 12 14ZM6 11V17Q12 22 18 17V11M22 9V17",
  puzzle: "M3 3H10V8A2.5 2.5 0 1 0 15 8V3H21V21H3Z",
  cube: "M2 7 12 2 22 7V17L12 22 2 17ZM2 7 12 12 22 7M12 12V22",
  history: "M3 10A9 9 0 1 1 4 17M3 4V10H9M12 7V13L16 15",
  settings:
    "M3 6H7M11 6H21M3 12H14M18 12H21M3 18H8M12 18H21M7 4H11V8H7ZM14 10H18V14H14ZM8 16H12V20H8Z",
  audio: "M3 9H7L13 4V20L7 15H3ZM16 8Q20 12 16 16M19 5Q25 12 19 19",
  full: "M3 9V3H9M15 3H21V9M3 15V21H9M15 21H21V15",
  arrow: "M4 12H20M14 6L20 12 14 18",
  back: "M20 12H4M10 6 4 12 10 18",
  close: "M5 5L19 19M5 19 19 5",
  pause: "M8 4V20M16 4V20",
  save: "M4 3H17L21 7V21H4ZM8 3V9H16V3M8 21V14H17V21",
  plus: "M3 12H21M12 3V21",
  minus: "M3 12H21",
};
const icon = (k) =>
  `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="${paths[k]}"/></svg>`;
const crest = `<svg viewBox="0 0 60 60" class="crest" fill="none" stroke="currentColor" stroke-width="2"><path d="M6 10 30 4 54 10V34L30 55 6 34ZM10 29 30 45 50 29M10 20 30 36 50 20"/><path fill="currentColor" d="M30 10 33 17 41 17 35 22 37 30 30 25 23 30 25 22 19 17 27 17Z"/></svg>`;
const btn = (text, action, cls = "", key = "") =>
  `<button class="${cls}" onclick="${action}">${key ? icon(key) : ""}${text}</button>`;
const ib = (key, text, action) =>
  key === "full" && handheld ? "" :
    `<button title="${text}" aria-label="${text}" onclick="${action}">${icon(key)}</button>`;
const select = (title, arr, value, act) =>
  `<label class="field"><small>${title}</small><select onchange="${act}">${arr.map((x, i) => `<option value="${i}" ${i === value ? "selected" : ""}>${x}</option>`).join("")}</select></label>`;
const esc = (s) =>
  String(s)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;");
function toast(s) {
  $("#toast").textContent = s;
  clearTimeout(toastId);
  toastId = setTimeout(() => ($("#toast").textContent = ""), 3500);
}
function closeModal() {
  stopFilm();
  dialog.innerHTML = "";
  cmd("pause 0");
}
function modal(title, html, size = "", back = "closeModal()") {
  dialog.innerHTML = `<div class="veil"><div class="card stack ${size}"><div class="split"><h2>${title}</h2>${back ? ib("close", t("Đóng", "Close"), back) : ""}</div>${html}</div></div>`;
}
function wait(text) {
  modal(
    text,
    '<div class="meter"><div style="width:80%"></div></div>',
    "narrow",
    "",
  );
}
function openDB() {
  return new Promise((resolve, reject) => {
    const req = indexedDB.open("delta1076", 1);
    req.onupgradeneeded = () => req.result.createObjectStore("saves");
    req.onerror = reject;
    req.onsuccess = () => {
      db = req.result;
      const tx = db.transaction("saves");
      const cursor = tx.objectStore("saves").openCursor();
      cursor.onsuccess = () => {
        let c = cursor.result;
        if (c) {
          mem[c.key] = c.value;
          c.continue();
        } else resolve();
      };
      cursor.onerror = reject;
    };
  });
}
function store(k, v) {
  mem[k] = v;
  if (!db) {
    toast(t("Chỉ lưu trong phiên này", "Session storage only"));
    return;
  }
  const tx = db.transaction("saves", "readwrite");
  tx.objectStore("saves").put(v, k);
  tx.onabort = () => toast(t("Không ghi được dữ liệu", "Storage unavailable"));
}
let music,
  amb,
  track = "",
  variation = 0;
let speech, spokenAt=-1000;
const playing=new Set(), lastTake=new Map();
function speak(n,k) {
  if(silent || !options.voiceOn || !options.voice || performance.now()-spokenAt<470) return;
  const key=n+"-"+k, old=lastTake.get(key);
  const take=old==null ? Math.floor(Math.random()*3) : (old+1+Math.floor(Math.random()*2))%3;
  lastTake.set(key,take);
  speech?.pause();
  speech=new Audio("voices/"+key+"-"+take+".ogg");
  speech.volume=options.voice;
  spokenAt=performance.now();
  speech.onended=speech.onerror=()=>volume();
  speech.play().then(volume).catch(()=>volume());
}
function volume() {
  silent=options.muted;
  if (speech) speech.volume=silent || !options.voiceOn ? 0 : options.voice;
  for (const a of playing) a.volume=silent || !options.sfxOn ? 0 : options.sfx;
  if (music) music.volume = silent || !options.musicOn ? 0 : options.music * (speech && !speech.paused && options.voiceOn ? .26 : 1);
  if (rainBed) rainBed.volume=silent||!options.sfxOn?0:options.sfx*.42;
  if (nightSounds) nightSounds.volume=silent||!options.sfxOn?0:options.sfx*.34;
  if (amb) amb.volume = silent || !options.sfxOn ? 0 : options.sfx * (speech && !speech.paused && options.voiceOn ? .12 : .37);
}
function musicFor(id) {
  if (!amb) {
    amb = new Audio("audio/ambient.wav");
    amb.loop = true;
  }
  if (id !== track) {
    music?.pause();
    music = new Audio("audio/" + id + ".ogg");
    music.loop = !["victory","defeat","honour","check"].includes(id);
    track = id;
  }
  volume();
  music.play().catch(() => {});
  amb.play().catch(() => {});
}
function sound(k = 11, e = 1) {
  if (silent || !options.sfxOn || !options.sfx) return;
  let a = new Audio("audio/" + k + "-" + e + "-" + (variation++ % 3) + ".wav");
  playing.add(a); a.onended=a.onerror=()=>playing.delete(a);
  a.volume = options.sfx;
  a.play().catch(() => playing.delete(a));
}
document.addEventListener(
  "pointerdown",
  (e) => {
    if (!music || (music.paused && !music.ended)) musicFor(track || "lobby");
    if (e.target.closest("button")) sound();
  },
  true,
);
function apply() {
  document.documentElement.lang = options.en ? "en" : "vi";
  document.body.classList.toggle("muted",options.muted);
  document.body.classList.toggle("contrast", options.contrast);
  if(state) climate(state);
  volume();
  localStorage.setItem("delta.options", JSON.stringify(options));
  if (ready && unity) cmd("options " + JSON.stringify(options));
}
function home() {
  exitRoom();
  dialog.innerHTML = "";
  cmd("home");
}
function menu() {
  pilotExample=null;
  state=null;
  climate(null);
  stopFilm();
  clearTimeout(cueTimer); $("#signal").replaceChildren();speech?.pause();
  exitRoom();
  state = null;
  $("#zones").replaceChildren();
  screenName = "menu";
  labels.innerHTML = "";
  dialog.innerHTML = "";
  turn = -1;
  animating = false;
  if (music) musicFor("lobby");
  const resume = mem.auto && !mem.auto.finished;
  main.innerHTML = `<section class="scene"><div class="mast">${crest}<span>${t("CỜ TƯ LỆNH 3D", "COMMANDER CHESS 3D")}</span></div>
 <div class="tools">${ib("audio", silent ? t("Bật âm thanh", "Unmute") : t("Tắt âm thanh", "Mute"), "prefs.muted=!prefs.muted;apply();menu()")}${ib("settings", t("Cài đặt", "Settings"), "settings()")}${ib("full", t("Toàn màn hình", "Fullscreen"), "fullscreen()")}</div>
 <div class="hero"><h1>LẠC HỒNG</h1>
 <div class="subtitle">${t("CHIẾN THUẬT THEO LƯỢT", "TURN-BASED TACTICS")}</div>
 <nav>${
   !ready
     ? `<div class="split"><span>${t("Đang chuẩn bị", "Preparing")}</span><b id="pct">${progress}%</b></div><div class="meter"><div id="progress" style="width:${progress}%"></div></div>`
     : (resume
         ? btn(
             t("Tiếp tục", "Continue"),
             "launch(mem.auto.data)",
             "primary",
             "play",
           )
         : "") +
       btn(
         t("Chơi mới", "New game") +
           '<span class="tail">' +
           icon("arrow") +
           "</span>",
         "setup()",
         resume ? "" : "primary",
         resume ? "plus" : "play",
       ) +
       (packaged ? "" : btn(t("Chơi qua IP", "Play over IP"), "roomLobby()", "", "network")) +
       btn(t("Huấn luyện", "Training"), "lessons(0)", "", "study") +
       btn(t("Giải thế cờ", "Puzzles"), "lessons(8)", "", "puzzle") +
       btn(t("Phòng trưng bày", "3D gallery"), "showGallery()", "", "cube") +
       btn(
         t("Lịch sử và xem lại", "History & replays"),
         "historyPage()",
         "",
         "history",
       ) +
       btn(t("Luật và video", "Rules & videos"), "academy()", "", "book")
 }
 </nav></div><footer><i></i>${packaged ? t("Chơi ngoại tuyến","Offline play") : t("Nội bộ · LAN / VPN", "Local · LAN / VPN")}<span class="tail"></span>${btn(t("Thông tin", "Credits"), "credits()")}<span>VN · 15B · ${t("Bản thử","Preview")}</span></footer></section>`;
}
function fullscreen() {
  if (document.fullscreenElement) document.exitFullscreen();
  else
    document.documentElement
      .requestFullscreen()
      .catch(() => toast("Fullscreen"));
}
const fresh = () => ({
  version: 3, captureRevision:1, minimal:false, advanced:false, seed:0,
  local: false,
  red: 0,
  blue: 0,
  human: 0,
  level: 1,
  tactics: false,
  moves: [],
  lesson: -1,
  resign: -1,
});
let config = fresh(),
  gallery = { nation: 0, kind: 0 };
const ruleNames=()=>[modeName(false),modeName(true),modeName(false,true),modeName(true,false,true)];
function setRule(i){config.minimal=i===2;config.tactics=i===1 || i===3;config.advanced=i===3;config.version=i===3?5:3;config.seed=0}
function setup() {
  modal(
    t("Chơi mới", "New game"),
    `<div class="row">${btn(t("Đấu với máy", "Play AI"), "config.local=false;setup()", !config.local ? "on" : "") + btn(t("Hai người", "Two players"), "config.local=true;setup()", config.local ? "on" : "")}</div>
 <div class="row">${select(t("Bộ luật", "Rules"), ruleNames(), config.advanced?3:config.minimal?2:+config.tactics, "setRule(+this.value);setup()")}
 ${config.local ? "" : select(t("Độ khó", "Difficulty"), t("Dễ|Thường|Khó", "Easy|Normal|Hard").split("|"), config.level, "config.level=+this.value")}</div>
 <p>${config.advanced ? t("Sương mù · Công sự · Hai vòng ngày, hai vòng đêm. Hạ Tư lệnh để thắng.","Fog of war · Field works · Two day and two night rounds. Defeat the commander to win.") : config.minimal ? t("13 quân mỗi phe · Đội hình cơ giới mới. Chiếu hết hoặc bắt Tư lệnh để thắng.","13 pieces each · New vehicle formation. Win by checkmate or capture.") : config.tactics ? t("Tối đa ba lệnh mỗi lượt. Tư lệnh hết máu là thua.", "Up to three orders per turn. Protect your commander’s health.") : t("Một nước mỗi lượt. Bắt hoặc chiếu hết Tư lệnh để thắng.", "One move per turn. Capture or checkmate the commander.")}</p>
 ${doctrineSetup()}
 <div class="row">${pilotSelect("red",0)+pilotSelect("blue",1)}</div>
 ${config.local ? "" : select(t("Phe của bạn", "Your side"), sides(), config.human, "config.human=+this.value")}
 ${btn(t("Bắt đầu trận", "Start match"), "launch(config)", "primary", "play")}`,
    "match-options",
  );
}
function launch(data, replay = false) {
  if(data.advanced && !data.seed && !replay && !data.moves.length)
    data={...data,version:data.version>=6?data.version:5,seed:1+Math.floor(Math.random()*2147483646)};
  animating = false;
  turn = -1;
  lastFrame = -1;
  wait(t("Đang tải đội hình", "Loading roster"));
  cmd((replay ? "replay " : "new ") + JSON.stringify(data));
}
// Inline handlers on a select see its own HTMLSelectElement.options first.
const prefs=options;
function settings() {
  if (state) cmd("pause 1");
  const ck = (key, title) =>
    `<label class="split">${title}<input type="checkbox" ${options[key] ? "checked" : ""} onchange="prefs.${key}=this.checked;apply()"></label>`;
  const vol = (key, title) =>
    `<label class="split">${title}<input type="range" min="0" max="1" step=".01" value="${options[key]}" oninput="prefs.${key}=+this.value;apply()"></label>`;
  modal(
    t("Cài đặt", "Settings"),
    `<div class="row">${select(t("Ngôn ngữ", "Language"), ["Tiếng Việt", "English"], +prefs.en, "prefs.en=!!+this.value;apply();settings()")}
 ${select(t("Đồ họa", "Graphics"), t("Thấp|Vừa|Cao", "Low|Medium|High").split("|"), prefs.quality, "prefs.quality=+this.value;prefs.resolution=[.7,.85,1][prefs.quality];apply();settings()")}</div>
 <div class="row">${select(t("Độ phân giải","Render scale"),["70%","85%","100%"],[.7,.85,1].indexOf(prefs.resolution),"prefs.resolution=[.7,.85,1][this.value];apply()") + select("FPS",["30","60"],+(prefs.fps===60),"prefs.fps=+this.value?60:30;apply()")}</div>
 ${prefs.quality===2 ? '<span class="hint">'+t("Cao · MSAA 4×, phản sáng bề mặt và bóng mềm khi bật bóng đổ. Nếu máy nóng, chọn Vừa.","High · 4× MSAA, surface highlights and soft shadows when enabled. Switch to Medium if the device gets hot.")+'</span>' : ""}
 ${ck("shadows",t("Bóng đổ","Shadows"))+ck("fx",t("Hiệu ứng hạt","Particles"))+ck("water",t("Mặt nước động","Waves"))}
 ${select(t("Độ nhạy camera", "Camera sensitivity"),["0.5×","1×","1.5×","2×"],prefs.sensitivity*2-1,"prefs.sensitivity=(+this.value+1)/2;apply()")}
 ${select(t("Tốc độ hoạt cảnh", "Animation speed"), ["1×", "2×", "4×"], [1, 2, 4].indexOf(prefs.speed), "prefs.speed=[1,2,4][this.value];apply()")}
 ${ck("grid", t("Hiện lưới", "Show grid")) + ck("cinema", t("Camera cận cảnh", "Cinematic camera")) + ck("shake", t("Rung camera", "Camera shake")) + ck("contrast", t("Tương phản cao", "High contrast"))}
 <hr>${ck("muted",t("Tắt mọi âm thanh","Mute all"))}
 ${[["music",t("Nhạc nền","Music")],["sfx",t("Hiệu ứng","Effects")],["voice",t("Lời thoại","Voices")]].map(([key,title])=>ck(key+"On",title)+vol(key,t("Âm lượng","Volume")+" · "+title)).join("")}
 ${btn(t("Nghe thử thoại","Test voice"),"speak(config.red,2)")}
 ${btn(t("Hoàn tất", "Done"), "doneSettings()", "primary")}`,
    "preferences",
    "doneSettings()",
  );
}
function doneSettings() {
  closeModal();
  if (state) hud();
  else menu();
}
const tutorials = () =>
  t(
    "Đưa Bộ binh đến e5|Dùng Dân quân bắt quân ở f5|Đưa Pháo qua cầu đến f7|Đưa Hải quân đến b6|Pháo vượt d5, bắn tại chỗ vào cửa sông d7|Cho Bộ binh lên Xe tăng ở g4|Chọn Bộ binh trong nhóm và tách tới g5|Xem sát thương rồi đánh e5",
    "Move infantry to e5|Capture f5 with militia|Cross the bridge to f7 with artillery|Move the ship to b6|Fire over d5 and stay to hit the river at d7|Embark infantry at g4|Select the passenger and move to g5|Preview damage and attack e5",
  ).split("|");
function study(i) {
  stopFilm();
  launch({ ...fresh(), lesson: i, local: true, tactics: i === 7 || i>=20 });
}
function manual() {
  stopFilm();
  const rows = t(
    "Đi thẳng theo hàng hoặc cột, bắt cách một điểm.|Bảo vệ Tư lệnh khỏi chiếu và bắt. Phá đồn trước, Tư lệnh ở lại ô này với nguyên HP.|Một điểm ngang hoặc dọc. Chỉ trong Chiến thuật, Bộ binh được lặn xuống biển và bơi thêm một ô khi đi qua nước hoặc vượt sông. Không tăng tầm bắt.|Một điểm theo tám hướng.|Một điểm ngang hoặc dọc. Chở một Pháo binh, Phòng không hoặc Tên lửa.|Tối đa hai điểm ngang dọc, chở một quân nhẹ.|Ba điểm theo tám hướng, bắn vượt quân chắn. Hạ mục tiêu trên đất phải thế chỗ. Trên biển, cửa sông và cầu được bắn tại chỗ.|Một điểm ngang hoặc dọc. Tạo vùng cấm bay bán kính một ô khi đứng riêng.|Hai điểm thẳng hoặc một điểm chéo. Khi độc lập, tạo vùng cấm bay bán kính hai ô.|Tối đa bốn điểm theo tám hướng. Hạ máy bay phải thế chỗ. Với mục tiêu khác, bắn tại chỗ là bay đến thả bom rồi quay về ô cũ. Gặp vùng cấm trên đường bay, máy bay rơi trước khi thả bom.|Bốn ô trên nước. Hạ tàu hoặc chiếm bờ c phải thế chỗ. Được bắn tại chỗ vào quân khác trên biển hoặc vào đất liền trong ba ô.",
    "Slide straight, capture one step.|Blocks check and capture. Destroy HQ first. The commander stays with unchanged HP.|One orthogonal step. Tactical only, infantry can dive into sea cells and swim one extra cell across water or a river. No extra capture range.|One step in eight directions.|One orthogonal step. Carries one heavy unit.|Two straight steps. Carries one light unit.|Three steps in eight directions. Can fire over pieces. Advance on land kills. May stay on sea, river mouth or bridge hits.|One orthogonal step. Projects a one-cell flight exclusion circle when independent.|Two straight steps or one diagonal. Projects a two-cell flight exclusion circle when independent.|Up to four steps in eight directions. Air duels require occupation. Against other units, fire in place flies out, drops a bomb and returns home. Entering a no-fly zone downs the aircraft before release.|Four cells on water. Occupy ship kills and coastal file c. May stay against other sea targets or fire inland up to three cells.",
  ).split("|");
  modal(
    t("Sổ tay luật chơi", "Field manual"),
    btn(t("Sổ tay nâng cao","Advanced manual"),"fieldGuide()","on")+btn(t("Trở lại video","Back to videos"),"academy()","","back")+`<p>${t("Đỏ đi trước. Không được tự đặt Tư lệnh vào thế chiếu hoặc để hai Tư lệnh đối mặt. Quân nặng dùng cầu ở cột f và h. Chọn quân cùng phe để ghép nhóm, chọn hành khách để tách.", "Red opens. Avoid exposing your commander to check or facing the other commander. Heavy units use bridges f and h. Select a friendly carrier to join, or a passenger to split.")}</p><p>${fieldNotes()}</p><div class="help">${rows.map((s, i) => `<section><img loading="lazy" src="academy/unit-${i}.jpg" alt="${kinds()[i]}"><h3>${kinds()[i]}</h3><p>${s}</p><small>HP ${[8,12,5,4,5,9,6,6,6,6,10][i]} · ${t("Sát thương","Damage")} ${[3,0,3,3,3,5,5,4,4,4,5][i]}</small></section>`).join("")}</div>
 <p>${t("Chiến thuật cho ba lệnh khác quân, có máu và che chắn. Sát thương hiển thị trước. Mất Tư lệnh là thua. Hòa nếu lặp trạng thái ba lần hoặc hết nước mà không bị chiếu.", "Tactical mode gives three distinct orders, health and cover. Preview damage on the board. Losing the commander ends the match. Repeating three times or stalemate draws.")}</p>`,
    "wide",
  );
}
function credits() {
  modal(
    t("Thông tin", "Credits"),
    `<h3>Lạc Hồng · Cờ Tư Lệnh 3D</h3><p>${t("Trò chơi dựa trên Cờ Tư Lệnh của Đại tá Nguyễn Quý Hải. Tham khảo luật cộng đồng tại cotulenh.vn.", "Based on Commander Chess by Nguyễn Quý Hải. Community rules reference at cotulenh.vn.")}</p><p>Unity · Blender · OpenAI ImageGen</p><small>${t("Bản thử nghiệm nội bộ", "Local playtest")}</small>`,
    "narrow",
  );
}
function galleryScenes() {
  const scenes=["person","vehicle","air","fall"];
  if(gallery.kind===1) return ["shelter"];
  if(gallery.kind===4) scenes.push("pontoon");
  if(gallery.kind===5) scenes.push("troop");
  if(gallery.kind===9) scenes.push("troop","armor","lift");
  if(gallery.kind===10) scenes.push("troop","armor","wing","wingtank","wingtroop");
  return scenes;
}
let reviewOpened = false;
function openReview() {
  if(!reviewOpened && ready && unity && new URLSearchParams(location.search).get("review")?.match(/^15[ab]$/)){
    reviewOpened=true;pilotLibrary();return;
  }
  const link = new URLSearchParams(location.search);
  if (reviewOpened || !unity || !ready || !["vn","world"].includes(link.get("review"))) return;
  reviewOpened = true;
  const k = Number(link.get("kind"));
  const n=Number(link.get("nation"));
  gallery = {nation: Number.isInteger(n) && n>=0 && n<countries().length ? n : 0, kind: Number.isInteger(k) && k >= 0 && k < 11 ? k : 0};
  const scene = galleryScenes().indexOf(link.get("scene"));
  if (scene >= 0 && gallery.kind !== 1) gallery.preview = scene;
  showGallery();
}
function inspectModel() {
  const human = [0,2,3,4].includes(gallery.kind);
  const framing = {1:"166,21,3.64", 6:"138,27,3.15", 7:"138,26,3.58", 8:"138,31,3.61"};
  cmd("inspect " + (human ? "157,8,1.97" : framing[gallery.kind] || "138,27,2.94"));
}
function showGallery() {
  wait(t("Đang tải mẫu", "Loading model"));
  cmd("gallery " + gallery.nation + "," + gallery.kind);
}
function galleryPage() {
  animating = false;
  screenName = "gallery";
  dialog.innerHTML = "";
  labels.innerHTML = "";
  const hasScenes=true;
  const scenes=galleryScenes();
  const defaultChoice=gallery.kind===1?0:scenes.length>4 ? (gallery.kind===10 ? 7 : scenes.length-1) : gallery.kind===7?2:gallery.kind>=5?1:0;
  const cargoNames={
    pontoon:t("Cõng Pháo binh","Carry Artillery"),
    troop:t("Cõng Bộ binh","Carry Infantry"),
    armor:t("Cõng Xe tăng","Carry Tank"),
    lift:t("Cõng Xe tăng và Bộ binh","Carry Tank and Infantry"),
    wing:t("Cõng Máy bay","Carry Aircraft"),
    wingtank:t("Cõng Máy bay và Xe tăng","Carry Aircraft and Tank"),
    wingtroop:t("Cõng Máy bay và Bộ binh","Carry Aircraft and Infantry")
  };
  if (hasScenes && !galleryScenes()[gallery.preview]) gallery.preview = defaultChoice;
  const preview=gallery.kind===1 ? "<small>"+t("Tư lệnh vào Sở chỉ huy","Commander enters HQ")+"</small>" : hasScenes ? select(t("Hoạt cảnh","Action"),[
    t("Đánh quân người","Against personnel"),gallery.kind===9 ? t("Bắn tại chỗ · Thả bom","Fire in place · Bomb run") : t("Đánh phương tiện","Against vehicle"),
    t("Đánh máy bay","Against aircraft"),t("Khi bị hạ","Defeat"),...scenes.slice(4).map(key=>cargoNames[key])
  ],gallery.preview,"gallery.preview=+this.value") : "";
  main.innerHTML = `<section class="panel studio stack"><small>${countries()[gallery.nation].toUpperCase()+"　·　"}${String(gallery.kind+1).padStart(2,"0")} / 11</small><h2>${t("Trưng bày", "Gallery")}</h2>
 ${select(t("Quốc gia", "Nation"), countries(), gallery.nation, "gallery.nation=+this.value;delete gallery.preview;showGallery()") + select(t("Loại quân", "Unit"), kinds(), gallery.kind, "gallery.kind=+this.value;delete gallery.preview;showGallery()")}
 <div class="row">${btn("←", "delete gallery.preview;gallery.kind=(gallery.kind+10)%11;showGallery()") + btn("→", "delete gallery.preview;gallery.kind=(gallery.kind+1)%11;showGallery()")}</div><p>${t("Kéo để xoay và nghiêng. Cuộn để thu phóng.", "Drag to rotate and tilt. Scroll to zoom.")}</p>
 <div class="row">${btn("★ "+t("Anh hùng","Hero"),"this.classList.toggle('on');cmd('hero '+Number(this.classList.contains('on')))")+btn(t("Thoại","Voice"),"speak(gallery.nation,gallery.kind)")}</div>
 <div class="row">${btn(t("Cận cảnh", "Close-up"), "inspectModel()") + btn(t("Đặt lại", "Reset"),"showGallery()")}</div>${[0,2,3,4].includes(gallery.kind) ?
 `<div class="row">${btn(t("Đứng nghỉ","Idle"),"cmd('idle')") + btn(t("Đi bộ","Walk"),"cmd('walk')")}</div>
 <div class="row">${btn(t("Chân dung","Portrait"),"cmd('inspect 169,3,.82')") + btn(t("Bàn tay","Hands"),"cmd('hands')")}</div>
 <div class="row">${btn(t("Nhận lệnh","Acknowledge"),"cmd('signal')") + btn(t("Biểu cảm","Expression"),"cmd('signal');cmd('zoom -3.65')")}</div>` : gallery.kind===9 ? btn(t("Bay một vòng","Fly a circuit"),"cmd('fly')") : ""}${preview}${btn(t("Xem hoạt cảnh", "Preview action"), hasScenes ? "cmd('demo '+galleryScenes()[gallery.preview])" : "cmd('demo')", "primary", "play")}${btn(t("Quay lại", "Back"), "home()", "", "back")}</section>`;
}
function archive(data, finished = false) {
  if (pilotExample || data.lesson >= 0 || (room && !finished)) return;
  let item = {
    data,
    finished,
    date: new Date().toLocaleString(options.en ? "en-US" : "vi-VN"),
  };
  if (!room) store("auto", item);
  if (finished) store("history", [item, ...(mem.history || [])].slice(0, 20));
}
const fileTitle = (o) =>
  `${countries()[o.data.red]} · ${countries()[o.data.blue]}<br><span class="hint">${o.date} · ${modeName(o.data.tactics,o.data.minimal,o.data.advanced)} · ${o.data.moves.length} ${t("lệnh", "orders")}</span>`;
function historyPage(save = false) {
  let list = [
    ...["auto", "1", "2", "3"].map((k) => mem[k]),
    ...(save ? [] : mem.history || []),
  ];
  modal(
    t("Lưu và xem lại", "Saves & replays"),
    list
      .map((o, i) => {
        let title =
          i === 0
            ? t("Tự động", "Auto")
            : i < 4
              ? t("Ô ", "Slot ") + i
              : t("Ván ", "Match ") + (i - 3);
        let key =
          i === 0
            ? "mem.auto"
            : i < 4
              ? "mem[" + i + "]"
              : "mem.history[" + (i - 4) + "]";
        return `<div class="split"><div><small>${title}</small><br>${o ? fileTitle(o) : t("Trống", "Empty")}</div><div class="controls2">
   ${save && i > 0 ? btn(t("Lưu", "Save"), "manualSave(" + i + ")") : o ? (!o.finished ? btn(t("Mở", "Open"), "launch(" + key + ".data)") : "") + (o.finished||o.data.version<4 ? ib("history", t("Xem lại", "Replay"), "launch(" + key + ".data,true)") : "") + ib("save", t("Xuất", "Export"), "exportSave(" + key + ".data)") : ""}
   </div></div>`;
      })
      .join("") +
      (save
        ? ""
        : `<hr><label class="field">${t("Nhập ván đã lưu", "Import saved match")}<input type="file" accept=".json" onchange="importSave(this.files[0])"></label>`),
    "wide",
  );
}
function manualSave(i) {
  if (mem[i] && !confirm(t("Ghi đè ván đã lưu?", "Replace saved game?")))
    return;
  store(String(i), {
    data: info.data,
    date: new Date().toLocaleString(),
    finished: false,
  });
  closeModal();
  toast(t("Đã lưu", "Saved"));
}
function exportSave(data) {
  if (packaged && window.LocalSave) return window.LocalSave.save(JSON.stringify(data));
  let a = document.createElement("a");
  a.href = URL.createObjectURL(
    new Blob([JSON.stringify(data)], { type: "application/json" }),
  );
  a.download = "delta-" + Date.now() + ".json";
  a.click();
  setTimeout(() => URL.revokeObjectURL(a.href), 1000);
}
async function importSave(file) {
  try {
    if (!file || file.size > 650000) throw 0;
    let d = JSON.parse(await file.text());
    if (
      ![1,2,3,4,5,6,7].includes(d.version) ||
      d.lesson !== -1 ||
      !Array.isArray(d.moves) ||
      d.moves.length > 4000 ||
      ![d.red, d.blue, d.human, d.level, d.resign].every(Number.isInteger)
    )
      throw 0;
    launch(d);
  } catch (e) {
    toast(t("File không hợp lệ", "Invalid file"));
  }
}
function pauseGame() {
  if (room) return roomMenu();
  cmd("pause 1");
  modal(
    t("Tạm dừng", "Paused"),
    btn(t("Tiếp tục", "Resume"), "closeModal()", "primary", "play") +
      (screenName === "board" && info.data.lesson < 0 && !info.ai && !animating
        ? btn(t("Lưu ván", "Save match"), "historyPage(true)", "", "save") +
          btn(t("Đầu hàng", "Resign"), "resign()", "danger")
        : "") +
      btn(t("Cài đặt", "Settings"), "settings()", "", "settings") +
      btn(t("Về menu", "Main menu"), "home()", "", "back"),
    "narrow",
  );
}
function resign() {
  modal(
    t("Đầu hàng?", "Resign?"),
    btn(t("Xác nhận", "Confirm"), "closeModal();cmd('resign')", "danger"),
    "narrow",
    "pauseGame()",
  );
}
function outcome() {
  const online = !!room;
  let d = info.data,
    l = d.lesson;
  if (l >= 0) {
    const won=state.result===1;
    if(won) store("done", [...new Set([...(mem.done || []), l])]);
    const list=course(l),next=list[list.indexOf(l)+1];
    const report=l<20?"":l<28?fieldCards()[l-20][2]:tips()[l-28];
    modal(
      won?t("Hoàn thành", "Completed"):t("Đã hết lượt","Turn over"),
      (report?"<p>"+report+"</p>":"")+
      (won && next!==undefined
        ? btn(t("Tiếp theo", "Next"), "study(" + next + ")", "primary")
        : "") +
        btn(t("Làm lại", "Retry"), "study(" + l + ")",won?"":"primary") +
        btn(t("Menu", "Menu"), "home()"),
      "narrow",
      "",
    );
  } else {
    archive(d, true);
    if (online) exitRoom(true);
    const winner =
      state.result === 3
        ? t("Hòa", "Draw")
        : sides()[state.result - 1] + t(" chiến thắng", " wins");
    modal(
      winner,
      `<p>${d.resign >= 0 ? t("Đầu hàng", "Resignation") : state.result === 3 ? t("Lặp thế hoặc không còn nước đi", "Repetition or stalemate") : state.check ? t("Chiếu hết", "Checkmate") : t("Tư lệnh bị loại", "Commander lost")} · ${d.moves.length} ${t("lệnh", "orders")}</p>` +
        (online ? btn(t("Phòng mới", "New room"), "invitePending=true;home()", "primary") :
          btn(t("Chơi lại", "Rematch"), "launch({...info.data,moves:[],resign:-1,seed:0})", "primary")) +
        btn(t("Xem lại", "Replay"), "launch(info.data,true)") +
        btn(t("Về menu", "Menu"), "home()"),
      "narrow",
      "",
    );
  }
  sound(11, 4);
}
function target(cell) {
  const targs = info.moves
    .map((m, i) => ({ ...m, i }))
    .filter((m) => m.to === cell && available(m));
  if (!targs.length || animating || dialog.firstChild || !myTurn() || info.ai) return;
  $("#orders")?.remove();
  if (targs.length===1 && targs[0].op!==3 && !working) return cmd("play "+targs[0].i);
  const b = state.units[state.board[cell]],
    name = b.id ? kinds()[b.k] : "";
  let text = targs
    .map(({ op, i }) => {
      let n = names()[op];
      if (op===2 && state.units[info.sel]?.k===9)
        n += t(" · Thả bom rồi quay về", " · Bomb and return");
      if(op>=6) n=workLabel(op,cell,i);
      if (op === 1 && state.tactical && info.damage[i] < b.hp)
        n = t("Tấn công", "Attack");
      if (op<6 && info.damage[i] && state.tactical)
        n +=
          " · −" + info.damage[i] + " HP → " + (b.hp - info.damage[i]) + " HP";
      if (info.loss[i]) n += t(" · Mất quân", " · Lose unit");
      return btn(
        n,
        "closeModal();cmd('play " + i + "')",
        info.loss[i] ? "danger" : "primary",
      );
    })
    .join("");
  if(working) {
    const detail=areaName(state.tiles[cell])+(state.durability[cell]?" · "+state.durability[cell]+" HP":"");
    main.insertAdjacentHTML("beforeend",'<section id="orders" class="controls works"><b>'+coordinate(cell)+' · '+detail+'</b>'+text+ib("close",t("Hủy","Cancel"),"this.parentNode.remove()")+"</section>");
    return;
  }
  if(!targs.some(m=>m.op===3)){
    main.insertAdjacentHTML("beforeend",'<section id="orders" class="controls"><b>'+coordinate(cell)+'</b>'+text+ib("close",t("Hủy","Cancel"),"this.parentNode.remove()")+"</section>");
    return;
  }
  modal((name || (handheld ? t("Đến","To") : "")) + " " + coordinate(cell), text, "narrow");
}
function hint() {
  if (!info.sourceId) return toast(t("Không còn gợi ý cho thế này. Thử làm lại.","No hint remains for this position. Try resetting."));
  toast(
    (info.data.lesson>=20?names()[info.goalOrder]+" · ":"")+
    kinds()[state.units[info.sourceId].k] +
      " · " +
      coordinate(info.source) +
      " → " +
      coordinate(info.goal),
  );
}
let inspectId = 0;
function selectPiece(id, chosen=false) {
  skillMode=0;working=false;watchPreview=false;flightEnd=-1;
  const u = state.units[id];
  if(animating || !u?.hp) return;
  if(!chosen && !u.carrier && screenName==="board" && myTurn() && !info.ai && u.side===state.side){
    const group=state.units.filter(a=>a.hp>0&&(a.id===id||a.carrier===id));
    if(group.length>1){
      modal(t("Chọn quân di chuyển","Choose unit"),group.map(a=>btn(kinds()[a.k]+(a.id===id?t(" · Cả nhóm"," · Group"):""),"closeModal();selectPiece("+a.id+",true)")).join(""),"narrow");
      return;
    }
  }
  if(u.side===state.side && info.sel!==id && !info.ai && myTurn() && screenName==="board" && !(Math.floor(state.used / 2 ** id) % 2)) speak(u.side?info.data.blue:info.data.red,u.k);
  if (screenName === "replay" || info.ai || !myTurn() ||
      u.side !== state.side || Math.floor(state.used / 2 ** id) % 2) {
    inspectId = inspectId === id ? 0 : id;
    hud();
  } else {
    inspectId = 0;
    cmd("select " + id);
  }
}
function mark() {
  labels.innerHTML = "";
  if (!state || animating) return;
  const cells = new Set(info.moves.filter(available).map((m) => m.to));
  for (let p = 0; p < 132; p++) {
    const u = state.units[state.board[p]],
      hit = cells.has(p),
      x = p % 11,
      y = Math.min(Math.floor(p / 11), 11 - Math.floor(p / 11)),
      cover = state.advanced ? [0,1,0,2,1,2,0,0,2,0,0,0,0,0][state.tiles[p]] :
        y === 4 && (x === 4 || x === 8)
          ? 2
          : (y === 5 && x === 6) || (y === 3 && x === 3)
            ? 1
            : 0;
    if(state.frontier && state.ghosts?.[p] && !hit && !u.id){
      const kind=state.ghosts[p]-1;
      labels.insertAdjacentHTML("beforeend",'<span data-p="'+p+'" class="memory" title="'+kinds()[kind]+'"><img alt="'+kinds()[kind]+'" src="academy/unit-'+kind+'.jpg">?</span>');
      continue;
    }
    if (!u.id && !hit) {
      if (state.tactical && cover)
        labels.insertAdjacentHTML(
          "beforeend",
          `<span data-p="${p}" class="dot">▥${cover}</span>`,
        );
      continue;
    }
    const riders = u.id ? state.units.filter(a=>a.hp>0 && a.carrier===u.id) : [];
    const carry = riders.length;
    const chosen = u.id && (inspectId ? u.id === inspectId :
      info.sel && state.units[info.sel].pos === p);
    let text = u.id
      ? (chosen ? '<span class="unit-name">'+kinds()[state.units[inspectId || info.sel].k]+"</span>" : "") +
        (carry ? '<span class="riders">+'+carry+'</span>' : "") +
        (state.tactical
          ? `<sub>${u.hp}</sub><i class="hp" style="width:${(u.hp / (u.capacity || [8, 10, 5, 4, 5, 9, 6, 6, 6, 6, 10][u.k])) * 100}%"></i>`
          : "")
      : "＋";
    const index=info.moves.findIndex(m=>m.to===p&&available(m)), hazard=hit&&info.loss[index];
    if(hit && skillMode){
      const regular=info.moves.findIndex(m=>!m.skill && m.op===info.moves[index].op && m.to===p);
      const from=regular>=0?info.damage[regular]:state.durability[p];
      const attack=info.moves[index].op===2;
      const delta=attack?" −"+info.damage[index]+" HP":info.moves[index].op>=6?" "+from+"→"+info.damage[index]:"";
      text+='<span class="pilot-target">✦'+delta+'</span>';
    }
    if(hit && working) text='<span class="toolmark">◆</span>';
    if(hit && !working && info.sel && state.units[info.sel].k===9 && flightRisk(p) && !hazard)
       text+='<span class="unknown">?</span>';
    if(u.watching) text+='<span class="watch-badge">◎</span>';
    if(hit && !working && info.returnDamage?.[index]) text+='<span class="response">◎ −'+info.returnDamage[index]+'</span>';
    if(concealed(u,state)) text+='<span class="canopy">♣</span>';
    if(u.hero) text+='<span class="medal '+(u.checking?"active":"")+'">★</span>';
    if(hazard) text+='<span class="risk">×</span>';
    if(hit && !skillMode && !working && state.tactical && info.damage[index]) text+='<span class="loss">−'+info.damage[index]+' → '+(u.hp-info.damage[index])+'</span>';
    let title =
      (hazard?t("Mất quân · ","Unit lost · "):"")+(u.hero?t("Anh hùng · ","Hero · "):"")+
      (u.id ? kinds()[u.k] + " " : "") +
      coordinate(p) +
      (carry ? " · "+riders.map(a=>kinds()[a.k]).join(" + ") : "") +
      (state.tactical && cover ? " ▥" + cover : "");
    labels.insertAdjacentHTML(
      "beforeend",
      `<button data-p="${p}" aria-label="${title}" class="${u.id ? "piece" : ""} ${hit && u.id ? (u.side === state.side ? "join" : "hit") : u.id ? (u.side ? "blue" : "red") : "dot"} ${chosen ? "on" : ""} ${u.id && Math.floor(state.used / 2 ** u.id) % 2 ? "mute" : ""}" title="${title}" onclick="${hit ? "target(" + p + ")" : "selectPiece(" + u.id + ")"}">${text}</button>`,
    );
  }
  if (options.grid || info.sel || info.data.lesson >= 0) {
    for (let x=0;x<11;x++) {
      labels.insertAdjacentHTML("beforeend",'<span class="axis" data-axis="'+(121+x)+'" data-inner="'+(110+x)+'">'+"abcdefghijk"[x]+"</span>");
    }
    for(let y=0;y<12;y++) {
      labels.insertAdjacentHTML("beforeend",'<span class="axis" data-axis="'+(11*y)+'" data-inner="'+(11*y+1)+'">'+(y+1)+"</span>");
    }
  }
  if(state.monsoon) monsoonLabels();
  preview = [...labels.children];
  project(points);
}
window.project = (arr) => {
  if (!arr.length) return;
  points = Array.from(arr);
  projectMist();
  projectZones();
  projectOrders();
  for (const el of preview) {
    if (el.dataset.axis !== undefined) {
      const p=2*Number(el.dataset.axis),q=2*Number(el.dataset.inner);
      el.style.left=(100*points[p]+58*(points[p]-points[q]))+"%";
      el.style.top=(100*points[p+1]+58*(points[p+1]-points[q+1]))+"%";
      continue;
    }
    let p = +el.dataset.p * 2;
    el.style.left = points[p] * 100 + "%";
    el.style.top = (points[p + 1] * 100 + (el.classList.contains("dot") ? 0 : 1.23)) + "%";
  }
};
function hud() {
  const d = info.data,
    l = d.lesson,
    r = screenName === "replay",
    s = state,
    a = s.units[inspectId || info.sel],
    side = sides()[s.side],
    klass = s.side ? "blue" : "red";
  const lesson = objective(l);
  const cluster = a.id
    ? s.units.filter(
        (u) =>
          u.hp > 0 && (u.id === s.board[a.pos] || u.carrier === s.board[a.pos]),
      )
    : [];
  main.innerHTML = `<header class="bar"><div class="controls2">${ib("pause", t("Tạm dừng", "Pause"), "pauseGame()")}　<b>${r ? t("Xem lại", "Replay") : modeName(s.tactical,s.minimal,s.advanced)}</b></div>
 <div><small>${t("Lượt", "Turn")} ${s.turn}</small>　<b class="${klass}"><i class="flag"></i>${side} · ${countries()[s.side ? d.blue : d.red]}</b>　${s.check ? t("CHIẾU", "CHECK") : info.ai ? t("Máy đang tính…", "Thinking…") : s.tactical ? 3 - s.steps + t(" lệnh", " orders") : ""}</div>
 <div>${s.tactical && !r && s.steps && !info.ai && myTurn() ? btn(t("Kết thúc lượt", "End turn"), "cmd('end')", "primary") : ""} ${ib("settings", t("Cài đặt", "Settings"), "settings()")} ${ib("full", t("Toàn màn hình", "Fullscreen"), "fullscreen()")}</div></header>
 <section class="panel left stack"><small>${l >= 0 ? t("Mục tiêu", "Objective") : t("Thông tin", "Overview")}</small>
 ${room ? roomBadge() : ""}
 ${pilotHud(s,r)}
 ${s.advanced?forecastCard(s,a):""}
 ${s.frontier?frontierControls(s,a,r):""}
 ${lesson ? `<h3>${lesson}</h3><div class="row">${btn(t("Gợi ý", "Hint"), "hint()") + btn(t("Làm lại", "Reset"), "study(" + l + ")")}</div>` : ""}
 ${
   a.id
     ? `<h3>${a.hero?"★ "+t("Anh hùng","Hero")+" · ":""}${kinds()[a.k]} · ${coordinate(a.pos)}</h3><p>${inspectId ? sides()[a.side] : info.moves.length+" "+t("lệnh hợp lệ", "legal orders")}${s.tactical ? " · " + a.hp + " HP" : ""}</p>
 ${cluster.length > 1 ? cluster.map((u) => btn(kinds()[u.k], "selectPiece(" + u.id + ",true)", a.id === u.id ? "on" : "")).join("") : ""}
 <div class="hint">${inspectId ? "" : t("Chạm điểm sáng để đi. × là mất quân.", "Tap a lit cell to play. × means unit lost.")}</div>`
     : `<p>${r ? t("Dùng mũi tên để xem từng lệnh.", "Use arrows to step through orders.") : t("Chọn quân trên bản đồ để xem nước đi.", "Choose a unit to see its moves.")}</p>`
 }
 <hr><span class="hint">${handheld ? t("Kéo để xoay. Dùng hai ngón để dịch và thu phóng.", "Drag to orbit. Use two fingers to pan and zoom.") : t("Kéo để xoay · WASD / phím mũi tên / kéo chuột phải để dịch · Cuộn để zoom", "Drag to orbit · WASD / arrows / right-drag to pan · Scroll to zoom")}</span></section>
 ${
   l < 0 && (!s.advanced || (r && !s.perspective))
     ? `<section class="panel right"><small>${t("Nhật ký", "Orders")}</small><hr><div class="history">${
         d.moves
           .slice(0, info.frame)
           .map(
             (m, i) =>
               `<div>${i + 1}　${m.skill?"✦ ":""}${m.id ? kinds()[s.units[m.id].k] + " " + (["→", "×", "⊙", "+","—","↘ ×"][m.op]||names()[m.op]) + " " + coordinate(m.to) : "—"}${info.checks.includes(i+1)?t(" · Chiếu"," · Check"):""}</div>`,
           )
           .reverse()
           .join("") || "—"
       }</div></section>`
     : ""
 }
 <div class="controls">${r ? btn("◀", "cmd('seek " + (info.frame - 1) + "')") + `<span>${info.frame} / ${d.moves.length}</span>` + btn("▶", "cmd('seek " + (info.frame + 1) + "')") : ""}
 ${ib("minus", t("Thu nhỏ", "Zoom out"), "cmd('zoom 2')") + ib("plus", t("Phóng to", "Zoom in"), "cmd('zoom -2')") + btn(t("Toàn cảnh", "Reset view"), "cmd('reset')") + btn(t("Lưới", "Grid"), "options.grid=!options.grid;apply();mark()") + btn(t("Menu", "Menu"), "pauseGame()")}</div>`;
  mark();
}
window.delta = (msg) => {
  switch (msg.type) {
    case "ready":
      if(!ready && dialog.querySelector(".preferences")){ ready=true; setTimeout(apply,0);break; }
      ready = true; setTimeout(() => {apply();openReview()}, 0);
      menu();
      if(returnToPilot){returnToPilot=false;pilotLibrary();}
      if (invitePending) { invitePending=false; roomLobby(); }
      break;
    case "gallery":
      galleryPage();
      break;
    case "doctrine": rallyCue(msg.reason);break;
    case "sound":
      sound(msg.k, msg.eventId);
      break;
    case "error":
      closeModal();
      toast(t("Không thể tải dữ liệu · ", "Data error · ") + msg.reason);
      break;
    case "pick": selectPiece(+msg.reason); break;
    case "target":
      target(+msg.reason);
      break;
    case "save":
      archive(msg.data);
      break;
    case "animate":
      $("#zones").replaceChildren();
      animating = true;
      labels.innerHTML = "";
      preview = [];
      dialog.innerHTML = "";
      main.innerHTML =
        '<div class="controls">' +
        btn(t("Bỏ qua", "Skip"), "cmd('skip')") +
        "</div>";
      break;
    case "retry":
      toast(t("Chưa đúng mục tiêu. Hãy thử lại.", "Try another move."));
      break;
    case "board":
    case "replay":
      skillMode=0;working=false;watchPreview=false;flightEnd=-1;
      const previousTurn=turn;
      animating = false;
      screenName = msg.type;
      inspectId = 0;
      info = msg;
      state = info.state;
      dialog.innerHTML = "";
      scoreFrame();
      if (handheld && turn === -1 && innerWidth/innerHeight>1.72)
        setTimeout(()=>cmd("zoom -1.45"),0);
      if (turn !== state.turn) {
        sound(11, state.check ? 0 : 2);
        turn = state.turn;
      }
      hud();
      if(pilotExample) {advanceExample();break;}
      climate(state);
      if (state.result && screenName === "board") outcome();
      else if(screenName==="board" && !room && state.advanced && info.data.local && info.data.lesson<0 && previousTurn!==turn) handover();
  }
};
function boardGesture(from,to,ratio=1) {
  cmd("gesture "+[from.x/innerWidth,from.y/innerHeight,to.x/innerWidth,to.y/innerHeight,ratio].join(","));
}
{
  const keys=new Set(), directions={
    KeyW:[0,1],ArrowUp:[0,1],KeyS:[0,-1],ArrowDown:[0,-1],
    KeyA:[-1,0],ArrowLeft:[-1,0],KeyD:[1,0],ArrowRight:[1,0]
  };
  const enabled=()=>state && (screenName==="board" || screenName==="replay") &&
    !animating && !dialog.firstChild && !document.hidden &&
    !document.activeElement?.matches("input,textarea,select,[contenteditable=true]");
  let frame=0,last;
  function slide(now) {
    frame=0;
    if (!enabled()) keys.clear();
    if (!keys.size) return;
    let x=0,y=0;
    for(const k of keys){x+=directions[k][0];y+=directions[k][1];}
    const step=Math.max(0,Math.min(80,now-last))*.001/Math.max(1,Math.hypot(x,y));
    last=now;
    if(x||y)cmd("pan "+x*step+","+y*step);
    frame=requestAnimationFrame(slide);
  }
  window.addEventListener("keydown",e=>{
    if(!Object.hasOwn(directions,e.code) || e.altKey || e.ctrlKey || e.metaKey || !enabled())return;
    e.preventDefault();
    if(e.repeat)return;
    keys.add(e.code);
    if(!frame){last=performance.now()-16;slide(performance.now());}
  },true);
  window.addEventListener("keyup",e=>keys.delete(e.code),true);
  window.addEventListener("blur",()=>keys.clear());
  document.addEventListener("visibilitychange",()=>keys.clear());
}
canvas.onpointerdown = (e) => {
  rotating = {
    x: e.clientX,
    y: e.clientY,
    dist: 0,
    pan: e.button === 2 || e.shiftKey,
  };
  canvas.setPointerCapture(e.pointerId);
};
canvas.onpointermove = (e) => {
  if (!rotating) return;
  let x = e.clientX - rotating.x,
    y = e.clientY - rotating.y;
  rotating.dist += Math.abs(x) + Math.abs(y);
  rotating.x = e.clientX;
  rotating.y = e.clientY;
  if (rotating.dist > 4)
    if(rotating.pan) boardGesture({x:rotating.x-x,y:rotating.y-y},rotating);
    else cmd("drag " + x * 0.25 + "," + -y * 0.25);
};
canvas.onpointerup = (e) => {
  if (rotating && rotating.dist <= 4 && !rotating.pan)
    if(!pilotExample)cmd("pick " + e.clientX / innerWidth + "," + (1 - e.clientY / innerHeight));
  rotating = null;
};
canvas.oncontextmenu = (e) => e.preventDefault();
canvas.onwheel = (e) => {
  e.preventDefault();
  cmd("zoom " + Math.sign(e.deltaY));
};
document.onkeydown = (e) => {
  if(e.key==="Escape" && pilotExample){if(!animating)endExample();return;}
  if (e.key === "Escape") {
    if (dialog.innerHTML) {
      if (joining) return;
      if (room && !room.started) cancelRoom();
      else if (!animating && !state?.result) closeModal();
    } else if (screenName === "gallery" && animating) cmd("skip");
    else if (screenName === "gallery") home();
    else if (state && !animating) pauseGame();
  }
  if (e.key === " " && animating) cmd("skip");
};
function fail(err) {
  console.error(err);
  modal(
    t("Không thể khởi động", "Unable to start"),
    `<p>${esc(err)}</p>` + btn(t("Thử lại", "Retry"), "location.reload()"),
    "narrow",
    "",
  );
}
async function boot() {
  menu();
  apply();
  try {
    await openDB();
  } catch (e) {
    toast(t("Không mở được bộ nhớ", "Storage unavailable"));
  }
  let js = document.createElement("script");
  js.src = "Build/Build.loader.js";
  js.onerror = () => fail("Build.loader.js");
  js.onload = async () => {
    try {
      unity = await createUnityInstance(
        canvas,
        {
          dataUrl: "Build/Build.data" + (packaged ? "" : ".gz"),
          frameworkUrl: "Build/Build.framework.js" + (packaged ? "" : ".gz"),
          codeUrl: "Build/Build.wasm" + (packaged ? "" : ".gz"),
          companyName: "Delta",
          productName: "Lac Hong",
          productVersion: "0.1", autoSyncPersistentDataPath: true,
          devicePixelRatio: Math.min(devicePixelRatio, handheld ? Math.max(1,Math.min(1.65,1280/innerWidth)) : 1.5),
        },
        (n) => {
          progress = Math.round(n * 100);
          if ($("#pct")) {
            $("#pct").textContent = progress + "%";
            $("#progress").style.width = progress + "%";
          }
        },
      );
      apply();
      openReview();
    } catch (e) {
      fail(e);
    }
  };
  document.body.append(js);
}
boot();
