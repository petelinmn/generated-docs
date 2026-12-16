// Task 02: each problem is shown on the original code and checked on the fixed one.
package historybuffer_test

import (
	"slices"
	"testing"

	fixed "review/fixed/historybuffer"
	old "review/original/historybuffer"
)

func TestTwoBranchesShareOneArray(t *testing.T) {
	base := make([]string, 1, 4)
	base[0] = "open"

	first, second := old.Add(base, "type"), old.Add(base, "delete")
	if first[1] != "delete" || second[1] != "delete" {
		t.Fatal(first, second)
	}

	first, second = fixed.Add(base, "type"), fixed.Add(base, "delete")
	if first[1] != "type" || second[1] != "delete" {
		t.Fatal(first, second)
	}
}

func TestRecent(t *testing.T) {
	history := []string{"a", "b"}
	old.Recent(history, 1)[0] = "x"
	if history[1] != "x" {
		t.Fatal(history)
	}
	history[1] = "b"
	fixed.Recent(history, 1)[0] = "x"
	if history[1] != "b" {
		t.Fatal(history)
	}
	if got := fixed.Recent(history, 5); len(got) != 2 {
		t.Fatal(got)
	}
	defer func() {
		if recover() == nil {
			t.Fatal("want a panic")
		}
	}()
	old.Recent(history, 5)
}

func TestFilterOverwritesTheSource(t *testing.T) {
	history := []string{"a", "x", "b"}
	old.Without(history, "x")
	if !slices.Equal(history, []string{"a", "b", "b"}) {
		t.Fatal(history)
	}
	history = []string{"a", "x", "b"}
	got := fixed.Without(history, "x")
	if !slices.Equal(history, []string{"a", "x", "b"}) || !slices.Equal(got, []string{"a", "b"}) {
		t.Fatal(history, got)
	}
}
