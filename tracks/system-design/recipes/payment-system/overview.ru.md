---
title: "Проектирование платёжной системы"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: payment-system
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Проектирование платёжной системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как спроектировать приём платежей: идемпотентность, двойная запись, неизвестный исход и сверка.

## Ключевые идеи

- Корректность важнее скорости.
- Деньги — целые минимальные единицы.
- Ключ идемпотентности на каждом шаге.
- Леджер только пополняется.
- Таймаут — это «неизвестно».
- Сверка обязательна.

## Минимальный пример

```csharp
var ledger = new Ledger();
ledger.Transfer("deposit", "bank", "ann", 1_000, allowOverdraft: true);
ledger.Transfer("t1", "ann", "shop", 300);
```

## Когда применять, а когда нет

- ✅ Деньги, баллы, остатки, требующие аудита.
- ❌ Своя обработка карт, когда есть провайдер.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, идемпотентность, леджер |
| [2. Продвинутая теория](advanced.ru.md) | схема, состояния, неизвестный исход |
| [3. Экспертная теория](expert.ru.md) | сверка, масштаб, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex02_Ledger.cs) |
| 6. Тесты | [code/Tests](code/Tests/PaymentTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [распределённые транзакции](../../modules/10-distributed-transactions/overview.ru.md)
- Рядом: [бронирование билетов](../ticket-booking/overview.ru.md), [файловое хранилище](../file-storage/overview.ru.md)
- Безопасность приложений: [Бизнес-логика и гонки](../../../application-security/modules/12-business-logic-and-races/overview.ru.md)
