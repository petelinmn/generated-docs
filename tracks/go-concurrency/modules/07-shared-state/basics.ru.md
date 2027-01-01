---
title: "07 · Общее состояние: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Общее состояние: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [обратное давление](../06-backpressure/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

На складе пять чашек, покупают сто человек сразу. Без защиты продадут больше, чем есть. После модуля читатель умеет:

- увидеть гонку в коде;
- защитить данные мьютексом;
- держать блокировку коротко и не выпускать данные наружу.

## Модель: примерочная с одним ключом

Ключ один. Кто взял — зашёл и закрылся, остальные ждут у двери. Зашёл, сделал дело, вернул ключ. **Мьютекс** (mutex) — такой ключ: `Lock` берёт, `Unlock` возвращает.

Ключ работает, только если им пользуются **все**. Один человек, зашедший через окно, ломает договорённость.

```mermaid
sequenceDiagram
  participant A as Анна
  participant S as склад: 1 чашка
  participant B as Борис
  A->>S: есть чашка? да
  B->>S: есть чашка? да
  A->>S: забрать, осталось 0
  B->>S: забрать, осталось -1
```

## Гонка

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
	"sync/atomic"
)

func main() {
	left := 5
	var sold atomic.Int64
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			if left > 0 { // check
				runtime.Gosched() // another goroutine runs here
				left--            // and then act
				sold.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("sold more than there was:", sold.Load() > 5)
}
```

```text
sold more than there was: true
```

Между проверкой и уменьшением вклинилась другая горутина: она тоже увидела `left > 0`. Вызов `runtime.Gosched` лишь делает ошибку частой; без него она проявится реже, но под нагрузкой — обязательно.

Такой дефект ищут детектором гонок: `go test -race`. О нём — в модуле 08.

## Защита правила

```go
package main

import (
	"errors"
	"fmt"
	"maps"
	"sync"
)

var ErrNotEnough = errors.New("not enough")

type Stock struct {
	mu    sync.Mutex // protects items
	items map[string]int
}

func (s *Stock) Reserve(order map[string]int) error {
	s.mu.Lock()
	defer s.mu.Unlock()
	for product, count := range order {
		if s.items[product] < count {
			return fmt.Errorf("%s: %w", product, ErrNotEnough)
		}
	}
	for product, count := range order { // nobody has changed the stock since the check
		s.items[product] -= count
	}
	return nil
}

func (s *Stock) All() map[string]int {
	s.mu.Lock()
	defer s.mu.Unlock()
	return maps.Clone(s.items) // a copy: the map itself must not leave the lock
}

func main() {
	stock := &Stock{items: map[string]int{"tea": 3, "cup": 1}}
	fmt.Println(stock.Reserve(map[string]int{"tea": 1, "cup": 2}))
	fmt.Println(stock.Reserve(map[string]int{"tea": 2, "cup": 1}))
	fmt.Println(stock.All())
}
```

```text
cup: not enough
<nil>
map[cup:0 tea:1]
```

- Правило: заказ резервируется целиком или никак, остаток не отрицателен. Проверка и изменение **обеих** строк стоят под одной блокировкой.
- `defer s.mu.Unlock()` сработает при любом выходе.
- `mu` записан рядом с данными, которые защищает, и не виден снаружи.
- `All` возвращает копию. Отдай он сам `map`, вызывающий читал бы его без блокировки.

## Держать коротко

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

type Prices struct {
	mu    sync.Mutex
	items map[string]int
}

func load(name string) int {
	time.Sleep(20 * time.Millisecond) // the network
	return len(name) * 100
}

func (p *Prices) Update(name string) {
	price := load(name) // slow work without the lock
	p.mu.Lock()
	p.items[name] = price // the lock is held for nanoseconds
	p.mu.Unlock()
}

func main() {
	prices := &Prices{items: map[string]int{}}
	start := time.Now()
	var wg sync.WaitGroup
	for _, name := range []string{"tea", "cup", "jam", "honey", "sugar"} {
		wg.Go(func() { prices.Update(name) })
	}
	wg.Wait()
	fmt.Println(prices.items)
	fmt.Println("not one by one:", time.Since(start) < 80*time.Millisecond)
}
```

```text
map[cup:300 honey:500 jam:300 sugar:500 tea:300]
not one by one: true
```

Сеть — до блокировки, под ней — только запись. Если перенести `load` под `Lock`, пять обновлений пойдут по очереди.

## Когда использовать

**Подходит:** кеши, счётчики, таблицы в памяти, состояние объекта.

**Не подходит, лучше взять другое:**

- данные переходят от горутины к горутине → [канал](../02-channel-patterns/overview.ru.md);
- одно число → атомарная переменная;
- состояние общее для нескольких экземпляров сервиса → транзакция в базе: мьютекс действует в одном процессе.

| | Мьютекс | Канал | Атомарная операция |
|---|---|---|---|
| Защищает | любое число полей | передаёт владение | одно значение |
| Цена без соперничества | десятки наносекунд | сотни | единицы |
| Опасность | взаимная блокировка | утечка горутины | неверная логика из нескольких шагов |

## Попробуйте сами

<details>
<summary>В `race` уберите `runtime.Gosched()`. Исчезнет ли ошибка?</summary>


Часто вывод станет `false`, но гонка останется: результат зависит от удачи.


</details>

<details>
<summary>В `atomicity` разделите проверку и списание на два метода со своими блокировками. Что сломается?</summary>


Между ними другой заказ заберёт товар, и остаток станет отрицательным. Каждый метод верен, вместе — нет.


</details>

<details>
<summary>Вызовите `All` внутри `Reserve`. Что произойдёт?</summary>


Взаимная блокировка: мьютекс Go нельзя захватить повторно.


</details>

## Ошибки новичка

- ❌ Блокировка только при записи → ✅ при чтении тоже.
- ❌ Получатель-значение `func (s Stock)` → ✅ указатель: иначе копируется и мьютекс.
- ❌ Запрос в сеть под блокировкой → ✅ до или после.
- ❌ Вернуть `map` или срез из-под блокировки → ✅ вернуть копию.

## Итоги

- Гонка возникает между проверкой и действием.
- Мьютекс защищает правило целиком и стоит рядом с данными.
- Под блокировкой — короткая работа без ожиданий.

**Дальше:** как доказать тестом, что такой код верен, — [модуль 08](../08-testing-concurrency/overview.ru.md).

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [sync](https://pkg.go.dev/sync)
- [Go Wiki: Mutex or channel](https://go.dev/wiki/MutexOrChannel)
- [Introducing the Go Race Detector](https://go.dev/blog/race-detector)
