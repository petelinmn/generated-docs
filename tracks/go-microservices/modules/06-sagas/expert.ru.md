---
title: "06 · Саги: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 06 · Саги: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Отмена обогнала действие

Заказы отправили `Reserve`, не дождались ответа и послали `Release`. Первый запрос застрял в сети и пришёл **после** отмены. Наивный склад отложит чай для отменённого заказа — навсегда.

```go
package main

import "fmt"

type Stock struct {
	left     int
	reserved map[int]int  // order → count
	released map[int]bool // orders whose reservation was cancelled
}

func (s *Stock) Reserve(order, count int) string {
	if s.released[order] {
		return "ignored: the order is already cancelled"
	}
	if _, ok := s.reserved[order]; ok {
		return "already reserved"
	}
	s.left -= count
	s.reserved[order] = count
	return "reserved"
}

func (s *Stock) Release(order int) string {
	if s.released[order] {
		return "already released"
	}
	s.released[order] = true // remember even if there was no reservation yet
	s.left += s.reserved[order]
	delete(s.reserved, order)
	return "released"
}

func main() {
	stock := &Stock{left: 10, reserved: map[int]int{}, released: map[int]bool{}}
	fmt.Println(stock.Reserve(1001, 2), "/", stock.Reserve(1001, 2), "/", stock.Release(1001), "/", stock.Release(1001))
	fmt.Println(stock.Release(1002), "/", stock.Reserve(1002, 3)) // the cancellation came first
	fmt.Println("left:", stock.left)
}
```

```text
reserved / already reserved / released / already released
released / ignored: the order is already cancelled
left: 10
```

Склад запоминает отмену, даже если резерва не было, и поздний резерв отклоняет. Такая запись называется **пустой компенсацией** (tombstone).

## Видно недоделанное

У саги нет изоляции: между шагами другие видят промежуточное состояние. Приёмы:

| Приём | Как |
|---|---|
| смысловая блокировка | статус «оформляется»: отменить и изменить такой заказ нельзя |
| переставить шаги | опасное — позже |
| резерв вместо списания | «отложено 2», а не «осталось 8» |
| перечитать перед шагом | цена не изменилась? |
| холд в банке | заморозить сумму, списать после отгрузки |

Последние два снимают большую часть бед: вместо «сделать и отменить» — «придержать, затем подтвердить». Схема «попробовать — подтвердить — отменить» называется TCC. У холда обязательно есть срок: забытый освободится сам.

## Срок саги

Сага, которая ждёт вечно, держит чай. У каждого состояния — предельное время: «оплата не пришла за 30 минут → отменить». Поздний ответ банка после отмены обрабатывают тоже: вернуть деньги.

## Готовый движок

Temporal, DBOS и Restate записывают каждый выполненный шаг и после падения проигрывают функцию заново, подставляя прежние результаты. Сага выглядит обычной функцией Go с `defer` для отмен; ожидание на неделю — одна строка.

Цена: сервер и его база, правило детерминизма (в сценарии нельзя читать время и случайные числа напрямую), версии запущенных сценариев. Своя таблица переходов хороша до пяти-шести шагов; дальше движок дешевле.

## Менять сагу на ходу

В базе лежат незаконченные саги прежней версии. Новое состояние добавить просто. Убрать — только когда в нём нет ни одной саги. Большая перемена: номер версии в строке, новые саги идут по новой таблице, старые доживают.

## Что наблюдать

- число саг в каждом состоянии и возраст старейшей;
- доля отменённых с причиной;
- число попыток: рост — сосед болен;
- суточная сверка: оплачено в банке = завершено у нас.

Сверка находит то, чего «не может быть», и это всегда случается.

## Подвохи

- **Поворотный шаг в начале:** после него отказать нельзя, а остальные шаги отказать могут.
- **Отмена зависит от данных, которых уже нет:** сохраняйте в саге всё, что понадобится.
- **Вложенные саги** трудно отлаживать: лучше один дирижёр.
- **Две саги на один заказ:** первичный ключ по номеру заказа это запрещает.
- **Человек — тоже участник:** нужны кнопки «повторить» и «отменить вручную».

## Вопросы с собеседований

<details>
<summary>Чем сага отличается от транзакции?</summary>


Нет изоляции и отката: промежуточное видно, отмена — новое действие.


</details>

<details>
<summary>Банк не ответил. Что делает сага?</summary>


Повторяет с тем же ключом или спрашивает состояние; не отменяет вслепую.


</details>

<details>
<summary>Почему состояние пишут после вызова?</summary>


Иначе при падении шаг будет считаться сделанным.


</details>

<details>
<summary>Что, если отмена не удаётся?</summary>


Повторять с растущей паузой, оповестить человека.


</details>

<details>
<summary>Что такое поворотный шаг?</summary>


После него сага только идёт вперёд.


</details>

<details>
<summary>Когда хореография хуже?</summary>


Когда шагов много: порядок нигде не виден целиком.


</details>

<details>
<summary>Как бороться с отсутствием изоляции?</summary>


Статусами, резервами, порядком шагов, перепроверкой.


</details>

<details>
<summary>Отмена пришла раньше действия. Что делать?</summary>


Запомнить её и отклонить опоздавшее действие.


</details>

<details>
<summary>Как найти застрявшие саги?</summary>


По возрасту в состоянии; оповещение.


</details>

<details>
<summary>Когда брать Temporal?</summary>


Много шагов, долгие ожидания, несколько таких процессов.


</details>

## Чек-лист code review

- У каждого шага до поворотного есть отмена.
- Все вызовы идемпотентны, ключ передан.
- Таймаут не считается отказом.
- Состояние записывается после вызова.
- У состояний есть предельный срок.
- Застрявшие саги видны и управляемы.

## Связанные материалы

- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Устойчивость](../07-resilience/overview.ru.md)
- [Саги и согласованность](../../../microservices/modules/07-sagas-and-consistency/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Temporal: Go SDK](https://docs.temporal.io/develop/go)
- [Sagas, Garcia-Molina and Salem, 1987](https://www.cs.cornell.edu/andru/cs711/2002fa/reading/sagas.pdf)
- [Azure: Saga design pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
