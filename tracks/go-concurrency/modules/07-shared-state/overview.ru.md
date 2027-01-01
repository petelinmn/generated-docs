---
title: "07 · Общее состояние"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 07-shared-state
part: 2
levels: [1, 2, 3, 4]
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Общее состояние

🌐 **Русский** · [English](overview.en.md)

> Если память меняют несколько горутин, доступ к ней нужно упорядочить. Мьютекс делает проверку и изменение одним действием.

## Коротко

Модуль о защите общих данных и о готовых средствах пакета `sync`.

## Ключевые идеи

- Гонка — одновременный доступ к памяти, где хотя бы один пишет.
- Мьютекс защищает правило о данных, а не отдельную переменную.
- Под блокировкой не ждут сеть и не вызывают чужой код.
- `OnceValue` — однократная подготовка, `singleflight` — один запрос на всех ждущих.
- Несколько мьютексов захватывают всегда в одном порядке.

## Минимальный пример

```go
package main

import (
	"fmt"
	"sync"
)

type Stock struct {
	mu   sync.Mutex
	left int
}

func (s *Stock) Take() bool {
	s.mu.Lock()
	defer s.mu.Unlock()
	if s.left == 0 {
		return false
	}
	s.left--
	return true
}

func main() {
	stock := &Stock{left: 5}
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() { stock.Take() })
	}
	wg.Wait()
	fmt.Println("left:", stock.left)
}
```

```text
left: 0
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| счётчик, флаг | атомарная переменная |
| несколько связанных полей | мьютекс |
| передача владения данными | канал |
| данные не меняются после создания | защита не нужна |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | гонка, мьютекс, защита инварианта |
| [2. Продвинутая теория](advanced.ru.md) | `RWMutex`, `Once`, `Pool`, `singleflight`, кеш |
| [3. Экспертная теория](expert.ru.md) | справочник `sync`, устройство мьютекса, порядок блокировок, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 07-shared-state level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 07-shared-state level 6` |

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
