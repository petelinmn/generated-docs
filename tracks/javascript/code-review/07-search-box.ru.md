---
title: "07 · Поиск с подсказками"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 07-search-box
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 07 · Поиск с подсказками 🟡

🌐 **Русский** · [English](07-search-box.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Поле поиска запрашивает подсказки. Требования:

- Запрос уходит после паузы в наборе `delay` мс.
- Показываются только результаты **последнего** запроса.
- HTTP-ошибка — это ошибка, а не пустой результат.
- Текст запроса передаётся серверу без искажений.

## Код

`search-box.js`:

```javascript
export function createSearch(fetch, show, delay = 300) {
  let timer

  return function onInput(query) {
    clearTimeout(timer)
    timer = setTimeout(async () => {
      const response = await fetch('/search?q=' + query)
      const data = await response.json()
      show(data.items || [])
    }, delay)
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · важно · ошибки внутри таймера никто не ловит**

Если `fetch` или `json` бросят, промис отклонится без обработчика. Пользователь не увидит ничего. Нужен `try/catch` внутри.

**Комментарий к PR:** «Добавь `try/catch` вокруг запроса»

</details>

<details><summary>Проблема 2</summary>

**Строка 7 · важно · запрос не кодируется**

`&`, `#`, `+` в тексте меняют смысл URL: `a&b=1` отправит `q=a` и лишний параметр. Используй `URLSearchParams`.

**Комментарий к PR:** «Кодируй через `URLSearchParams`»

</details>

<details><summary>Проблема 3</summary>

**Строка 8 · важно · статус ответа не проверяется**

`fetch` не считает 404 и 500 ошибкой. Проверяй `response.ok`, иначе сбой сервера выглядит как «ничего не найдено».

**Комментарий к PR:** «Проверь `response.ok`»

</details>

<details><summary>Проблема 4</summary>

**Строка 9 · блокер · старый ответ перетирает новый**

Debounce отменяет только ещё не отправленные запросы. Отправленный медленный запрос может прийти после более нового и показать подсказки к старому тексту. Отменяй предыдущий через `AbortController` или сравнивай номер запроса.

**Комментарий к PR:** «Блокер: гонка ответов, нужен `AbortController`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** `clearTimeout` с `undefined` или с уже сработавшим таймером ничего не делает — проверка перед вызовом не нужна.

</details>

<details><summary>Замечания вне счёта</summary>

Пустой запрос тоже уходит на сервер. Подменяемый `fetch` — хорошо для тестов.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/search-box.js](code/fixed/search-box.js), [code/tests/search-box.test.js](code/tests/search-box.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/search-box.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Цикл событий и параллелизм](../modules/13-event-loop-and-concurrency/overview.ru.md)
- [Браузер: DOM и события](../modules/17-browser-dom-and-events/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController)
- [Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [URLSearchParams](https://developer.mozilla.org/en-US/docs/Web/API/URLSearchParams)

</details>
