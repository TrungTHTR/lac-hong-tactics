const { chromium } = require("playwright"),
  fs = require("fs");
(async () => {
  const channel = process.argv[2] || "chrome",
    world = process.argv.includes("--world"),
    prefix = (world ? "QA/tmp/" : "QA/") + channel;
  const browser = await chromium.launch({
    channel,
    headless: true,
    args: [
      "--enable-webgl",
      "--enable-unsafe-swiftshader",
      "--disable-background-timer-throttling",
      "--autoplay-policy=no-user-gesture-required",
    ],
  });
  const p = await browser.newPage({
    viewport: { width: 1440, height: 900 },
    deviceScaleFactor: 1,
  });
  let errors = [],
    log = [],
    requests = [];
  p.on("pageerror", (e) => errors.push(e.message));
  p.on("console", (m) => {
    let s = m.text();
    log.push(s);
    if (m.type() === "error" || /Exception|undefined symbol/i.test(s))
      errors.push(s);
    fs.writeFileSync(prefix + ".log", log.join("\n"));
  });
  p.on("response", (r) => {
    requests.push([r.status(), r.url(), r.headers()["content-length"]]);
    if (r.status() >= 400) errors.push(r.url());
  });
  const snap = async (name) => {
    await p.waitForTimeout(800);
    await p.screenshot({ path: prefix + "-" + name + ".png" });
  };
  const click = (s) =>
    p.getByRole("button", { name: s, exact: true }).click({ timeout: 14000 });
  const wait = (s) => p.waitForFunction(s, null, { timeout: 90000 });
  const go = async (command) => p.evaluate((c) => cmd(c), command);
  let measurements = {}, timings = {}, started = Date.now();
  try {
    await p.goto("http://127.0.0.1:8765/", { waitUntil: "domcontentloaded" });
    await wait("ready && unity!=null");
    timings.menu = Date.now()-started; await snap("menu");
    await click("Chơi mới");
    if(world){
      await p.locator("select").nth(2).selectOption("6");
      await p.locator("select").nth(3).selectOption("9");
    }
    await snap("setup");
    await click("Bắt đầu trận");
    await wait(
      "state && !info.ai && state.units.filter(u=>u.hp>0).length===38",
    );
    if(world)await wait("info.data.red===6 && info.data.blue===9");
    timings.board = Date.now()-started; await snap("start");
    await p.locator('[data-p="50"]').click();
    await wait("info.sel>0");
    await snap("selected");
    await p.locator('[data-p="61"]').click();
    if(await p.locator("#dialog .card").count()) throw Error("Unexpected move prompt");
    await wait("state.turn>=3 && !info.ai && !animating");
    await snap("after");
    await p.setViewportSize({width:1920, height:1080}); await p.waitForTimeout(1200);
    measurements = await p.evaluate(async () => {
      let sam = [],
        time = performance.now(),
        a = time;
      while (performance.now() - a < 4000) {
        await new Promise(requestAnimationFrame);
        let now = performance.now();
        sam.push(now - time);
        time = now;
      }
      return {
        resolution:[canvas.width,canvas.height],
        gpu:canvas.getContext("webgl2").getExtension("WEBGL_debug_renderer_info") ? canvas.getContext("webgl2").getParameter(0x9246) : "Unknown",
        fps: (1000 * sam.length) / (time - a),
        p95: sam.sort((a, b) => a - b)[Math.floor(sam.length * 0.95)],
        heap: performance.memory?.usedJSHeapSize,
        metrics: unity.GetMetricsInfo?.(),
        state: state.turn,
      };
    });
    measurements.timings = timings; await click("Menu");
    await click("Lưu ván");
    await p.getByRole("button", { name: "Lưu", exact: true }).first().click();
    await p.reload({ waitUntil: "domcontentloaded" });
    await wait("ready && unity!=null && mem.auto && mem[1]");
    await click("Tiếp tục");
    await wait("state && state.turn===3");
    measurements.timings = timings; await click("Menu");
    await click("Đầu hàng");
    await click("Xác nhận");
    await wait("state.result===2");
    await snap("result");
    await click("Xem lại");
    await wait('screenName==="replay"');
    await click("▶");
    await wait("info.frame===1");
    await go("home");
    await wait("!state");
    await click("Phòng trưng bày");
    await wait('screenName==="gallery"');
    await snap("gallery");
    await click("Quay lại");
    await click("Huấn luyện");
    await p.locator(".levels button").first().click();
    await wait("info.data.lesson===0 && state");
    await p.locator('[data-p="37"]').click();
    await wait("info.sel>0");
    await p.locator('[data-p="48"]').click();
    if(await p.locator("#dialog .card").count()) throw Error("Unexpected move prompt");
    await wait("state.result===1");
    measurements.timings = timings; await p.locator("#dialog").getByRole("button",{name:"Menu",exact:true}).click();
    await click("Chơi mới");
    await click("Hai người");
    await p.locator("select").nth(0).selectOption("1");
    if(world)await p.locator("select").nth(1).selectOption("7");
    await p.locator("select").nth(2).selectOption("1");
    await click("Bắt đầu trận");
    await wait("state && state.tactical && info.data.blue===1");
    await snap("tactical");
    await p.locator('[data-p="50"]').click();
    await wait("info.sel>0");
    await p.locator('[data-p="61"]').click();
    if(await p.locator("#dialog .card").count()) throw Error("Unexpected move prompt");
    await wait("state.steps===1 && !animating");
    await click("Kết thúc lượt");
    await wait("state.side===1");
    console.log(channel, "flows OK", measurements);
  } catch (e) {
    errors.push(e.message);
    await snap("failure");
  } finally {
    fs.writeFileSync(
      (world ? "QA/world/"+channel : prefix) + ".json",
      JSON.stringify({ measurements, errors, requests }, null, 1),
    );
    console.log(errors.slice(0, 6));
    await browser.close();
    if (errors.length) process.exitCode = 1;
  }
})().catch((e) => {
  console.error(e);
  process.exit(1);
});


