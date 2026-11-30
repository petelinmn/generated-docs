---
title: "Проверка форм: минимальное решение"
lang: ru
track: react
kind: recipe
doc: basics
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Проверка форм: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [формы](../../modules/05-forms/basics.ru.md) · **Время:** ~1 ч

Правила удобно описать схемой и использовать на клиенте и на сервере. Пример на [Zod](https://zod.dev).

```ts
import { z } from 'zod';

const Schema = z.object({
  email: z.email('bad email'),
  age: z.coerce.number().int().min(18, 'too young'),
});

const bad = Schema.safeParse({ email: 'x', age: '5' });
console.log(bad.success, JSON.stringify(z.flattenError(bad.error!).fieldErrors));
console.log(Schema.safeParse({ email: 'a@b.co', age: '20' }).data);
console.log(Schema.safeParse({ email: 'a@b.co', age: '' }).error?.issues[0].message);
```

```text
false {"email":["bad email"],"age":["too young"]}
{ email: 'a@b.co', age: 20 }
too young
```

`safeParse` не бросает исключение. `coerce` превращает строку из поля в число; пустая строка становится `0`, поэтому и появляется «too young», а не «обязательное поле».

## Связанные материалы

- [Формы](../../modules/05-forms/overview.ru.md)

## Источники

- [Zod basics](https://zod.dev/basics)
