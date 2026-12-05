---
title: "Упражнения: Окружение и инструменты"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Окружение и инструменты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском на Node.js 24.

## 1. 🟢 Исправить ошибки strict

**Задача:** функция `len(s)` принимает `string | null` и должна вернуть длину, а для `null` — 0. Добавьте типы, чтобы код компилировался под `strict`.

**Ожидаемый результат:** вывод `5` и `0`.

<details><summary>Подсказка</summary>

Сузьте тип проверкой на `null` до обращения к `.length`.

</details>

<details><summary>Решение</summary>

```ts
function len(s: string | null): number {
  return s === null ? 0 : s.length;
}
console.log(len("hello"), len(null));
```

```text
5 0
```

</details>

## 2. 🟡 Замена enum

**Задача:** замените `enum Level { Low, High }` объектом `as const` и типом-объединением значений так, чтобы код проходил `erasableSyntaxOnly`.

**Ожидаемый результат:** вывод `1` и `high`.

<details><summary>Подсказка</summary>

`type Level = (typeof Level)[keyof typeof Level]`.

</details>

<details><summary>Решение</summary>

```ts
const Level = { Low: "low", High: "high" } as const;
type Level = (typeof Level)[keyof typeof Level];

const order: Level[] = [Level.Low, Level.High];
console.log(order.indexOf(Level.High), order[1]);
```

```text
1 high
```

</details>

## 3. 🔴 Безопасный разбор JSON

**Задача:** напишите `parse(text)`, которая возвращает число из JSON `{"n": 5}` или `null` при любой ошибке. Учтите, что в `catch` переменная имеет тип `unknown`.

**Ожидаемый результат:** вывод `5`, затем `null`, затем `null`.

<details><summary>Подсказка</summary>

`JSON.parse` возвращает `any`; присвойте результат типу `unknown` и проверьте его.

</details>

<details><summary>Решение</summary>

```ts
function parse(text: string): number | null {
  try {
    const data: unknown = JSON.parse(text);
    if (typeof data === "object" && data !== null && "n" in data && typeof data.n === "number") {
      return data.n;
    }
    return null;
  } catch {
    return null;
  }
}
console.log(parse('{"n": 5}'));
console.log(parse('{"n": "5"}'));
console.log(parse("{bad"));
```

```text
5
null
null
```

</details>
