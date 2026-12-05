---
title: "Проверенная конфигурация: экспертная теория"
lang: ru
track: typescript
kind: recipe
doc: expert
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Проверенная конфигурация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Тема | Решение | Проверено |
|---|---|---|
| Тип из схемы | `z.infer<typeof Env>` | да |
| Строка в число | `z.coerce.number()` | да |
| Значение по умолчанию | `.default(...)` | да |
| Перечисление | `z.enum([...])` | да |
| URL | `z.url()` | да |
| Все ошибки сразу | `safeParse` и `issues` | да |
| Неизменяемость | `Object.freeze` | да |
| Файл `.env` | `node --env-file=.env` | да |
| Вложенная конфигурация | схема-объект и функция раскладки | да |
| Логические флаги | явное преобразование строки | не запускалось |

## Вложенная конфигурация

Плоские переменные удобно раскладывать в вложенную форму в одном месте, а схему описывать для итоговой структуры:

```ts
import { z } from "zod";

const Config = z.object({
  http: z.object({ port: z.coerce.number().default(3000) }),
  db: z.object({
    url: z.url(),
    pool: z.coerce.number().int().positive().default(10),
  }),
});

// Map flat variables to a nested shape in one place
const raw = (e: Record<string, string | undefined>) => ({
  http: { port: e.PORT },
  db: { url: e.DB_URL, pool: e.DB_POOL },
});

console.log(Config.parse(raw({ DB_URL: "postgres://db.example/app", DB_POOL: "20" })));
```

```text
{
  http: { port: 3000 },
  db: { url: 'postgres://db.example/app', pool: 20 }
}
```

## Внутреннее устройство

`Env.parse` обходит схему и собирает проблемы по полям; при ошибке выбрасывается `ZodError` с массивом `issues`. Тип `Config` вычисляется при компиляции и не существует во время выполнения (см. [zod](../../libraries/zod/overview.ru.md)).

## Подвохи

- **Пустое значение не равно «не задано»:** проверено в продвинутом уровне (`PORT=` даёт `0`).
- **Приведение типов скрывает ошибки:** `z.coerce` превращает много входов в число; добавляйте границы (`min`, `max`).
- **Проверка один раз при запуске:** изменение переменной позже не замечается.
- **`.env` не для продакшена:** секреты передают средствами платформы (см. [Kubernetes Secret](../../../kubernetes/overview.ru.md)).

## Компромиссы и альтернативы

- **zod или ручные проверки:** схема короче и даёт тип; вручную — без зависимости.
- **Один плоский объект или вложенный:** вложенный нагляднее, плоский проще загружать.
- **Файл конфигурации или переменные окружения:** переменные — по 12-factor; файл удобнее для сложных структур.

> ⚠️ Проверить: сравнение с `envalid`, `t3-env` и другими библиотеками — по их документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Зачем проверять конфигурацию схемой?</summary>

Переменные окружения — строки без типа: схема приводит их, задаёт значения по умолчанию, даёт тип и сообщает обо всех ошибках при запуске.

→ [основы](basics.ru.md#схема-тип-и-разбор)

</details>

<details><summary>2. Что делает `z.coerce.number()`?</summary>

Приводит строку к числу; границы задают `min`/`max`.

→ [основы](basics.ru.md#схема-тип-и-разбор)

</details>

<details><summary>3. Как получить тип конфигурации?</summary>

`z.infer<typeof Env>`.

→ [основы](basics.ru.md#схема-тип-и-разбор)

</details>

<details><summary>4. Как загрузить `.env`?</summary>

`node --env-file=.env app.ts`; файл не добавляют в репозиторий.

→ [основы](basics.ru.md#загрузка-из-файла-env)

</details>

<details><summary>5. Почему функция принимает окружение параметром?</summary>

Её легко проверять в тестах без изменения `process.env`.

→ [продвинутый уровень](advanced.ru.md#версия-для-продакшена)

</details>

<details><summary>6. Как не раскрыть секреты в логах?</summary>

Не логировать объект целиком; выводить только безопасные поля и маскировать ключи.

→ [продвинутый уровень](advanced.ru.md#версия-для-продакшена)

</details>

<details><summary>7. Что происходит с пустой переменной?</summary>

Приходит как `""`; `z.coerce.number()` даёт `0`, значение по умолчанию не применяется.

→ [продвинутый уровень](advanced.ru.md#подводный-камень-пустая-строка)

</details>

<details><summary>8. Почему `z.coerce.boolean()` опасен для флагов?</summary>

Любая непустая строка, включая `"false"`, считается `true`; нужна явная разборка.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Как работать с вложенной конфигурацией?</summary>

Разложить плоские переменные по структуре в одной функции и описать схему итоговой формы.

→ [экспертный уровень](expert.ru.md#вложенная-конфигурация)

</details>

<details><summary>10. Почему конфигурацию проверяют один раз при запуске?</summary>

Ошибка проявляется сразу, а остальной код получает проверенный неизменяемый объект; динамические изменения требуют другого механизма.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [zod](../../libraries/zod/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)

## Источники

- [Zod: Basic usage](https://zod.dev/basics)
- [Node.js: Environment variables](https://nodejs.org/api/environment_variables.html)
- [The Twelve-Factor App: Config](https://12factor.net/config)
