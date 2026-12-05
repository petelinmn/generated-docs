---
title: "Zod"
lang: ru
track: typescript
kind: library
doc: overview
slug: zod
part: 2
levels: [1, 2, 3, 4]
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod

🌐 **Русский** · [English](overview.en.md)

> Zod — библиотека описания и проверки данных во время выполнения; в TypeScript одна схема даёт и проверку, и тип.

## Коротко

Типы TypeScript стираются при компиляции, а данные из сети, файла и `JSON.parse` приходят «как есть». Zod описывает форму данных схемой, проверяет значение при выполнении и возвращает его уже с точным типом. Схема остаётся единственным источником правды: тип выводится из неё командой `z.infer`, а не пишется второй раз вручную. Материал про TypeScript; о рантайме, преобразованиях и ошибках см. [Zod в треке JavaScript](../../../javascript/libraries/zod/overview.ru.md).

## Ключевые идеи

- `type User = z.infer<typeof User>` — тип выводится из схемы.
- `safeParse` возвращает объединение, которое сужается по `success`.
- `z.input` и `z.output` различаются при `transform`, `default`, `coerce`.
- `discriminatedUnion` + `never` дают исчерпывающую проверку.
- `satisfies z.ZodType<T>` связывает схему с готовым типом.
- `brand` создаёт номинальные типы без затрат во время выполнения.
- Проверять нужно на границе системы: всё, что пришло извне, имеет тип `unknown`.

## Минимальный пример

```ts
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

type User = z.infer<typeof User>;

const ok: User = User.parse({ name: "Ann", age: 30, email: "ann@example.com" });
console.log(ok);

const raw: unknown = JSON.parse('{"name":"","age":-1,"email":"nope"}');
const r = User.safeParse(raw);
if (!r.success) {
  console.log(r.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
}
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
[ 'name: too_small', 'age: too_small', 'email: invalid_format' ]
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Тело запроса, ответ внешнего API, файл настроек, `process.env` | zod: схема проверяет и выводит тип |
| Данные создаются и передаются только внутри вашего типизированного кода | обычные типы |
| Нужен JSON Schema для других языков | zod умеет `z.toJSONSchema` |
| Критичен размер бандла в браузере | рассмотрите Valibot |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема и тип, результат `safeParse`, необязательные поля, объекты |
| [2. Продвинутая теория](advanced.ru.md) | вход и выход, размеченные объединения, рекурсия, `satisfies`, `brand`, ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript zod level 5` |
| 6. Тесты | пока не создан — `/learn typescript zod level 6` |

## Связанные материалы

- Тот же инструмент без типов: [Zod в треке JavaScript](../../../javascript/libraries/zod/overview.ru.md)
- [13 · Ошибки и валидация данных](../../modules/13-errors-and-validation/overview.ru.md)
- [06 · Дженерики](../../modules/06-generics/overview.ru.md)
- Аналоги: [Python: Pydantic](../../../python/libraries/pydantic/overview.ru.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
- Следующие шаги: Проверенная конфигурация, Типизированный API-клиент
- [13 · Ошибки и валидация данных](../../modules/13-errors-and-validation/overview.ru.md)
- [Проверенная конфигурация](../../recipes/validated-config/overview.ru.md) — переменные окружения и схема
