---
title: "02 · Первый модуль в браузере: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · Первый модуль в браузере: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~30 мин

## Способы загрузки

`ways.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  const time = async (name, work) => {
    const start = performance.now()
    const result = await work()
    console.log(name, performance.now() - start < 1000 ? 'ok' : 'slow')
    return result
  }
  // 1. Compiled while it is being downloaded.
  const { module } = await time('streaming', () => WebAssembly.instantiateStreaming(fetch('shop.wasm')))

  // 2. One compiled module, many instances, each with a memory of its own.
  const [a, b] = await Promise.all([WebAssembly.instantiate(module), WebAssembly.instantiate(module)])
  console.log('different memories:', a.exports.memory !== b.exports.memory)

  // 3. A wrong Content-Type: streaming refuses.
  const wrong = new Response(await (await fetch('shop.wasm')).arrayBuffer(), { headers: { 'content-type': 'text/plain' } })
  try {
    await WebAssembly.instantiateStreaming(wrong)
  } catch (e) {
    console.log(e.message)
  }
</script>
```

```text
streaming ok
different memories: true
Failed to execute 'compile' on 'WebAssembly': Incorrect response MIME type. Expected 'application/wasm'.
```

| Способ | Когда |
|---|---|
| `instantiateStreaming(fetch(…))` | основной: не ждёт конца скачивания |
| `compileStreaming`, затем `instantiate` | один модуль, много экземпляров |
| `instantiate(bytes)` | байты уже есть: Node.js, архив |
| `new WebAssembly.Module(bytes)` | синхронно; в главном потоке Chrome — только до 8 МБ |
| `import source` | предложение, пока не везде |

Модуль можно послать в Web Worker через `postMessage`: скомпилированный код не копируется и не собирается снова.

## Кэш

Браузер хранит рядом с файлом и скомпилированный код, если файл загружен потоком и ответ разрешает кэш. Поэтому на сервере:

- имя с отпечатком содержимого: `shop.3f9a1c.wasm`;
- `Cache-Control: public, max-age=31536000, immutable`;
- `Content-Type: application/wasm`;
- сжатие Brotli: код сжимается в 2–3 раза.

## Политика безопасности

При строгой CSP компиляция WASM запрещена, пока не разрешена явно: `script-src 'self' 'wasm-unsafe-eval'`. Слово `unsafe-eval` в названии пугает, но JavaScript из строк оно не разрешает.

## Жизнь экземпляра

- Освободить его явно нельзя: память вернёт сборщик мусора, когда не останется ссылок — ни на функции, ни на `memory`, ни на виды.
- Линейная память не уменьшается. Одна огромная картинка — и вкладка держит сотни мегабайтов. Лекарство — отдельный экземпляр для разовой тяжёлой работы.
- `static` и `thread_local!` живут, пока жив экземпляр, а у каждого экземпляра они свои.

## Запуск без main

У `cdylib` функции `main` нет. Подготовку (обработчик паники, таблицы) вынесите в явную функцию и зовите первой. Секция `start` в формате есть, но на ней неудобно ловить ошибки: память ещё не отдана наружу.

## Подвохи

- **Старая страница, новый `.wasm`**: имена совпали, сигнатуры — нет. Спасает отпечаток в имени обоих файлов.
- **Функции с одинаковыми телами** компоновщик сливает: в трассе видно чужое имя.
- **`#[unsafe(no_mangle)]` в зависимости** тоже попадёт в экспорты и не даст выбросить код.
- **Синхронная компиляция большого файла** замораживает страницу.
- **Ответ 200 со страницей входа** вместо файла выглядит как «неверное волшебное слово».

## Вопросы с собеседований

<details>
<summary>Чем хорош `instantiateStreaming`?</summary>


Компилирует во время загрузки и попадает в кэш кода.


</details>

<details>
<summary>Почему он отказал?</summary>


Неверный `Content-Type`.


</details>

<details>
<summary>Как передать строку?</summary>


UTF-8 в линейную память, адрес и длина.


</details>

<details>
<summary>Кто освобождает строку-ответ?</summary>


Тот, кому её отдали, вызовом функции модуля: аллокатор там.


</details>

<details>
<summary>Почему длину берут в байтах?</summary>


`length` в JavaScript считает единицы UTF-16.


</details>

<details>
<summary>Как увидеть текст паники?</summary>


Обработчик, который отдаёт его импортированной функции.


</details>

<details>
<summary>Почему файл в `release` так мал?</summary>


Выброшено всё, что не достижимо из экспортов.


</details>

<details>
<summary>Что нужно в CSP?</summary>


`'wasm-unsafe-eval'`.


</details>

<details>
<summary>Можно ли вернуть память системе?</summary>


Только избавившись от экземпляра.


</details>

<details>
<summary>Как использовать один модуль в нескольких Worker?</summary>


Скомпилировать один раз и послать `Module`.


</details>

## Чек-лист code review

- Сервер отдаёт верный тип, сжатие и долгий кэш с отпечатком.
- Ввод проверен до вызова.
- Владение каждым буфером описано.
- Установлен обработчик паники.
- Ошибка загрузки показана пользователю.
- Тяжёлая компиляция не синхронна.

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [HTTP-кэш](../../../web-platform/modules/16-caching-and-service-workers/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [V8: code caching for WebAssembly](https://v8.dev/blog/wasm-code-caching)
- [MDN: script-src, wasm-unsafe-eval](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Content-Security-Policy/script-src)
- [MDN: WebAssembly.Module](https://developer.mozilla.org/en-US/docs/WebAssembly/Reference/JavaScript_interface/Module)
