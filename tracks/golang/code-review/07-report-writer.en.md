---
title: "07 · Writing a report"
lang: en
track: golang
kind: code-review
doc: task
slug: 07-report-writer
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 07 · Writing a report 🟡

🌐 [Русский](07-report-writer.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A report is written into a stream provided by the caller. Requirements:

- `Write` writes CSV rows; values may contain commas and quotes.
- The function closes the stream.
- **Any** write or close error reaches the caller: on `nil` the source data is deleted.

## Code

`reportwriter.go`:

```go
package reportwriter

import (
	"bufio"
	"io"
	"strings"
)

func Write(out io.WriteCloser, rows [][]string) (err error) {
	defer out.Close()

	w := bufio.NewWriter(out)
	defer w.Flush()

	for _, row := range rows {
		_, err := w.WriteString(strings.Join(row, ",") + "\n")
		if err != nil {
			break
		}
	}
	return err
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · blocker · the `Close` error is lost**

Some systems report a failed write only on close. The caller gets `nil` and deletes the source data. Assign the error to the named result inside the `defer`, for example with `errors.Join`.

**PR comment:** "Blocker: the close error must be returned"

</details>

<details><summary>Problem 2</summary>

**Line 13 · blocker · the `Flush` error is lost**

`bufio` accumulates data, and the real write happens in `Flush`, after the `return`. Its error is dropped. Call `Flush` explicitly before returning and check the result.

**PR comment:** "Blocker: nothing written, yet `nil` returned"

</details>

<details><summary>Problem 3</summary>

**Line 16 · important · `err` is shadowed inside the loop**

`:=` creates a new variable in the loop block. After `break` the outer `err`, which is `nil`, is returned. Assign with `=` or `return err` at once.

**PR comment:** "Shadowing: the loop error is not returned"

</details>

<details><summary>Problem 4</summary>

**Line 16 · important · CSV is assembled by hand**

A comma, quote or line break inside a value breaks the columns. Use `encoding/csv`.

**PR comment:** "Use `encoding/csv`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 9.** The named result is not superfluous: only through it can a deferred function change the returned error.

</details>

<details><summary>Comments that do not count</summary>

That the function closes a stream it did not open deserves a comment: usually whoever opens, closes.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/reportwriter/reportwriter.go](code/fixed/reportwriter/reportwriter.go), [code/tests/reportwriter/reportwriter_test.go](code/tests/reportwriter/reportwriter_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/reportwriter
```

</details>

<details><summary>Related materials</summary>

- [11 · I/O and encoding](../modules/11-io-and-encoding/overview.en.md)
- [05 · Errors](../modules/05-errors/overview.en.md)

</details>

<details><summary>Sources</summary>

- [bufio.Writer.Flush](https://pkg.go.dev/bufio#Writer.Flush)
- [csv.Writer.Error](https://pkg.go.dev/encoding/csv#Writer.Error)
- [errors.Join](https://pkg.go.dev/errors#Join)

</details>
