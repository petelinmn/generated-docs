---
title: "Бизнес-логика и гонки"
lang: ru
track: application-security
kind: module
doc: overview
slug: 12-business-logic-and-races
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Бизнес-логика и гонки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Уязвимость бизнес-логики — это когда программа делает ровно то, что в ней написано, но правила можно обмануть: отрицательное количество, пропущенный шаг, повтор купона. Гонки добавляют время: два запроса одновременно проходят одну проверку.

## Ключевые идеи

- Цены, скидки и права вычисляет сервер.
- Проверяй диапазоны и порядок шагов.
- Проверка и изменение должны быть атомарными.
- Повтор запроса не должен повторять действие.
- Сканеры такие ошибки почти не находят: нужны модель угроз и тесты.

## Минимальный пример

```python
PRICES = {"tea": 500}

def total(cart):
    return sum(PRICES[name] * qty for name, qty in cart)

print(total([("tea", 2)]))
print(total([("tea", 3), ("tea", -2)]))
```

```text
1000
500
```

Отрицательное количество уменьшило сумму.

## Когда применять, а когда нет

- ✅ Везде, где есть деньги, лимиты, баллы, запасы или права.
- ❌ Не рассчитывай, что интерфейс не даст отправить «невозможный» запрос.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | злоупотребление функциями, проверка правил на сервере |
| [2. Продвинутая теория](advanced.ru.md) | гонки, атомарные операции, идемпотентность |
| [3. Экспертная теория](expert.ru.md) | уровни изоляции, переполнение, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 12-business-logic-and-races level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 12-business-logic-and-races level 6` |

## Связанные материалы

- Пререквизиты: [05 · Контроль доступа](../05-access-control/overview.ru.md), [11 · Безопасность API](../11-api-security/overview.ru.md)
- Конкурентность: [C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- Пример системы: [платежи](../../../system-design/recipes/payment-system/overview.ru.md)
- Следующий шаг: [13 · Логи и обработка ошибок](../13-logging-and-errors/overview.ru.md)
