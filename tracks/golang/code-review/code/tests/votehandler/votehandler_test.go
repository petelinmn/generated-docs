// Task 06: each problem is shown on the original code and checked on the fixed one.
package votehandler_test

import (
	"net/http"
	"net/http/httptest"
	"strings"
	"sync"
	"testing"

	fixed "review/fixed/votehandler"
	old "review/original/votehandler"
)

func send(h http.Handler, method, body string) *httptest.ResponseRecorder {
	w := httptest.NewRecorder()
	h.ServeHTTP(w, httptest.NewRequest(method, "/", strings.NewReader(body)))
	return w
}

func TestNoReturnAfterError(t *testing.T) {
	o := old.NewPoll("a")
	w := send(o, "POST", "oops")
	if w.Code != 400 || o.Votes()[""] != 1 || !strings.Contains(w.Body.String(), "invalid character") {
		t.Fatal(w.Code, o.Votes(), w.Body)
	}
	f := fixed.NewPoll("a")
	w = send(f, "POST", "oops")
	if w.Code != 400 || len(f.Votes()) != 1 || strings.Contains(w.Body.String(), "invalid character") {
		t.Fatal(w.Code, f.Votes(), w.Body)
	}
}

func TestAnythingIsAccepted(t *testing.T) {
	o, f := old.NewPoll("a"), fixed.NewPoll("a")
	if send(o, "GET", `{"option":"zzz"}`).Code != 204 || o.Votes()["zzz"] != 1 {
		t.Fatal(o.Votes())
	}
	if code := send(f, "GET", `{"option":"a"}`).Code; code != 405 {
		t.Fatal(code)
	}
	if code := send(f, "POST", `{"option":"zzz"}`).Code; code != 400 {
		t.Fatal(code)
	}
	huge := `{"option":"` + strings.Repeat("x", 5000) + `"}`
	if send(o, "POST", huge).Code != 204 || send(f, "POST", huge).Code != 413 {
		t.Fatal("size limit")
	}
}

func TestTheMapLeaksOut(t *testing.T) {
	o, f := old.NewPoll("a"), fixed.NewPoll("a")
	o.Votes()["a"] = 100
	f.Votes()["a"] = 100
	if o.Votes()["a"] != 100 || f.Votes()["a"] != 0 {
		t.Fatal(o.Votes(), f.Votes())
	}
}

func TestConcurrentVotes(t *testing.T) {
	f := fixed.NewPoll("a")
	var wg sync.WaitGroup
	for range 200 {
		wg.Go(func() { send(f, "POST", `{"option":"a"}`) })
	}
	wg.Wait()
	if f.Votes()["a"] != 200 {
		t.Fatal(f.Votes())
	}
}
