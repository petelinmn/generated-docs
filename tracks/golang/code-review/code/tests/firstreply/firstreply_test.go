// Task 10: each problem is shown on the original code and checked on the fixed one.
package firstreply_test

import (
	"context"
	"errors"
	"runtime"
	"testing"
	"time"

	fixed "review/fixed/firstreply"
	old "review/original/firstreply"
)

func ok(v string, after time.Duration) func(context.Context) (string, error) {
	return func(context.Context) (string, error) {
		time.Sleep(after)
		return v, nil
	}
}

func fail(context.Context) (string, error) { return "", errors.New("down") }

func returns(call func()) bool {
	done := make(chan struct{})
	go func() { call(); close(done) }()
	select {
	case <-done:
		return true
	case <-time.After(300 * time.Millisecond):
		return false
	}
}

func TestAllFailuresHang(t *testing.T) {
	if returns(func() { old.First(context.Background(), []old.Replica{fail}) }) {
		t.Fatal("the original should hang")
	}
	if !returns(func() {
		if _, err := fixed.First(context.Background(), []fixed.Replica{fail, fail}); err == nil {
			t.Error("want an error")
		}
	}) {
		t.Fatal("hangs")
	}
}

func TestContextIsIgnored(t *testing.T) {
	ctx, cancel := context.WithCancel(context.Background())
	cancel()
	if returns(func() { old.First(ctx, []old.Replica{ok("v", time.Hour)}) }) {
		t.Fatal("the original should hang")
	}
	if !returns(func() { fixed.First(ctx, []fixed.Replica{ok("v", time.Hour)}) }) {
		t.Fatal("hangs")
	}
}

func TestLosersLeak(t *testing.T) {
	before := runtime.NumGoroutine()
	fixed.First(context.Background(), []fixed.Replica{ok("a", 0), ok("b", 10*time.Millisecond)})
	time.Sleep(50 * time.Millisecond)
	if left := runtime.NumGoroutine() - before; left != 0 {
		t.Fatal("fixed leaks", left)
	}
	old.First(context.Background(), []old.Replica{ok("a", 0), ok("b", 10*time.Millisecond)})
	time.Sleep(50 * time.Millisecond)
	if left := runtime.NumGoroutine() - before; left != 1 {
		t.Fatal(left)
	}
}

func TestEmptyList(t *testing.T) {
	if returns(func() { old.First(context.Background(), nil) }) {
		t.Fatal("the original should hang")
	}
	if _, err := fixed.First(context.Background(), nil); err == nil {
		t.Fatal("want an error")
	}
}
