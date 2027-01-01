---
title: "07 · Общее состояние: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 07-shared-state
part: 2
tags: [go, mutex, sync, singleflight, shared-state]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 07 · Общее состояние: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник

| Тип | Назначение | Особенность |
|---|---|---|
| `Mutex` | один участник | нулевое значение готово; не повторный |
| `RWMutex` | много читателей | нельзя повысить `RLock` до `Lock` |
| `WaitGroup` | ждать группу | `Go` с Go 1.25 |
| `Once`, `OnceFunc/Value/Values` | один раз | паника запоминается у `OnceValue` |
| `Cond` | ждать условия | `Wait` в цикле; чаще хватает канала |
| `Pool` | временные объекты | могут исчезнуть при сборке мусора |
| `Map` | ключи пишут один раз, читают часто | `any`, нет `len` |
| `singleflight.Group` | слияние одинаковых запросов | ошибка тоже общая |

## Как устроен мьютекс

Свободный мьютекс захватывается одной атомарной операцией. Если занят, горутина недолго крутится в цикле в расчёте на скорое освобождение, затем встаёт в очередь и засыпает, освобождая поток.

В **обычном** режиме проснувшаяся горутина соревнуется с вновь пришедшими и часто проигрывает: они уже на процессоре. Если кто-то ждёт дольше миллисекунды, мьютекс переходит в режим **голодания**: передаётся первому в очереди напрямую. Это честнее, но медленнее.

Мьютекс не помнит владельца: освободить может другая горутина. Отсюда нет повторного захвата и нет подсказки, кто держит.

## Порядок блокировок

```go
package main

import (
	"fmt"
	"sync"
)

type Account struct {
	ID      int
	mu      sync.Mutex
	Balance int
}

// Transfer locks the accounts in the order of ID, whatever the direction is.
func Transfer(from, to *Account, sum int) bool {
	if from.ID == to.ID {
		return false // the same mutex cannot be locked twice
	}
	first, second := from, to
	if first.ID > second.ID {
		first, second = second, first
	}
	first.mu.Lock()
	defer first.mu.Unlock()
	second.mu.Lock()
	defer second.mu.Unlock()
	if from.Balance < sum {
		return false
	}
	from.Balance -= sum
	to.Balance += sum
	return true
}

func main() {
	shop, bank := &Account{ID: 1, Balance: 1000}, &Account{ID: 2, Balance: 1000}
	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() { Transfer(shop, bank, 1) })
		wg.Go(func() { Transfer(bank, shop, 1) })
	}
	wg.Wait()
	fmt.Println("the sum is the same:", shop.Balance+bank.Balance)
}
```

```text
the sum is the same: 2000
```

Перевод с 1 на 2 и одновременно с 2 на 1: каждый взял свой первый мьютекс и ждёт чужой. Общий порядок по номеру исключает круг. Проверка на один и тот же счёт обязательна.

Если порядок задать нельзя, один мьютекс на оба объекта проще и надёжнее.

## Подвохи

Копия мьютекса:

```go
package main

import "sync"

type Stock struct {
	mu   sync.Mutex
	left int
}

func (s Stock) Take() { // a copy of Stock and of its mutex
	s.mu.Lock()
	defer s.mu.Unlock()
	s.left--
}

func main() {
	s := Stock{left: 5}
	s.Take()
	println(s.left)
}
```

```bash
go vet . 2>&1 | tail -1
```

```text
main.go:10:9: Take passes lock by value: demo/gcc07copy.Stock contains sync.Mutex
```

Остальные:

```go
package main

import (
	"fmt"
	"sync"
)

type Lazy struct {
	once sync.Once
	err  error
}

func main() {
	l := &Lazy{}
	attempts := 0
	connect := func() error {
		l.once.Do(func() {
			attempts++
			l.err = fmt.Errorf("attempt %d: no connection", attempts)
		})
		return l.err
	}
	connect()
	fmt.Println(connect(), "| no second attempt")

	value := sync.OnceValue(func() int { panic("bad settings") })
	for range 2 {
		func() {
			defer func() { fmt.Println("recovered:", recover()) }()
			value()
		}()
	}

	var mu sync.Mutex
	mu.Lock()
	fmt.Println("the mutex is not reentrant:", mu.TryLock())
}
```

```text
attempt 1: no connection | no second attempt
recovered: bad settings
recovered: bad settings
the mutex is not reentrant: false
```

- `Once` считает попытку сделанной и при ошибке. Для повторов при неудаче нужен мьютекс и флаг.
- Паника в `OnceValue` повторяется при каждом вызове.
- `TryLock` почти всегда признак неудачной схемы.
- Чтение `map` во время записи — не просто гонка: среда выполнения может остановить процесс с `fatal error`, который не перехватить.

## Вопросы с собеседований

<details>
<summary>Чем мьютекс отличается от канала?</summary>


Мьютекс защищает данные на месте, канал передаёт их и владение ими.


</details>

<details>
<summary>Нужна ли блокировка при чтении?</summary>


Да, если кто-то может писать одновременно.


</details>

<details>
<summary>Почему мьютекс в Go не повторный?</summary>


Повторный вход скрывает, что правило временно нарушено. Делят на внешний метод с блокировкой и внутренний без неё.


</details>

<details>
<summary>Когда `RWMutex` хуже `Mutex`?</summary>


При коротких чтениях на многих ядрах и при частых записях.


</details>

<details>
<summary>Что такое взаимная блокировка и как её избежать?</summary>


Круг ожидания. Единый порядок захвата, меньше вложенных блокировок.


</details>

<details>
<summary>Когда уместен `sync.Map`?</summary>


Ключ пишется один раз и читается многократно, либо горутины работают с разными ключами.


</details>

<details>
<summary>Чем опасен `singleflight`?</summary>


Общая ошибка и общая задержка: одна неудача достаётся всем, отмена первого — тоже, если не отвязать контекст.


</details>

<details>
<summary>Почему пул объектов не для соединений?</summary>


Сборщик мусора может удалить их в любой момент без закрытия.


</details>

<details>
<summary>Как защитить структуру от копирования?</summary>


Мьютекс в поле: `go vet` найдёт копирование.


</details>

<details>
<summary>Как не дать продать больше, чем есть, на трёх экземплярах сервиса?</summary>


Условное обновление в базе: `UPDATE … SET left = left - 1 WHERE left > 0`.


</details>

## Чек-лист code review

- Видно, какие поля защищает мьютекс.
- Проверка и изменение под одной блокировкой.
- Под ней нет сети, каналов и чужих функций.
- Ссылки на защищённые данные не выходят наружу.
- Вложенные блокировки берутся в одном порядке.
- Методы имеют получатель-указатель.
- Общая работа `singleflight` не зависит от контекста одного клиента.

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [sync](https://pkg.go.dev/sync)
- [internal/sync/mutex.go](https://go.dev/src/internal/sync/mutex.go)
- [singleflight](https://pkg.go.dev/golang.org/x/sync/singleflight)
