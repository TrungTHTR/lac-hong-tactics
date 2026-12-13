// Private bridge for Rooms. Only tsnet owns an external listener.
package main

import (
	"context"
	"fmt"
	"io"
	"log"
	"net/http"
	"net/http/httputil"
	"net/url"
	"os"
	"path/filepath"
	"time"

	"tailscale.com/tsnet"
)

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	// The parent owns stdin. Shut down the node when the room server exits.
	go func() { _, _ = io.Copy(io.Discard, os.Stdin); cancel() }()
	if err := serve(ctx); err != nil && ctx.Err() == nil {
		log.Fatal(err)
	}
}

func serve(ctx context.Context) error {
	base, err := os.UserConfigDir()
	if err != nil {
		return err
	}
	dir := filepath.Join(base, "LacHong", "PrivateVPN")
	if err := os.MkdirAll(dir, 0700); err != nil {
		return err
	}
	node := &tsnet.Server{Dir: dir, Hostname: "lac-hong", UserLogf: func(string, ...any) {}}
	defer node.Close()
	client, err := node.LocalClient()
	if err != nil {
		return err
	}
	last := ""
	for {
		status, err := client.StatusWithoutPeers(ctx)
		if err != nil {
			return err
		}
		if status.BackendState == "Running" {
			break
		}
		if status.AuthURL != "" && last != status.AuthURL {
			last = status.AuthURL
			fmt.Println("LOGIN", last)
		}
		select {
		case <-ctx.Done():
			return ctx.Err()
		case <-time.After(time.Second):
		}
	}
	if _, err := node.Up(ctx); err != nil {
		return err
	}
	ip, _ := node.TailscaleIPs()
	if !ip.Is4() {
		return fmt.Errorf("VPN IPv4 unavailable")
	}
	host := ip.String() + ":8766"
	listener, err := node.Listen("tcp", host)
	if err != nil {
		return err
	}
	defer listener.Close()
	target, _ := url.Parse("http://127.0.0.1:8766")
	server := &http.Server{Handler: bridge(host, target), ReadHeaderTimeout: 5 * time.Second}
	go func() { <-ctx.Done(); server.Close() }()
	fmt.Println("IP", ip)
	return server.Serve(listener)
}

func bridge(host string, target *url.URL) http.Handler {
	proxy := &httputil.ReverseProxy{
		Rewrite: func(p *httputil.ProxyRequest) {
			p.SetURL(target)
			p.Out.Host = host
		},
		Transport: &http.Transport{DisableCompression: true},
	}
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.Host != host || r.Method != "GET" && r.Method != "HEAD" && r.Method != "POST" {
			http.Error(w, "Forbidden", 403)
			return
		}
		proxy.ServeHTTP(w, r)
	})
}
