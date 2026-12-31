---
title: "Exercises: 06 · GORM"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 06 · GORM

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Zero the stock

**Task:** write `stock = 0` to the product with identifier 7.

<details>
<summary>Solution</summary>


```go
db.Model(&Product{ID: 7}).Update("stock", 0)
// or: db.Model(&Product{ID: 7}).Select("stock").Updates(Product{Stock: 0})
```


</details>

## 2. Optional filters

**Task:** a search function by name and minimum price where each filter is optional.

<details>
<summary>Hint</summary>


Add `Where` conditionally.


</details>

<details>
<summary>Solution</summary>


```go
func search(db *gorm.DB, name string, minPrice *int) ([]Product, error) {
	q := db.Order("id")
	if name != "" {
		q = q.Where("name ILIKE ?", "%"+name+"%")
	}
	if minPrice != nil {
		q = q.Where("price >= ?", *minPrice)
	}
	var out []Product
	return out, q.Find(&out).Error
}
```


</details>

## 3. Uniqueness and soft delete

**Task:** allow creating a name again after a soft delete.

<details>
<summary>Solution</summary>


A partial unique index in a migration: `CREATE UNIQUE INDEX ON notes (name) WHERE deleted_at IS NULL`.


</details>
