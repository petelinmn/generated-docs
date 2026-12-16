// Task 08: each problem is shown on the original code and checked on the fixed one.
package workerpool_test

import (
	"errors"
	"slices"
	"testing"
	"time"

	fixed "review/fixed/workerpool"
	old "review/original/workerpool"
)

type process func([]int, int, func(int) (int, error)) ([]int, error)

func finishes(p process, jobs []int, workers int, work func(int) (int, error)) ([]int, error, bool) {
	type reply struct {
		results []int
		err     error
	}
	done := make(chan reply, 1)
	go func() {
		r, err := p(jobs, workers, work)
		done <- reply{r, err}
	}()
	select {
	case r := <-done:
		return r.results, r.err, true
	case <-time.After(300 * time.Millisecond):
		return nil, nil, false
	}
}

func double(n int) (int, error) { return n * 2, nil }

func TestZeroWorkersHang(t *testing.T) {
	if _, _, ok := finishes(old.Process, []int{1}, 0, double); ok {
		t.Fatal("the original should hang")
	}
	got, err, ok := finishes(fixed.Process, []int{1}, 0, double)
	if !ok || err != nil || !slices.Equal(got, []int{2}) {
		t.Fatal(got, err)
	}
}

func TestAnErrorHangs(t *testing.T) {
	boom := errors.New("boom")
	fail := func(int) (int, error) { return 0, boom }
	if _, _, ok := finishes(old.Process, []int{1, 2}, 1, fail); ok {
		t.Fatal("the original should hang")
	}
	if _, err, ok := finishes(fixed.Process, []int{1, 2}, 1, fail); !ok || !errors.Is(err, boom) {
		t.Fatal(err)
	}
}

func TestOrder(t *testing.T) {
	slowFirst := func(n int) (int, error) {
		if n == 1 {
			time.Sleep(50 * time.Millisecond)
		}
		return n, nil
	}
	if got, _, _ := finishes(old.Process, []int{1, 2}, 2, slowFirst); !slices.Equal(got, []int{2, 1}) {
		t.Fatal(got)
	}
	if got, _, _ := finishes(fixed.Process, []int{1, 2}, 2, slowFirst); !slices.Equal(got, []int{1, 2}) {
		t.Fatal(got)
	}
}
