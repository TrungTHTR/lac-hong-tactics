"""Serve a local Unity build with explicit encodings. LAN requires --lan."""
import http.server as http
import os
import pathlib
import sys
import webbrowser
from urllib.request import urlopen

class GameServer(http.ThreadingHTTPServer):
    # Concurrent requests for the board, unit packs and audio on reload.
    request_queue_size = 64

class Server(http.SimpleHTTPRequestHandler):
    def guess_type(self, path):
        p = path.removesuffix('.gz')
        return {'.wasm':'application/wasm','.data':'application/octet-stream',
                '.js':'application/javascript','.bundle':'application/octet-stream'}.get(
                    pathlib.Path(p).suffix, super().guess_type(p))

    def end_headers(self):
        if self.path.split('?')[0].endswith('.gz'):
            self.send_header('Content-Encoding','gzip')
        self.send_header('Cache-Control','no-cache')
        super().end_headers()

base = pathlib.Path(__file__).resolve().parents[1] / 'Build'
if not (base / 'index.html').is_file():
    sys.exit("Build missing. Run Tools/build.ps1 first.")
os.chdir(base)
lan = '--lan' in sys.argv
url = 'http://127.0.0.1:8765/'
try:
    server = GameServer(('0.0.0.0' if lan else '127.0.0.1',8765),Server)
except OSError:
    if '--open' in sys.argv and not lan:
        with urlopen(url,timeout=3) as page:
            if page.read(4096)==pathlib.Path('index.html').read_bytes():
                webbrowser.open(url)
                sys.exit(0)
    raise
print(url, 'Press Ctrl+C to stop.', flush=True)
if '--open' in sys.argv:
    webbrowser.open(url)
try:
    server.serve_forever()
except KeyboardInterrupt:
    server.server_close()
