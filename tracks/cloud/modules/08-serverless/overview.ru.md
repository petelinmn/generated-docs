---
title: "08 · Serverless"
lang: ru
track: cloud
kind: module
doc: overview
slug: 08-serverless
part: 2
levels: [1, 2, 3, 4]
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-07
---

# 08 · Serverless

🌐 **Русский** · [English](overview.en.md)

> Serverless — это модель, в которой вы пишете обработчики событий, а платформа запускает их, масштабирует и (в соответствующих планах) берёт деньги за фактическую работу.

## Коротко

В Azure это прежде всего Azure Functions и их расширение Durable Functions для долгих процессов. Код функции в модуле скомпилирован; среда Functions не запускалась, а поведение повторов и replay показано моделями.

## Ключевые идеи

- У функции ровно один триггер и сколько угодно привязок.
- Повторы встроены, значит обработчик идемпотентен.
- Холодный старт — цена масштабирования с нуля.
- Оркестратор Durable должен быть детерминированным.
- In-process модель .NET снята с поддержки: используйте isolated worker.

## Минимальный пример

```csharp
[Function("Process")]
public void Process([QueueTrigger("orders")] string orderId) => Handle(orderId);
```

## Когда использовать и когда нет

| Подходит | Не подходит |
|---|---|
| Реакция на события, интеграции, расписания | постоянная высокая равномерная нагрузка |
| Всплески и долгие простои | долгие вычисления в одном вызове |
| Клей между сервисами | жёсткие требования к задержке первого запроса (без прогрева) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | триггеры и привязки, код функций, планы |
| [2. Продвинутая теория](advanced.ru.md) | повторы и poison-очередь, холодный старт, Durable Functions |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 08-serverless level 5` |
| 6. Тесты | пока не создан — `/learn cloud 08-serverless level 6` |

## Связанные материалы

- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [07 · Обмен сообщениями](../../modules/07-messaging/overview.ru.md)
- [Фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Облака: наблюдаемость](../12-observability/overview.ru.md)
