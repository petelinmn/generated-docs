---
title: "Упражнения: 06 · GORM"
lang: ru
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

# Упражнения: 06 · GORM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Обнулить остаток

**Задача:** запишите `stock = 0` товару с идентификатором 7.

<details>
<summary>Решение</summary>


```go
db.Model(&Product{ID: 7}).Update("stock", 0)
// or: db.Model(&Product{ID: 7}).Select("stock").Updates(Product{Stock: 0})
```


</details>

## 2. Необязательные фильтры

**Задача:** функция поиска по имени и минимальной цене, где каждый фильтр необязателен.

<details>
<summary>Подсказка</summary>


Добавляйте `Where` по условию.


</details>

<details>
<summary>Решение</summary>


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

## 3. Уникальность и мягкое удаление

**Задача:** разрешите заново создать имя после мягкого удаления.

<details>
<summary>Решение</summary>


Частичный уникальный индекс в миграции: `CREATE UNIQUE INDEX ON notes (name) WHERE deleted_at IS NULL`.


</details>
