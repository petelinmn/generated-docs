---
title: "08 · Тестирование конкурентного кода: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 08-testing-concurrency
part: 2
tags: [go, synctest, race-detector, testing, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование конкурентного кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник synctest

| Вызов | Что делает |
|---|---|
| `synctest.Test(t, fn)` | выполняет `fn` в новом пузыре, ждёт выхода всех горутин |
| `synctest.Wait()` | ждёт, пока все остальные горутины надёжно заблокируются |
| `synctest.Sleep(d)` | `time.Sleep(d)` и `Wait` вместе, с Go 1.27 |

Начало отсчёта — полночь UTC 1 января 2000 года. Функции `T.Run`, `T.Parallel` и `T.Deadline` внутри пузыря вызывать нельзя.

## Что значит «надёжно заблокирована»

Горутина заблокирована **надёжно** (durably), если разбудить её может только горутина того же пузыря.

| Надёжно | Ненадёжно |
|---|---|
| отправка и чтение канала, созданного в пузыре | `sync.Mutex`, `RWMutex` |
| `select` из таких каналов | сетевой и файловый ввод-вывод |
| `time.Sleep`, `sync.Cond.Wait` | системные вызовы, cgo |
| `WaitGroup.Wait`, если группа из пузыря | канал, созданный снаружи |

Если все заблокированы надёжно и есть таймер — время прыгает. Если таймера нет — взаимная блокировка, тест падает. Если хоть одна ждёт ненадёжно — пузырь ждёт настоящего события.

```go
package shop

import (
	"sync"
	"testing"
	"testing/synctest"
	"time"
)

func TestStartTime(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		t.Log(time.Now().UTC())
	})
}

func TestMutexIsNotDurable(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		var mu sync.Mutex
		mu.Lock()
		go func() {
			mu.Lock() // the bubble does not count this as durable waiting
			mu.Unlock()
		}()
		start := time.Now()
		time.AfterFunc(0, mu.Unlock)
		time.Sleep(time.Second)
		t.Log("slept", time.Since(start))
	})
}
```

```bash
go test -v .
```

```text
    gotcha_test.go:12: 2000-01-01 00:00:00 +0000 UTC
--- PASS: TestStartTime (0.00s)
    gotcha_test.go:27: slept 1s
--- PASS: TestMutexIsNotDurable (0.00s)
PASS
ok  	demo/gcc08g	0.3s
```

Спящая горутина, оставшаяся после выхода функции теста, — тоже ошибка: часы остановлены, и она не проснётся.

Мьютекс исключён намеренно: его держат недолго, и чужая горутина вне пузыря может владеть общей блокировкой.

## Как работает детектор гонок

Компилятор вставляет вызов перед каждым обращением к памяти. Библиотека (ThreadSanitizer) хранит для каждой горутины векторные часы и для каждой ячейки — последние обращения. Если два обращения не упорядочены и одно из них запись, это гонка — даже если они произошли не одновременно.

- Память растёт в 5–10 раз, время — в 2–20 раз (данные документации).
- Ложных срабатываний для обычного кода Go нет: каждое сообщение — ошибка.
- Логическую гонку он не видит: две блокировки по отдельности верны, а остаток отрицателен ([модуль 07](../07-shared-state/overview.ru.md)).
- Предел — 8128 одновременно живых горутин.

## Вопросы с собеседований

<details>
<summary>Почему `time.Sleep` в тесте плох?</summary>


Он либо слишком долог, либо на занятой машине недостаточен.


</details>

<details>
<summary>Как `synctest` понимает, что можно перевести часы?</summary>


Все горутины пузыря надёжно заблокированы.


</details>

<details>
<summary>Зачем `Wait`, если есть `Sleep` внутри пузыря?</summary>


После `Sleep` одновременно просыпаются несколько горутин; `Wait` даёт остальным закончить.


</details>

<details>
<summary>Детектор ничего не нашёл. Гонок нет?</summary>


Нет на выполненных путях этого запуска.


</details>

<details>
<summary>Можно ли выпустить сервис с `-race`?</summary>


На один экземпляр с частью нагрузки — да, ценой памяти и скорости. Повсеместно — нет.


</details>

<details>
<summary>Как проверить, что горутина не утекла?</summary>


Пузырь `synctest`, библиотека goleak или профиль горутин.


</details>

<details>
<summary>Почему мьютекс не считается надёжным ожиданием?</summary>


Он может быть общим с кодом вне пузыря, и ждут его обычно мгновения.


</details>

<details>
<summary>Как проверить редкое чередование?</summary>


Остановить участника на канале в нужном месте и выполнить второго.


</details>

<details>
<summary>Чем логическая гонка отличается от гонки данных?</summary>


Доступ защищён, но решение принято по устаревшей проверке.


</details>

<details>
<summary>Как тестировать код с настоящим сокетом?</summary>


Соединение в памяти (`net.Pipe`, `NewTestServer`) либо ожидание условия с пределом времени.


</details>

## Чек-лист code review

- В тестах нет `Sleep` для ожидания горутин вне пузыря.
- Тест завершает все свои горутины.
- Для структур с блокировками есть параллельный тест свойства.
- Сборка запускает `-race`.
- Опасные чередования имеют отдельные тесты.
- `t.Fatal` вызывается только из горутины теста.

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: тестирование](../../../golang/modules/07-testing/overview.ru.md)
- [Go: веб-разработка — тестирование](../../../go-web/modules/09-testing/overview.ru.md)

## Источники

- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
- [Go 1.27 Release Notes](https://go.dev/doc/go1.27)
