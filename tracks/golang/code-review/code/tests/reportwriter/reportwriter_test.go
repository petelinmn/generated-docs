// Task 07: each problem is shown on the original code and checked on the fixed one.
package reportwriter_test

import (
	"bytes"
	"errors"
	"testing"

	fixed "review/fixed/reportwriter"
	old "review/original/reportwriter"
)

var errDisk = errors.New("disk full")

type sink struct {
	bytes.Buffer
	writeErr, closeErr error
	closed             bool
}

func (s *sink) Write(p []byte) (int, error) {
	if s.writeErr != nil {
		return 0, s.writeErr
	}
	return s.Buffer.Write(p)
}

func (s *sink) Close() error { s.closed = true; return s.closeErr }

func TestErrorsAreLost(t *testing.T) {
	rows := [][]string{{"a"}}
	for _, broken := range []func() *sink{
		func() *sink { return &sink{writeErr: errDisk} },
		func() *sink { return &sink{closeErr: errDisk} },
	} {
		if err := old.Write(broken(), rows); err != nil {
			t.Fatal(err)
		}
		s := broken()
		if err := fixed.Write(s, rows); !errors.Is(err, errDisk) || !s.closed {
			t.Fatal(err)
		}
	}
}

func TestCommaInAValue(t *testing.T) {
	a, b := &sink{}, &sink{}
	old.Write(a, [][]string{{"x,y", "z"}})
	fixed.Write(b, [][]string{{"x,y", "z"}})
	if a.String() != "x,y,z\n" || b.String() != "\"x,y\",z\n" {
		t.Fatalf("%q %q", a.String(), b.String())
	}
}
