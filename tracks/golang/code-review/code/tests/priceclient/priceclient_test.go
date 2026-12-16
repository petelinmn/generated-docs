// Task 05: each problem is shown on the original code and checked on the fixed one.
package priceclient_test

import (
	"context"
	"io"
	"net/http"
	"strings"
	"testing"

	fixed "review/fixed/priceclient"
	old "review/original/priceclient"
)

type body struct {
	io.Reader
	closed *bool
}

func (b body) Close() error { *b.closed = true; return nil }

type transport struct {
	status int
	reply  string
	url    string
	closed bool
	ctx    context.Context
}

func (t *transport) RoundTrip(r *http.Request) (*http.Response, error) {
	t.url, t.ctx = r.URL.String(), r.Context()
	return &http.Response{StatusCode: t.status, Body: body{strings.NewReader(t.reply), &t.closed}}, nil
}

type key struct{}

func call(tr *transport, sku string) (int64, error, int64, error) {
	ctx := context.WithValue(context.Background(), key{}, "mine")
	o := old.Client{Base: "http://p", HTTP: &http.Client{Transport: tr}}
	a, errA := o.Price(ctx, sku)
	f := fixed.Client{Base: "http://p", HTTP: &http.Client{Transport: tr}}
	b, errB := f.Price(ctx, sku)
	return a, errA, b, errB
}

func TestStatusAndBadBodyAreIgnored(t *testing.T) {
	for _, tr := range []*transport{{status: 500, reply: `{}`}, {status: 200, reply: `oops`}, {status: 200, reply: `{}`}} {
		a, errA, _, errB := call(tr, "x")
		if a != 0 || errA != nil || errB == nil {
			t.Fatal(tr.status, a, errA, errB)
		}
	}
}

func TestBodyContextAndQuery(t *testing.T) {
	tr := &transport{status: 200, reply: `{"price": 5}`}
	o := old.Client{Base: "http://p", HTTP: &http.Client{Transport: tr}}
	ctx := context.WithValue(context.Background(), key{}, "mine")
	o.Price(ctx, "a&b")
	if tr.closed || tr.ctx.Value(key{}) != nil || tr.url != "http://p/price?sku=a&b" {
		t.Fatal(tr.closed, tr.url)
	}
	f := fixed.Client{Base: "http://p", HTTP: &http.Client{Transport: tr}}
	price, err := f.Price(ctx, "a&b")
	if price != 5 || err != nil || !tr.closed || tr.ctx.Value(key{}) != "mine" || tr.url != "http://p/price?sku=a%26b" {
		t.Fatal(price, err, tr.closed, tr.url)
	}
}
