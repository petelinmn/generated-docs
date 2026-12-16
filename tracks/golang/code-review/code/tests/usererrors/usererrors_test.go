// Task 04: each problem is shown on the original code and checked on the fixed one.
package usererrors_test

import (
	"errors"
	"fmt"
	"testing"

	fixed "review/fixed/usererrors"
	old "review/original/usererrors"
)

func TestTheSentinelIsNotWrapped(t *testing.T) {
	_, err := old.Find(nil, 1)
	if errors.Is(err, old.ErrNotFound) || old.Status(err) != 500 {
		t.Fatal(err)
	}
	_, err = fixed.Find(nil, 1)
	if !errors.Is(err, fixed.ErrNotFound) || fixed.Status(err) != 404 {
		t.Fatal(err)
	}
}

func TestTypedNil(t *testing.T) {
	err := old.Validate("Ann")
	if err == nil || old.Status(err) != 400 {
		t.Fatal(err)
	}
	if err := fixed.Validate("Ann"); err != nil || fixed.Status(err) != 200 {
		t.Fatal(err)
	}
}

func TestWrappedValidationError(t *testing.T) {
	wrapped := func(err error) error { return fmt.Errorf("signup: %w", err) }
	if old.Status(wrapped(old.Validate(""))) != 500 {
		t.Fatal("want 500")
	}
	if fixed.Status(wrapped(fixed.Validate(""))) != 400 {
		t.Fatal("want 400")
	}
}
