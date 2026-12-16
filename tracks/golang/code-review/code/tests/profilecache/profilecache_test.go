// Task 09: each problem is shown on the original code and checked on the fixed one.
package profilecache_test

import (
	"errors"
	"sync"
	"sync/atomic"
	"testing"
	"time"

	fixed "review/fixed/profilecache"
	old "review/original/profilecache"
)

type getter interface{ Get(string) (string, error) }

func loads(build func(func(string) (string, error)) getter) int32 {
	var calls atomic.Int32
	cache := build(func(string) (string, error) {
		calls.Add(1)
		time.Sleep(50 * time.Millisecond)
		return "v", nil
	})
	var wg sync.WaitGroup
	for range 3 {
		wg.Go(func() { cache.Get("a") })
	}
	wg.Wait()
	return calls.Load()
}

func TestConcurrentMisses(t *testing.T) {
	if n := loads(func(l func(string) (string, error)) getter { return old.New(l) }); n != 3 {
		t.Fatal(n)
	}
	if n := loads(func(l func(string) (string, error)) getter { return fixed.New(l) }); n != 1 {
		t.Fatal(n)
	}
}

func TestErrorIsCached(t *testing.T) {
	flaky := func() func(string) (string, error) {
		attempt := 0
		return func(string) (string, error) {
			attempt++
			if attempt == 1 {
				return "", errors.New("down")
			}
			return "v", nil
		}
	}
	o := old.New(flaky())
	o.Get("a")
	if v, err := o.Get("a"); v != "" || err != nil {
		t.Fatal(v, err)
	}
	f := fixed.New(flaky())
	f.Get("a")
	if v, err := f.Get("a"); v != "v" || err != nil {
		t.Fatal(v, err)
	}
}

func TestLenCopiesTheLock(t *testing.T) {
	// A value receiver copies the mutex: Len works while the original lock is free,
	// and go vet reports "passes lock by value".
	o := old.New(func(string) (string, error) { return "v", nil })
	o.Get("a")
	f := fixed.New(func(string) (string, error) { return "v", nil })
	f.Get("a")
	if o.Len() != 1 || f.Len() != 1 {
		t.Fatal(o.Len(), f.Len())
	}
}

func TestSlowKeyDoesNotBlockOthers(t *testing.T) {
	release := make(chan struct{})
	f := fixed.New(func(key string) (string, error) {
		if key == "slow" {
			<-release
		}
		return key, nil
	})
	go f.Get("slow")
	time.Sleep(20 * time.Millisecond)
	if v, _ := f.Get("fast"); v != "fast" {
		t.Fatal(v)
	}
	close(release)
}
