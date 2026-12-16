---
title: "08 · Отдача файлов по HTTP"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 08-file-server
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 08 · Отдача файлов по HTTP 🟡

🌐 **Русский** · [English](08-file-server.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Небольшой сервер отдаёт файлы из папки `root`. Требования:

- Отдаются только файлы внутри `root`.
- Нет файла — статус 404, прочие ошибки — 500 без подробностей.
- Файлы бывают большими и двоичными.
- Сервер не должен останавливаться на время чтения.

## Код

`file-server.js`:

```javascript
import { readFileSync, existsSync } from 'node:fs'
import { join } from 'node:path'

export function createHandler(root) {
  return (request, response) => {
    const path = join(root, decodeURIComponent(request.url.slice(1)))
    if (!existsSync(path)) {
      response.statusCode = 200
      response.end('Not found')
    }
    try {
      response.end(readFileSync(path, 'utf8'))
    } catch (error) {
      response.statusCode = 500
      response.end(error.stack)
    }
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · блокер · выход за пределы папки**

`join` схлопывает `..`, и `..%2fsecret.txt` после декодирования выходит из `root`. Можно прочитать любой файл, доступный процессу. Сделай `resolve` и проверь, что путь начинается с `root + sep`. Заодно `request.url` содержит строку запроса — разбирай его через `URL`.

**Комментарий к PR:** «Блокер: читается любой файл на диске»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · блокер · запрос несуществующего файла роняет сервер**

Нет `return`: после `end` выполнение идёт дальше, `readFileSync` бросает `ENOENT`, и `catch` вызывает `end` второй раз. Это событие `error` с кодом `ERR_STREAM_WRITE_AFTER_END` без обработчика — процесс Node.js завершается. Любой посетитель останавливает сервер одним запросом. К тому же статус 200 вместо 404.

**Комментарий к PR:** «Блокер: сервер падает от запроса несуществующего файла. Нужны 404 и `return`»

</details>

<details><summary>Проблема 3</summary>

**Строка 12 · блокер · синхронное чтение целиком и порча двоичных данных**

`readFileSync` останавливает event loop: пока читается большой файл, сервер не отвечает никому; файл целиком лежит в памяти. `'utf8'` искажает картинки. Передавай поток: `pipeline(createReadStream(path), response)`.

**Комментарий к PR:** «Блокер: стрим вместо `readFileSync`»

</details>

<details><summary>Проблема 4</summary>

**Строка 15 · важно · клиенту отдаётся стек**

Стек раскрывает пути на сервере и устройство кода. Клиенту — общее сообщение, подробности — в лог.

**Комментарий к PR:** «Не отдавай `error.stack` наружу»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 6.** Декодировать URL нужно: без этого файл с пробелом в имени не найдётся. Проблема не в декодировании, а в том, что проверка пути после него отсутствует.

</details>

<details><summary>Замечания вне счёта</summary>

Не выставляется `Content-Type`. `existsSync` перед чтением — гонка: файл может исчезнуть. Неверная `%`-последовательность бросает `URIError` до `try`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/file-server.js](code/fixed/file-server.js), [code/tests/file-server.test.js](code/tests/file-server.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/file-server.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Node.js: файлы, потоки, процессы](../modules/16-nodejs-files-streams-processes/overview.ru.md)
- [Безопасность](../modules/20-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [path.resolve](https://nodejs.org/api/path.html#pathresolvepaths)
- [stream.pipeline](https://nodejs.org/api/stream.html#streampipelinesource-transforms-destination-options)

</details>
