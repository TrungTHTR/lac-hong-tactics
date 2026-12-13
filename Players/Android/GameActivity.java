package vn.lachong.tactics.preview;

import android.app.Activity;
import android.app.AlertDialog;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.view.*;
import android.webkit.*;
import android.widget.Toast;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.util.*;

public final class GameActivity extends Activity {
    private WebView web;
    private final String origin = "https://appassets.androidplatform.net/";
    private ValueCallback<Uri[]> select;
    private String export;

    @Override public void onCreate(Bundle saved) {
        super.onCreate(saved);
        web = new WebView(this);
        web.setBackgroundColor(0xff071921);
        setContentView(web);
        web.setKeepScreenOn(true);
        web.setOnApplyWindowInsetsListener((v, insets) -> {
            DisplayCutout cutout = insets.getDisplayCutout();
            if (cutout != null) {
                ViewGroup.MarginLayoutParams p = (ViewGroup.MarginLayoutParams)v.getLayoutParams();
                p.leftMargin = cutout.getSafeInsetLeft();
                p.rightMargin = cutout.getSafeInsetRight();
                v.setLayoutParams(p);
            }
            return insets;
        });
        WebSettings settings = web.getSettings();
        settings.setJavaScriptEnabled(true);
        settings.setDomStorageEnabled(true);
        settings.setMediaPlaybackRequiresUserGesture(false);
        settings.setAllowFileAccess(false);
        settings.setAllowContentAccess(false);
        settings.setSupportZoom(false);
        web.setWebChromeClient(new WebChromeClient(){
            @Override public boolean onShowFileChooser(WebView v, ValueCallback<Uri[]> result, FileChooserParams params) {
                if (select!=null) select.onReceiveValue(null);
                select=result;
                startActivityForResult(new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE)
                    .setType("application/json"), 1);
                return true;
            }
        });
        web.setWebViewClient(new WebViewClient() {
            @Override public boolean shouldOverrideUrlLoading(WebView v, WebResourceRequest request) {
                return !request.getUrl().toString().equals(origin+"index.html");
            }
            @Override public WebResourceResponse shouldInterceptRequest(WebView v, WebResourceRequest request) {
                Uri url=request.getUrl();
                String path=url.getPath();
                if (url.toString().startsWith(origin) && path!=null && !path.contains("..")) {
                    try {
                        InputStream file=getAssets().open(path.substring(1),android.content.res.AssetManager.ACCESS_STREAMING);
                        String mime=type(path);
                        return new WebResourceResponse(mime, mime.startsWith("text/")?"UTF-8":null,200,"OK",
                            Collections.singletonMap("Cache-Control","no-store"),file);
                    } catch(IOException ignored) {}
                }
                return new WebResourceResponse("text/plain","UTF-8",404,"Missing",null,new ByteArrayInputStream(new byte[0]));
            }
        });
        web.addJavascriptInterface(new Object() {
            @JavascriptInterface public void save(String json) {
                if (json==null || json.length()>650000 || !json.startsWith("{")) return;
                runOnUiThread(()->{
                    if (export!=null) return;
                    export=json;
                    startActivityForResult(new Intent(Intent.ACTION_CREATE_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE)
                        .setType("application/json").putExtra(Intent.EXTRA_TITLE,"LacHong-"+System.currentTimeMillis()+".json"),2);
                });
            }
        },"LocalSave");
        if(Build.VERSION.SDK_INT>=33) {
            getOnBackInvokedDispatcher().registerOnBackInvokedCallback(0, this::goBack);
        }
        web.loadUrl(origin+"index.html");
    }
    private static String type(String path) {
        if(path.endsWith(".html")) return "text/html";
        if(path.endsWith(".js")) return "application/javascript";
        if(path.endsWith(".css")) return "text/css";
        if(path.endsWith(".png")) return "image/png";
        if(path.endsWith(".ogg")) return "audio/ogg";
        if(path.endsWith(".webm")) return "video/webm";
        if(path.endsWith(".jpg")) return "image/jpeg";
        if(path.endsWith(".wav")) return "audio/wav";
        if(path.endsWith(".wasm")) return "application/wasm";
        return "application/octet-stream";
    }
    @Override protected void onActivityResult(int id, int result, Intent data) {
        super.onActivityResult(id,result,data);
        Uri uri=result==RESULT_OK && data!=null ? data.getData() : null;
        if(id==1 && select!=null) {
            select.onReceiveValue(uri==null?null:new Uri[]{uri});
            select=null;
        } else if (id==2 && export!=null) {
            if(uri!=null) {
                try (OutputStream out=getContentResolver().openOutputStream(uri)) {
                    if(out==null) throw new IOException();
                    out.write(export.getBytes(StandardCharsets.UTF_8));
                } catch(IOException | SecurityException e) {
                    Toast.makeText(this,"Không thể lưu tệp",Toast.LENGTH_LONG).show();
                }
            }
            export=null;
        }
    }
    private void goBack(){
        web.evaluateJavascript("typeof screenName==='undefined'||(screenName==='menu'&&!dialog.firstChild)",value->{
            if ("true".equals(value)) new AlertDialog.Builder(this).setMessage("Thoát Lạc Hồng?")
                .setNegativeButton("Ở lại",null).setPositiveButton("Thoát",(d,w)->finish()).show();
            else web.evaluateJavascript("document.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape'}))",null);
        });
    }
    @Override public void onBackPressed(){goBack();}
    @Override public void onWindowFocusChanged(boolean focus){
        super.onWindowFocusChanged(focus);
        if(focus) getWindow().getDecorView().setSystemUiVisibility(5894);
    }
    @Override protected void onPause(){web.onPause();super.onPause();}
    @Override protected void onResume(){super.onResume();web.onResume();}
    @Override protected void onDestroy(){web.destroy();super.onDestroy();}
}
