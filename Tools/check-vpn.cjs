// Run against StartVPN before signing in. Never follow or log the authentication redirect.
const assert = require("node:assert/strict");
const { chromium } = require("playwright");
const origin = "http://127.0.0.1:8766";
(async () => {
  const response = await fetch(origin+"/vpn", {redirect:"manual"});
  assert.equal(response.status,302);
  assert.equal(new URL(response.headers.get("location"),origin).hostname,"login.tailscale.com");
  const browser = await chromium.launch({channel:"chrome",args:["--enable-webgl","--enable-unsafe-swiftshader"]});
  try {
    const page = await browser.newPage();
    await page.goto(origin);
    await page.getByRole("button",{name:"Chơi qua IP"}).click();
    await page.getByRole("button",{name:"Tạo phòng"}).click();
    const link = page.getByRole("link",{name:"Đăng nhập Tailscale"});
    await link.waitFor({timeout:10000});
    assert.equal(await link.getAttribute("href"),origin+"/vpn");
    assert.equal(await page.locator(".room-number").count(),0);
    console.log("VPN login required. No room created.");
  } finally { await browser.close(); }
})().catch(e=>{console.error(e); process.exitCode=1});
