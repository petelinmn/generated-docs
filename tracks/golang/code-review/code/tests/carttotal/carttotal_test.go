// Task 01: each problem is shown on the original code and checked on the fixed one.
package carttotal_test

import (
	"testing"

	fixed "review/fixed/carttotal"
	old "review/original/carttotal"
)

func TestBadQuantityIsIgnored(t *testing.T) {
	if total, err := old.Total([]old.Item{{SKU: "a", Price: 100, Qty: "two"}}); total != 0 || err != nil {
		t.Fatal(total, err)
	}
	if _, err := fixed.Total([]fixed.Item{{SKU: "a", Price: 100, Qty: "two"}}); err == nil {
		t.Fatal("want an error")
	}
	if _, err := fixed.Total([]fixed.Item{{SKU: "a", Price: 100, Qty: "-1"}}); err == nil {
		t.Fatal("want an error")
	}
}

func TestDiscountChangesCopies(t *testing.T) {
	before := []old.Item{{SKU: "a", Price: 1000, Qty: "1"}}
	old.ApplyDiscount(before, 100)
	if before[0].Price != 1000 {
		t.Fatal(before[0].Price)
	}
	after := []fixed.Item{{SKU: "a", Price: 1000, Qty: "1"}}
	fixed.ApplyDiscount(after, 10)
	if after[0].Price != 900 {
		t.Fatal(after[0].Price)
	}
}

func TestNilMapPanics(t *testing.T) {
	func() {
		defer func() {
			if recover() == nil {
				t.Fatal("want a panic")
			}
		}()
		old.Count([]old.Item{{SKU: "a", Price: 1, Qty: "1"}})
	}()
	if got := fixed.Count([]fixed.Item{{SKU: "a", Price: 1, Qty: "1"}}); got["a"] != 1 {
		t.Fatal(got)
	}
}
