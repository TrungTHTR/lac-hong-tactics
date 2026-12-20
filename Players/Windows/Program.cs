using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool test = args.Contains("--smoke");
        var home = Path.Combine(AppContext.BaseDirectory, "Game");
        var data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LacHong", test ? "Test" : "Preview");
        using var window = new Form {
            Text = "Lạc Hồng · Cờ Tư Lệnh 3D", ClientSize = new Size(1280, 760),
            MinimumSize = new Size(880,540), StartPosition = FormStartPosition.CenterScreen,
            BackColor = Color.FromArgb(7,21,28), Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
            Opacity = test ? 0 : 1, ShowInTaskbar = !test
        };
        using var view = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = window.BackColor };
        window.Controls.Add(view);
        window.Shown += async (_,_) => {
            try {
                if (!File.Exists(Path.Combine(home,"index.html")))
                    throw new FileNotFoundException("Cần giải nén cả thư mục Game bên cạnh LacHong.exe.");
                var env = await CoreWebView2Environment.CreateAsync(null, data);
                await view.EnsureCoreWebView2Async(env);
                var core = view.CoreWebView2;
                core.SetVirtualHostNameToFolderMapping("lachong.example", home, CoreWebView2HostResourceAccessKind.DenyCors);
                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsZoomControlEnabled = false;
                core.NavigationStarting += (_,e) => e.Cancel = !e.Uri.StartsWith("https://lachong.example/");
                core.NewWindowRequested += (_,e) => e.Handled = true;
                core.ContainsFullScreenElementChanged += (_,_) => {
                    window.FormBorderStyle = core.ContainsFullScreenElement ? FormBorderStyle.None : FormBorderStyle.Sizable;
                    window.WindowState = core.ContainsFullScreenElement ? FormWindowState.Maximized : FormWindowState.Normal;
                };
                core.Navigate("https://lachong.example/index.html");
                if (test) {
                    async Task Wait(string expr) {
                        for (int i=0; i<240; i++) {
                            await Task.Delay(250);
                            if (await core.ExecuteScriptAsync("Boolean("+expr+")") == "true") return;
                        }
                        throw new Exception(expr+" / "+await core.ExecuteScriptAsync("document.body.innerText.slice(0,400)"));
                    }
                    await Wait("window.delta && ready && unity");
                    await core.ExecuteScriptAsync("academy(4,true)");
                    await Wait("document.querySelector('video')?.currentTime>0.1");
                    await core.ExecuteScriptAsync("closeModal();launch(fresh())");
                    await Wait("state && state.board[50]");
                    await core.ExecuteScriptAsync("selectPiece(state.board[50])");
                    await Wait("info.sel && info.moves.length");
                    await core.ExecuteScriptAsync("target(61)");
                    await Wait("info.frame>=2 && !info.ai && !animating");
                    await core.ExecuteScriptAsync("document.querySelector('.undo-action').click()");
                    await Wait("info.undone && info.frame===0 && state.board[50] && !mem.auto.data.moves.length");
                    await core.ExecuteScriptAsync("home()");
                    await Wait("!state && ready");
                    await core.ExecuteScriptAsync("launch({...fresh(),advanced:true,tactics:true,version:7,seed:1})");
                    await Wait("state?.doctrine && document.querySelector('.sky-pair')");
                    await core.ExecuteScriptAsync("selectPiece(state.units.find(u=>u.hp && !u.side && u.k===2 && u.pos%11>2 && !state.tiles[u.pos] && !state.surface[u.pos]).id,true)");
                    await Wait("info.sel && document.querySelector('.unit-dock .national')");
                    await Task.Delay(900);
                    using (var stream = File.Create("windows-hud.jpg"))
                        await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Jpeg,stream);
                    await core.ExecuteScriptAsync("document.querySelector('.unit-dock .national').click()");
                    await Wait("document.querySelector('.order-tip .primary')");
                    await core.ExecuteScriptAsync("document.querySelector('.order-tip .primary').click()");
                    await Wait("state.redWait===5 && !animating && !document.querySelector('.unit-dock')");
                    await core.ExecuteScriptAsync("document.querySelector('.undo-action').click()");
                    await Wait("info.undone && !state.redWait && !state.steps && !info.frame");
                    File.WriteAllText("windows-check.log","OK WebView2 + academy video + WebGL + direct move + AI reply + HUD + VN reserve + undo AI and skill");
                    window.Close();
                }
            } catch (Exception e) {
                if (test) File.WriteAllText("windows-check.log",e.ToString());
                else MessageBox.Show("Kiểm tra Microsoft Edge WebView2 Runtime và thư mục Game.\n"+e.Message,"Lạc Hồng");
                Environment.ExitCode = 1;
                window.Close();
            }
        };
        Application.Run(window);
    }
}
