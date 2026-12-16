---
title: "06 · Загрузка конфигурации"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 06-config-loader
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 06 · Загрузка конфигурации 🟡

🌐 **Русский** · [English](06-config-loader.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис читает настройки при старте. Требования:

- `read()` асинхронно возвращает текст JSON; `port` — целое от 1 до 65535, по умолчанию 3000.
- `debug` берётся из переменной окружения `DEBUG`: включён только при значении `"true"`.
- Нет файла (`ENOENT`) — настройки по умолчанию.
- Любая другая ошибка (права, синтаксис, неверное значение) останавливает запуск.

## Код

`config-loader.ts`:

```typescript
export interface Config {
  port: number
  debug: boolean
}

export async function loadConfig(
  read: () => Promise<string>,
  env: Record<string, string | undefined>,
): Promise<Config> {
  const debug = Boolean(env.DEBUG)
  try {
    return parse(read(), debug)
  } catch (error) {
    return { port: 3000, debug }
  }
}

async function parse(text: Promise<string>, debug: boolean): Promise<Config> {
  const data = JSON.parse(await text)
  return { port: data.port || 3000, debug }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · важно · `"false"` включает отладку**

Любая непустая строка истинна. Переменные окружения — строки, сравнивай явно: `=== 'true'`.

**Комментарий к PR:** «`DEBUG=false` включает отладку»

</details>

<details><summary>Проблема 2</summary>

**Строка 12 · блокер · `try/catch` не работает без `await`**

Возвращается ещё не завершённый промис, и управление покидает `try`. Ошибки приходят позже: `catch` не выполняется, отсутствующий файл роняет запуск. Нужно `await` внутри `try`.

**Комментарий к PR:** «Блокер: `catch` мёртвый, нет файла — сервис не стартует»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · важно · `catch` рассчитан на любую ошибку**

Замысел — подменять настройками по умолчанию всё подряд, включая нехватку прав и испорченный файл. Когда добавят `await`, это проявится: сервис запустится не на том порту. Подменяй только `ENOENT`, остальное пробрасывай.

**Комментарий к PR:** «Только `ENOENT`, остальное `throw`»

</details>

<details><summary>Проблема 4</summary>

**Строка 20 · важно · порт не проверяется**

`data` — `any`: строка `"80"` выдаётся за число, `0` молча превращается в 3000. Считай данные `unknown` и проверяй тип и диапазон.

**Комментарий к PR:** «`any` из `JSON.parse` — проверь порт»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 8.** Окружение передаётся параметром, а не читается из `process.env` внутри: так функцию можно проверить без изменения глобального состояния.

</details>

<details><summary>Замечания вне счёта</summary>

`error` в `catch` не используется — линтер это заметит. Настройки обычно проверяют схемой.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/config-loader.ts](code/fixed/config-loader.ts), [code/tests/config-loader.test.ts](code/tests/config-loader.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run config-loader
```

</details>

<details><summary>Связанные материалы</summary>

- [Типы для асинхронного кода](../modules/12-async-types/overview.ru.md)
- [Ошибки и валидация данных](../modules/13-errors-and-validation/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [async function: return await](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/async_function)
- [Boolean coercion](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Boolean#boolean_coercion)

</details>
