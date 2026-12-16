// Task 03: each problem is shown on the original code and checked on the fixed one.
package configfiles_test

import (
	"io/fs"
	"strings"
	"testing"
	"testing/fstest"

	fixed "review/fixed/configfiles"
	old "review/original/configfiles"
)

type counting struct {
	fstest.MapFS
	open, peak *int
}

type tracked struct {
	fs.File
	open *int
}

func (t tracked) Close() error { *t.open--; return t.File.Close() }

func (c counting) Open(name string) (fs.File, error) {
	f, err := c.MapFS.Open(name)
	if err != nil {
		return nil, err
	}
	*c.open++
	*c.peak = max(*c.peak, *c.open)
	return tracked{f, c.open}, nil
}

type denied struct{}

func (denied) Open(string) (fs.File, error) { return nil, fs.ErrPermission }

func files(content string) fstest.MapFS { return fstest.MapFS{"a": {Data: []byte(content)}} }

func TestFilesStayOpen(t *testing.T) {
	for _, c := range []struct {
		load func(fs.FS, []string) (map[string]string, error)
		peak int
	}{{old.Load, 3}, {fixed.Load, 1}} {
		fsys := counting{files("k=v"), new(int), new(int)}
		if _, err := c.load(fsys, []string{"a", "a", "a"}); err != nil || *fsys.peak != c.peak {
			t.Fatal(*fsys.peak, err)
		}
	}
}

func TestAnyOpenErrorIsSkipped(t *testing.T) {
	if _, err := old.Load(denied{}, []string{"a"}); err != nil {
		t.Fatal(err)
	}
	if _, err := fixed.Load(denied{}, []string{"a"}); err == nil {
		t.Fatal("want an error")
	}
	if _, err := fixed.Load(files(""), []string{"missing"}); err != nil {
		t.Fatal(err)
	}
}

func TestValueWithEquals(t *testing.T) {
	got, _ := old.Load(files("url=x?a=1"), []string{"a"})
	if len(got) != 0 {
		t.Fatal(got)
	}
	got, _ = fixed.Load(files("url=x?a=1"), []string{"a"})
	if got["url"] != "x?a=1" {
		t.Fatal(got)
	}
}

func TestScannerErrorIsLost(t *testing.T) {
	long := "k=" + strings.Repeat("x", 70_000)
	if _, err := old.Load(files(long), []string{"a"}); err != nil {
		t.Fatal(err)
	}
	if _, err := fixed.Load(files(long), []string{"a"}); err == nil {
		t.Fatal("want an error")
	}
}
