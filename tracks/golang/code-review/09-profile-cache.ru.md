---
title: "09 · Кэш профилей"
lang: ru
track: golang
kind: code-review
doc: task
slug: 09-profile-cache
part: 3
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 09 · Кэш профилей 🔴

🌐 **Русский** · [English](09-profile-cache.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Кэш перед медленным хранилищем. Требования:

- Безопасен при одновременном использовании.
- Один ключ загружается один раз, даже если его запросили одновременно.
- Медленная загрузка одного ключа не задерживает обращения к другим.
- Ошибка не кэшируется.
- `Len` показывает число записей.

## Код

`profilecache.go`:

```go
package profilecache

import "sync"

type Cache struct {
	mu    sync.Mutex
	items map[string]string
	load  func(string) (string, error)
}

func New(load func(string) (string, error)) *Cache {
	return &Cache{items: map[string]string{}, load: load}
}

func (c *Cache) Get(key string) (string, error) {
	c.mu.Lock()
	value, ok := c.items[key]
	c.mu.Unlock()
	if ok {
		return value, nil
	}

	value, err := c.load(key)

	c.mu.Lock()
	c.items[key] = value
	c.mu.Unlock()
	return value, err
}

func (c Cache) Len() int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return len(c.items)
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 1 блокер и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 23 · важно · одновременные промахи загружают по разу каждый**

Между проверкой и записью блокировка отпущена, и все ожидающие видят пустой кэш. Держать общий мьютекс во время загрузки нельзя: он остановит другие ключи. Нужна запись на ключ с `sync.Once` (или `singleflight`).

**Комментарий к PR:** «Stampede: нужен `sync.Once` на ключ»

</details>

<details><summary>Проблема 2</summary>

**Строка 26 · блокер · ошибка кэшируется как пустое значение**

Значение записывается до проверки `err`. Следующие обращения получают `""` и `nil`: профиль «пустой» навсегда. Записывай только при `err == nil`.

**Комментарий к PR:** «Блокер: сбой превращается в пустой профиль»

</details>

<details><summary>Проблема 3</summary>

**Строка 31 · важно · получатель по значению копирует мьютекс**

Блокируется копия мьютекса, поэтому от параллельной записи в карту она не защищает. `go vet` сообщает об этом. Сделай получатель указателем: `(c *Cache)`.

**Комментарий к PR:** «`go vet`: passes lock by value — нужен `*Cache`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 17.** Чтение карты под мьютексом с немедленным освобождением безопасно само по себе: строки неизменяемы, и полученное значение не изменится. Проблема в том, что происходит после.

</details>

<details><summary>Замечания вне счёта</summary>

Кэш не ограничен по размеру и времени. `load` не получает `context`. `sync.RWMutex` дал бы параллельные чтения, но только после измерения.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/profilecache/profilecache.go](code/fixed/profilecache/profilecache.go), [code/tests/profilecache/profilecache_test.go](code/tests/profilecache/profilecache_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/profilecache
```

</details>

<details><summary>Связанные материалы</summary>

- [10 · Синхронизация и context](../modules/10-synchronization-and-context/overview.ru.md)
- [16 · Планировщик и модель памяти](../modules/16-scheduler-and-memory-model/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [sync.Once](https://pkg.go.dev/sync#Once)
- [sync.Mutex](https://pkg.go.dev/sync#Mutex)
- [go vet: copylocks](https://pkg.go.dev/golang.org/x/tools/go/analysis/passes/copylock)

</details>
