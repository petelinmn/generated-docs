---
title: "03 · Reading configuration from files"
lang: en
track: golang
kind: code-review
doc: task
slug: 03-config-files
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 03 · Reading configuration from files 🟢

🌐 [Русский](03-config-files.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A utility reads `key=value` files. Requirements:

- `Load` reads all files in order, later ones override earlier ones.
- A missing file is not an error; any other error is returned.
- A value may contain `=`. Empty lines and lines starting with `#` are skipped; a line without `=` is an error.
- There may be very many files.

## Code

`configfiles.go`:

```go
package configfiles

import (
	"bufio"
	"io/fs"
	"strings"
)

func Load(fsys fs.FS, names []string) (map[string]string, error) {
	config := map[string]string{}
	for _, name := range names {
		file, err := fsys.Open(name)
		if err != nil {
			continue
		}
		defer file.Close()

		scanner := bufio.NewScanner(file)
		for scanner.Scan() {
			parts := strings.Split(scanner.Text(), "=")
			if len(parts) == 2 {
				config[parts[0]] = parts[1]
			}
		}
	}
	return config, nil
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · important · every open error is skipped**

`continue` swallows "permission denied" and disk errors too. The application starts with incomplete configuration. Skip only `errors.Is(err, fs.ErrNotExist)`.

**PR comment:** "Only `ErrNotExist` may be skipped"

</details>

<details><summary>Problem 2</summary>

**Line 16 · important · `defer` inside a loop**

Deferred calls run when the **function** returns, not at the end of an iteration. All files stay open, and with thousands of them descriptors run out. Move the loop body into a function.

**PR comment:** "Files pile up open, move the body into a function"

</details>

<details><summary>Problem 3</summary>

**Line 19 · important · `scanner.Err` is not checked**

`Scan` returns `false` both at the end of the file and on error. A line longer than 64 KiB silently stops the reading. Return `scanner.Err()` after the loop.

**PR comment:** "Check `scanner.Err()`"

</details>

<details><summary>Problem 4</summary>

**Lines 20 and 21 · important · values with `=` vanish silently**

`url=x?a=1` gives three parts and the line is ignored without a word, lines without `=` as well. Use `strings.Cut` and return an error with the line number.

**PR comment:** "`strings.Cut` and an error for a bad line"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** An empty map literal creates a real map that can be written to. It is not the same as `var config map[string]string`.

</details>

<details><summary>Comments that do not count</summary>

Accepting `fs.FS` instead of paths is good: the function is testable without a disk. Spaces around `=` are not trimmed; clarify the format.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/configfiles/configfiles.go](code/fixed/configfiles/configfiles.go), [code/tests/configfiles/configfiles_test.go](code/tests/configfiles/configfiles_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/configfiles
```

</details>

<details><summary>Related materials</summary>

- [11 · I/O and encoding](../modules/11-io-and-encoding/overview.en.md)
- [05 · Errors](../modules/05-errors/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [bufio.Scanner](https://pkg.go.dev/bufio#Scanner)
- [strings.Cut](https://pkg.go.dev/strings#Cut)

</details>
