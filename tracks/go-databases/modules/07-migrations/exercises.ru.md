---
title: "Упражнения: 07 · Миграции"
lang: ru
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

# Упражнения: 07 · Миграции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверка опасных миграций

**Задача:** напишите проверку для CI, которая находит обычный `CREATE INDEX`, переименование и удаление столбца в части `Up`.

<details>
<summary>Решение</summary>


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

Регулярных выражений хватает для простых правил; полный разбор SQL делают программы `squawk` и `atlas migrate lint`.


</details>

## 2. Разделить столбец

**Задача:** в `customers.name` хранится «Анна Иванова». Нужны `first_name` и `last_name`. Составьте план выпусков.

<details>
<summary>Решение</summary>


1. Миграция: два новых столбца, можно `NULL`. 2. Выпуск: программа пишет все три, читает старый. 3. Перенос порциями; имена, которые не делятся пополам, — в отдельный список для человека. 4. Выпуск: чтение новых. 5. `NOT NULL` через `NOT VALID`. 6. Выпуск без старого столбца. 7. Миграция: удалить `name`.


</details>

## 3. Цепочка в CI

**Задача:** проверьте, что все миграции применяются, отменяются и применяются снова.

<details>
<summary>Решение</summary>


```bash
goose up
goose reset
goose up
```

На пустой временной базе. Дополнительно сравните схему (`pg_dump --schema-only`) после первого и второго `up`: разница означает неполный `down`.


</details>
