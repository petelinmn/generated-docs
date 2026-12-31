---
title: "06 · GORM: экспертная теория"
lang: ru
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

# 06 · GORM: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Хуки и мягкое удаление

Методы `BeforeSave`, `AfterCreate` и другие вызываются GORM. Поле `gorm.DeletedAt` превращает `Delete` в `UPDATE`, а все запросы начинают фильтровать удалённые строки.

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

- `UpdateColumn` обходит хуки: в базе оказалась пустая заметка.
- Удалённая запись остаётся в таблице; `Unscoped` её видит.
- Уникальный индекс учитывает и мягко удалённые строки: имя не освобождается.

## Подвохи

- Переиспользование цепочки `*gorm.DB` накапливает условия; для ветвления берут `Session(&gorm.Session{})`.
- По умолчанию каждая запись выполняется в отдельной транзакции; `SkipDefaultTransaction` отключает это.
- `Raw` и `Exec` не применяют фильтр мягкого удаления.
- `Find` в структуру (не срез) без `Limit` читает все строки и берёт одну.
- Настройки пула задают у `db.DB()`.

## Вопросы с собеседований

<details>
<summary>Что такое ORM?</summary>


Отображение таблиц на типы языка.


</details>

<details>
<summary>Почему `Updates` не записал 0?</summary>


Нулевые поля структуры пропускаются.


</details>

<details>
<summary>`First` и `Find` при отсутствии строк?</summary>


Ошибка и пустой результат.


</details>

<details>
<summary>Что такое N+1 и как решить?</summary>


Запрос на каждый элемент; `Preload` или `Joins`.


</details>

<details>
<summary>Что делает `DeletedAt`?</summary>


Мягкое удаление.


</details>

<details>
<summary>Когда хуки не вызываются?</summary>


`UpdateColumn`, `Raw`, `Exec`.


</details>

<details>
<summary>Как увидеть SQL?</summary>


Журнал, `Debug()`, `DryRun`.


</details>

<details>
<summary>Как защищает от удаления всей таблицы?</summary>


`ErrMissingWhereClause`.


</details>

<details>
<summary>Где настраивать пул?</summary>


`db.DB()`.


</details>

<details>
<summary>Почему не `AutoMigrate` в production?</summary>


Нет истории и контроля; удаления и переименования не выполняются осознанно.


</details>

## Чек-лист code review

- Ошибки всех операций проверяются.
- Нулевые значения записываются явно.
- Связи загружаются `Preload`, а не в цикле.
- В транзакции используется только `tx`.
- Условия параметризованы.

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Стратегии загрузки в SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [Hooks](https://gorm.io/docs/hooks.html)
- [Delete: soft delete](https://gorm.io/docs/delete.html#Soft-Delete)
- [Method chaining and sessions](https://gorm.io/docs/method_chaining.html)
