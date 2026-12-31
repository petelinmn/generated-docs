---
title: "Exercises: 07 · Migrations"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Migrations

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A check of dangerous migrations

**Task:** write a check for CI that finds an ordinary `CREATE INDEX`, a renaming and a column removal in the `Up` part.

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"io/fs"
	"regexp"
	"slices"
	"testing/fstest"
)

var risky = map[string]*regexp.Regexp{
	"index without CONCURRENTLY": regexp.MustCompile(`(?i)create\s+(unique\s+)?index\s+(?:[^c]|c[^o])`),
	"renaming breaks old code":   regexp.MustCompile(`(?i)\brename\s+(column|to)\b`),
	"dropping a column":          regexp.MustCompile(`(?i)drop\s+column`),
}

func check(files fs.FS) (problems []string) {
	names, _ := fs.Glob(files, "*.sql")
	for _, name := range names {
		text, _ := fs.ReadFile(files, name)
		up := regexp.MustCompile(`(?s)-- \+goose Down.*`).ReplaceAll(text, nil)
		for problem, pattern := range risky {
			if pattern.Match(up) {
				problems = append(problems, name+": "+problem)
			}
		}
	}
	slices.Sort(problems)
	return problems
}

func main() {
	files := fstest.MapFS{
		"00003_index.sql":  {Data: []byte("-- +goose Up\nCREATE INDEX teas_origin ON teas (origin);")},
		"00004_better.sql": {Data: []byte("-- +goose NO TRANSACTION\n-- +goose Up\nCREATE INDEX CONCURRENTLY teas_price ON teas (price);")},
		"00005_rename.sql": {Data: []byte("-- +goose Up\nALTER TABLE teas RENAME COLUMN name TO title;")},
	}
	for _, problem := range check(files) {
		fmt.Println(problem)
	}
}
```

```text
00003_index.sql: index without CONCURRENTLY
00005_rename.sql: renaming breaks old code
```

Regular expressions are enough for simple rules; the programs `squawk` and `atlas migrate lint` do a full analysis of SQL.


</details>

## 2. Split a column

**Task:** `customers.name` contains "Anna Ivanova". `first_name` and `last_name` are needed. Make a plan of releases.

<details>
<summary>Solution</summary>


1. A migration: two new columns, `NULL` is allowed. 2. A release: the program writes all three, reads the old one. 3. Moving in portions; names that do not split in two go to a separate list for a person. 4. A release: reading the new ones. 5. `NOT NULL` through `NOT VALID`. 6. A release without the old column. 7. A migration: drop `name`.


</details>

## 3. A chain in CI

**Task:** check that all migrations are applied, undone and applied again.

<details>
<summary>Solution</summary>


```bash
goose up
goose reset
goose up
```

On an empty temporary database. In addition compare the schema (`pg_dump --schema-only`) after the first and the second `up`: a difference means an incomplete `down`.


</details>
