package main

import (
	"net/http"
	"net/http/httptest"
	"net/url"
	"testing"
)

func TestBridge(t *testing.T) {
	const host = "100.88.77.66:8766"
	origin := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.Host != host || r.URL.Path != "/api/room" {
			t.Error("unexpected destination")
		}
		w.WriteHeader(204)
	}))
	defer origin.Close()
	target, _ := url.Parse(origin.URL)
	h := bridge(host, target)
	for _, test := range []struct {
		host, method string
		status       int
	}{
		{host, "POST", 204}, {"127.0.0.1:8766", "GET", 403}, {"localhost", "GET", 403}, {host, "CONNECT", 403},
	} {
		recorder := httptest.NewRecorder()
		req := httptest.NewRequest(test.method, "http://"+test.host+"/api/room", nil)
		h.ServeHTTP(recorder, req)
		if recorder.Code != test.status {
			t.Errorf("unexpected status %d", recorder.Code)
		}
	}
}
