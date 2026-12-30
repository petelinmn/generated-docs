---
title: "Zod"
lang: ru
track: javascript
kind: library
doc: overview
slug: zod
part: 2
levels: [1, 2, 3, 4, 5]
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-17
---

# Zod

🌐 **Русский** · [English](overview.en.md)

> Zod — библиотека описания и проверки данных во время выполнения: одна схема даёт и проверку, и тип TypeScript.

## Коротко

Данные из сети, файла или формы приходят «как есть», а типы TypeScript исчезают после компиляции. Zod описывает форму данных схемой, проверяет значение в момент выполнения и возвращает уже проверенный результат. Работает и в чистом JavaScript.

## Ключевые идеи

- Схема — значение: `z.object({ ... })`, из неё же выводится тип `z.infer`.
- `parse` бросает `ZodError`, `safeParse` возвращает результат с `success`.
- Объекты по умолчанию отбрасывают лишние ключи.
- `optional`, `nullable`, `default` различаются: это три разных случая.
- `transform`, `refine`, `pipe` добавляют преобразования и правила.
- Проверять нужно на границе системы, а не внутри.

## Минимальный пример

```js
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

console.log(User.parse({ name: "Ann", age: 30, email: "ann@example.com" }));

const bad = User.safeParse({ name: "", age: -1.5, email: "nope" });
console.log(bad.success);
console.log(bad.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
false
[ 'name: too_small', 'age: invalid_type', 'email: invalid_format' ]
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Проверка тела запроса, файла настроек, ответа внешнего API | zod |
| Данные уже типизированы и приходят от своего кода | обычные типы TypeScript |
| Описание формата для других языков | JSON Schema (zod умеет её генерировать) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схемы, `parse` и `safeParse`, объекты, необязательные поля, значения по умолчанию |
| [2. Продвинутая теория](advanced.ru.md) | преобразования, уточнения, объединения, коэрсия, ошибки и их форматирование, асинхронные проверки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript zod level 6` |

## Связанные материалы

- [12 · Промисы и async/await](../../modules/12-promises-and-async-await/overview.ru.md)
- [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md)
- Аналоги: [Python: Pydantic](../../../python/libraries/pydantic/overview.ru.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
- Рецепт: [конфигурация из окружения](../../recipes/config-from-env/overview.ru.md)
- Безопасность: [20 · Безопасность](../../modules/20-security/overview.ru.md)
- [TypeScript: Zod](../../../typescript/libraries/zod/overview.ru.md)
