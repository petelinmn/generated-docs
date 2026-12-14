---
title: "Бизнес-логика и гонки: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Бизнес-логика и гонки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** веб-приложение с базой данных · **Время:** ~1,5 ч

## Зачем это нужно

Интернет-магазин проверяет вход и экранирует вывод, но принимает цену из формы. Атакующий покупает ноутбук за рубль, не нарушив ни одного «технического» правила.

## Типичные злоупотребления

| Что | Пример | Защита |
|---|---|---|
| доверие к цене | цена в запросе | брать из базы |
| отрицательные значения | `qty = -2` | проверка диапазона |
| пропуск шага | вызов «доставить» без оплаты | проверка состояния заказа |
| повтор | один купон много раз | учёт использований |
| массовость | скупка билетов ботом | лимиты и правила |

## Состояния

Опиши допустимые переходы и отклоняй остальные:

```python
NEXT = {"new": {"paid", "cancelled"}, "paid": {"shipped"}, "shipped": set(), "cancelled": set()}

def can(current, target):
    return target in NEXT.get(current, set())

print(can("new", "paid"), can("new", "shipped"), can("shipped", "paid"))
```

```text
True False False
```

## Ошибки новичка

- ❌ Считать сумму в браузере и присылать на сервер → ✅ считать на сервере.
- ❌ Проверять только «тип число» → ✅ и диапазон.
- ❌ Полагаться на порядок страниц → ✅ проверять состояние в каждом запросе.

## Связанные материалы

- [Основы: проверка ввода](../01-security-basics/basics.ru.md)

## Источники

- [OWASP: Business Logic Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Business_Logic_Security_Cheat_Sheet.html)
- [MITRE: CWE-840 Business Logic Errors](https://cwe.mitre.org/data/definitions/840.html)
