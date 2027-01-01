---
title: "09 · Модель памяти и атомарные операции: базовая теория"
lang: ru
track: go-concurrency
kind: module
doc: basics
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Модель памяти и атомарные операции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [тестирование](../08-testing-concurrency/overview.ru.md), [общее состояние](../07-shared-state/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Одна горутина считает обработанные заказы, другая раз в секунду показывает число на экране. Кажется, что она увидит свежее значение, пусть и с опозданием. Язык этого не обещает. После модуля читатель умеет:

- определить, видна ли запись другой горутине;
- пользоваться атомарными счётчиками и флагами;
- отличить атомарность операции от верности алгоритма.

## Модель: доска и блокноты

У каждого сотрудника свой блокнот, а в коридоре общая доска. Сотрудник пишет сначала в блокнот и переносит на доску, когда удобно. Другой тоже переписывает себе с доски не сразу. Чтобы сведения точно дошли, нужно событие: «я всё перенёс, смотри» — и коллега, услышавший его.

Блокноты — это регистры и кеши процессора, а ещё перестановки, которые делает компилятор. Событие — операция синхронизации.

```mermaid
sequenceDiagram
  participant A as горутина A
  participant M as синхронизация
  participant B as горутина B
  A->>A: settings = …
  A->>M: ready.Store(true)
  M->>B: ready.Load() вернул true
  B->>B: читает settings
  Note over A,B: запись происходит раньше чтения
```

## Запись, которую не видно

```go
package main

import (
	"fmt"
	"sync/atomic"
	"time"
)

func main() {
	plain := 0
	var exact atomic.Int64
	go func() {
		for {
			plain++ // the compiler sees no reader in this goroutine
		}
	}()
	go func() {
		for {
			exact.Add(1)
		}
	}()
	time.Sleep(200 * time.Millisecond)
	fmt.Println("plain:", plain)
	fmt.Println("atomic has moved:", exact.Load() > 0)
}
```

```text
plain: 0
atomic has moved: true
```

За 200 мс горутина прошла цикл миллионы раз, а в памяти всё ещё 0. Компилятор видит, что внутри этой горутины `plain` никто не читает, и вправе не записывать промежуточные значения. Для одной горутины это незаметно, для двух — ошибка. Точно так же цикл `for !ready {}` с обычной переменной имеет право не заметить изменения никогда.

## Потерянные обновления

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

func main() {
	plain := 0
	var exact atomic.Int64
	var wg sync.WaitGroup
	for range 8 {
		wg.Go(func() {
			for range 1_000_000 {
				plain++ // read, add, write: three steps
				exact.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println("plain counter lost updates:", plain < 8_000_000)
	fmt.Println("atomic counter:", exact.Load())
}
```

```text
plain counter lost updates: true
atomic counter: 8000000
```

`plain++` — это чтение, сложение и запись. Две горутины прочитали 7, обе записали 8: одна продажа пропала. `Add` выполняет всё одним неделимым действием процессора.

## Публикация данных

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
)

type Settings struct{ Currency string }

var (
	settings *Settings // an ordinary variable
	ready    atomic.Bool
)

func main() {
	go func() {
		settings = &Settings{Currency: "EUR"} // 1
		ready.Store(true)                     // 2
	}()
	for !ready.Load() { // 3: sees the value written in 2
		runtime.Gosched()
	}
	fmt.Println(settings.Currency) // 4: 1 happens before it
}
```

```text
EUR
```

`settings` — обычная переменная, но программа верна:

1. В одной горутине порядок виден как написан: 1 раньше 2.
2. `Load` вернул значение, записанное `Store`: 2 раньше 3.
3. 3 раньше 4. Значит, 1 раньше 4, и `settings` видна полностью.

Такую связь называют **«происходит раньше»** (happens before). Её создают также отправка в канал и получение, `Unlock` и следующий `Lock`, запуск горутины, `WaitGroup`. Цикл здесь — для наглядности: в настоящем коде ждут канал.

## Когда использовать

**Подходит:** счётчики и метрики, флаг остановки, номера, максимум, снимок настроек.

**Не подходит, лучше взять другое:**

- меняются два связанных значения → [мьютекс](../07-shared-state/overview.ru.md);
- нужно дождаться события → канал: цикл с `Load` жжёт процессор.

| | Атомарная | Мьютекс | Канал |
|---|---|---|---|
| Защищает | одно значение | любой участок | передачу |
| Ждать | нельзя | да | да |
| Цена | единицы наносекунд | десятки | сотни |
| Легко ошибиться | да, в логике | меньше | меньше |

## Попробуйте сами

<details>
<summary>В `spin` добавьте в первый цикл вызов `time.Sleep(time.Millisecond)`. Что изменится?</summary>


Скорее всего, `plain` начнёт расти: вызов мешает компилятору убрать запись. Ошибка осталась, но спряталась — поэтому такие гонки и доживают до рабочей системы.


</details>

<details>
<summary>В `publish` поменяйте местами строки 1 и 2. Что может случиться?</summary>


Читатель увидит `ready`, но `settings` ещё `nil` — паника.


</details>

<details>
<summary>В `lost` запустите одну горутину вместо восьми. Потеряются ли обновления?</summary>


Нет: внутри одной горутины порядок строгий.


</details>

## Ошибки новичка

- ❌ «`int` пишется целиком, значит, безопасно» → ✅ гонка остаётся: запись может быть не видна.
- ❌ `n.Store(n.Load() + 1)` → ✅ `n.Add(1)`.
- ❌ Часть доступов атомарные, часть — обычные → ✅ тип `atomic.Int64` не даст ошибиться.
- ❌ `time.Sleep` вместо синхронизации → ✅ сон порядка не создаёт.

## Итоги

- Видимость создаёт синхронизация, а не время.
- Атомарный тип — для одного независимого значения.
- Всё, что записано до `Store`, видно после `Load`, вернувшего это значение.

**Дальше:** сервис завис и молчит — как узнать, где стоят горутины: [модуль 10](../10-debugging/overview.ru.md).

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Go Memory Model](https://go.dev/ref/mem)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
