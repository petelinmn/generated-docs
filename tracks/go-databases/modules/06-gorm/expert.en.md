---
title: "06 · GORM: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Hooks and soft delete

GORM calls the `BeforeSave`, `AfterCreate` and other methods. A `gorm.DeletedAt` field turns `Delete` into an `UPDATE`, and all queries start filtering deleted rows.

```go
package main

import (
	"errors"
	"fmt"
	"log"
	"strings"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Note struct {
	ID        uint
	Text      string
	DeletedAt gorm.DeletedAt
}

func (n *Note) BeforeSave(tx *gorm.DB) error {
	n.Text = strings.TrimSpace(n.Text)
	if n.Text == "" {
		return errors.New("empty note")
	}
	return nil
}

func main() {
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{Logger: logger.Default.LogMode(logger.Silent)})
	if err != nil {
		log.Fatal(err)
	}
	db.Exec("DROP TABLE IF EXISTS notes")
	db.AutoMigrate(&Note{})

	note := Note{Text: "  hello  "}
	db.Create(&note)
	fmt.Printf("%q\n", note.Text)
	fmt.Println(db.Create(&Note{Text: "   "}).Error)

	db.Model(&Note{ID: note.ID}).UpdateColumn("text", "   ")
	var stored Note
	db.First(&stored, note.ID)
	fmt.Printf("after UpdateColumn: %q\n", stored.Text)

	db.Delete(&stored)
	var visible, total int64
	db.Model(&Note{}).Count(&visible)
	db.Unscoped().Model(&Note{}).Count(&total)
	fmt.Println("visible:", visible, "in table:", total)

	result := db.Delete(&Note{})
	fmt.Println(errors.Is(result.Error, gorm.ErrMissingWhereClause))
}
```

```text
"hello"
empty note
after UpdateColumn: "   "
visible: 0 in table: 1
true
```

- `UpdateColumn` bypasses hooks: an empty note got into the database.
- A deleted record stays in the table; `Unscoped` sees it.
- A unique index counts soft-deleted rows too: the name is not freed.

## Gotchas

- Reusing a `*gorm.DB` chain accumulates conditions; for branching take `Session(&gorm.Session{})`.
- By default every write runs in its own transaction; `SkipDefaultTransaction` turns it off.
- `Raw` and `Exec` do not apply the soft delete filter.
- `Find` into a struct (not a slice) without `Limit` reads all rows and takes one.
- Pool settings are set on `db.DB()`.

## Interview questions

<details>
<summary>What is an ORM?</summary>


Mapping tables to language types.


</details>

<details>
<summary>Why did `Updates` not write 0?</summary>


Zero struct fields are skipped.


</details>

<details>
<summary>`First` and `Find` with no rows?</summary>


An error and an empty result.


</details>

<details>
<summary>What is N+1 and how to solve it?</summary>


A query per item; `Preload` or `Joins`.


</details>

<details>
<summary>What does `DeletedAt` do?</summary>


Soft delete.


</details>

<details>
<summary>When are hooks not called?</summary>


`UpdateColumn`, `Raw`, `Exec`.


</details>

<details>
<summary>How to see the SQL?</summary>


The log, `Debug()`, `DryRun`.


</details>

<details>
<summary>How is deleting a whole table guarded?</summary>


`ErrMissingWhereClause`.


</details>

<details>
<summary>Where to configure the pool?</summary>


`db.DB()`.


</details>

<details>
<summary>Why not `AutoMigrate` in production?</summary>


No history or control; drops and renames are not done deliberately.


</details>

## Code review checklist

- Errors of all operations are checked.
- Zero values are written explicitly.
- Associations are loaded with `Preload`, not in a loop.
- Only `tx` is used in a transaction.
- Conditions are parameterised.

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Loading strategies in SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.en.md)

## Sources

- [Hooks](https://gorm.io/docs/hooks.html)
- [Delete: soft delete](https://gorm.io/docs/delete.html#Soft-Delete)
- [Method chaining and sessions](https://gorm.io/docs/method_chaining.html)
