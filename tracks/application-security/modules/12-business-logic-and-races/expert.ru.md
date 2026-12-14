---
title: "Бизнес-логика и гонки: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Бизнес-логика и гонки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Гонка возникает, когда между чтением и записью может вклиниться другой исполнитель. Атаки по HTTP сокращают разброс, отправляя запросы почти одновременно, поэтому даже окно в миллисекунды эксплуатируется.

```mermaid
sequenceDiagram
    participant A as Request A
    participant D as Database
    participant B as Request B
    A->>D: read balance 100
    B->>D: read balance 100
    A->>D: subtract 80
    B->>D: subtract 80
```

## Справочник

### Уровни изоляции и аномалии по стандарту SQL

| Уровень | Грязное чтение | Неповторяемое чтение | Фантомы |
|---|---|---|---|
| READ UNCOMMITTED | возможно | возможно | возможны |
| READ COMMITTED | нет | возможно | возможны |
| REPEATABLE READ | нет | нет | возможны |
| SERIALIZABLE | нет | нет | нет |

Реализации строже и различаются: в PostgreSQL `REPEATABLE READ` фантомов не даёт, но допускает write skew.

## Подвохи

### Переполнение

```csharp
int price = 500, qty = 8_589_935;
Console.WriteLine(unchecked(price * qty));
try { Console.WriteLine(checked(price * qty)); }
catch (OverflowException e) { Console.WriteLine(e.GetType().Name); }
```

```text
204
OverflowException
```

Четыре миллиарда превратились в 204. Ограничивай количество и используй `checked` или `decimal`.

### Деньги в float

```python
print(int("-5"), round(2.675, 2), 0.1 + 0.2 == 0.3)
```

```text
-5 2.67 False
```

Деньги считают в `Decimal` или целых копейках. А `int()` спокойно принимает отрицательные числа.

### Write skew

Два врача одновременно снимаются с дежурства: каждый видит, что второй остаётся. Изменяются разные строки, и проверка уровня строки не срабатывает. Нужен `SERIALIZABLE` или явная блокировка.

### Отмена и повтор

Возврат товара возвращает деньги, но не отнимает начисленные баллы. Проверяй обратные операции так же строго, как прямые.

## Компромиссы и альтернативы

- Пессимистичные блокировки просты, но дают очереди и взаимные блокировки.
- Оптимистичные не блокируют, но требуют повтора при конфликте.
- Очередь с одним потребителем на счёт упорядочивает операции, но делает ответ асинхронным.
- Жёсткие правила против ботов раздражают людей; нужны наблюдение и настройка.

## Вопросы с собеседований

**1. Что такое уязвимость бизнес-логики?**

<details><summary>Ответ</summary>

Возможность использовать законные функции так, что нарушаются правила предметной области.

</details>

**2. Почему сканеры их не находят?**

<details><summary>Ответ</summary>

Сканер не знает правил: технически запрос корректен.

</details>

**3. Что такое TOCTOU?**

<details><summary>Ответ</summary>

Состояние меняется между проверкой и использованием.

</details>

**4. Поможет ли `lock` в приложении?**

<details><summary>Ответ</summary>

Только в пределах одного процесса.

</details>

**5. Как не дать использовать купон дважды?**

<details><summary>Ответ</summary>

Уникальное ограничение на пару «купон, пользователь» или условный `UPDATE`.

</details>

**6. Что такое ключ идемпотентности?**

<details><summary>Ответ</summary>

Идентификатор операции, по которому повтор не выполняется заново.

</details>

**7. Что такое write skew?**

<details><summary>Ответ</summary>

Две транзакции читают общее условие и меняют разные строки, вместе нарушая инвариант.

</details>

**8. Где хранить деньги?**

<details><summary>Ответ</summary>

В десятичном типе или целых минимальных единицах вместе с валютой.

</details>

**9. Как тестировать гонки?**

<details><summary>Ответ</summary>

Параллельными запросами или управляемой синхронизацией, как барьер, и проверкой инварианта.

</details>

**10. Как защититься от скупки ботами?**

<details><summary>Ответ</summary>

Лимиты на пользователя и платёжное средство, очереди, проверки и наблюдение за аномалиями.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| остаток | условный `UPDATE` и `CHECK` |
| однократность | уникальный индекс |
| повторы | ключ идемпотентности |
| порядок шагов | таблица переходов |
| числа | диапазоны, `checked`, `Decimal` |

## Связанные материалы

- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Платёжная система](../../../system-design/recipes/payment-system/overview.ru.md)

## Источники

- [PortSwigger: Race conditions](https://portswigger.net/web-security/race-conditions)
- [C#: checked and unchecked](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/checked-and-unchecked)
