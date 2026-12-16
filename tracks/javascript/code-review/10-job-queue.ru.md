---
title: "10 · Очередь фоновых задач"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 10-job-queue
part: 3
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 10 · Очередь фоновых задач 🔴

🌐 **Русский** · [English](10-job-queue.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Очередь выполняет задачи по одной. Требования:

- `push(job)` возвращает промис с результатом именно этой задачи.
- Задачи выполняются строго по порядку, по одной.
- Упавшая задача не останавливает очередь.
- Задача, не уложившаяся в `timeout` мс, отклоняется с ошибкой; таймер после успеха не держит процесс.

## Код

`job-queue.js`:

```javascript
export function createQueue({ timeout = 1000 } = {}) {
  const jobs = []
  let running = false

  async function drain() {
    running = true
    while (jobs.length > 0) {
      const { job, resolve } = jobs.shift()
      const timer = new Promise((_, reject) => setTimeout(() => reject(new Error('timeout')), timeout))
      const result = await Promise.race([job(), timer])
      resolve(result)
    }
    running = false
  }

  return function push(job) {
    return new Promise((resolve) => {
      jobs.push({ job, resolve })
      if (!running) drain()
    })
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 9 · важно · таймер не отменяется**

После успешной задачи таймер остаётся. Процесс не завершится, пока он не сработает, а при частых задачах копятся тысячи таймеров. Сохрани идентификатор и вызови `clearTimeout` в `finally`.

**Комментарий к PR:** «`clearTimeout` в `finally`»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · блокер · ошибка задачи останавливает очередь навсегда**

Исключение вылетает из `drain`: `running` остаётся `true`, новые задачи только копятся. Нужен `try/catch/finally` внутри цикла.

**Комментарий к PR:** «Блокер: одна ошибка — и очередь мертва»

</details>

<details><summary>Проблема 3</summary>

**Строки 17 и 18 · блокер · промис задачи никогда не отклоняется**

Сохраняется только `resolve`. Вызывающий упавшей задачи ждёт вечно и не узнаёт об ошибке. Сохраняй и `reject`.

**Комментарий к PR:** «Блокер: вызывающий зависает»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 19.** Гонки между проверкой и установкой флага нет: `drain` синхронно ставит `running = true` до первого `await`, а JavaScript выполняет этот участок без прерываний.

</details>

<details><summary>Замечания вне счёта</summary>

Таймаут не отменяет саму задачу: она продолжает работать параллельно следующей. Передавай ей `AbortSignal`. `shift` на больших очередях — O(n).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/job-queue.js](code/fixed/job-queue.js), [code/tests/job-queue.test.js](code/tests/job-queue.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/job-queue.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Цикл событий и параллелизм](../modules/13-event-loop-and-concurrency/overview.ru.md)
- [Ошибки и отладка](../modules/14-errors-and-debugging/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Promise.race](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/race)
- [clearTimeout](https://nodejs.org/api/timers.html#cleartimeouttimeout)

</details>
