---
title: "Квиз: первое приложение и режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Квиз: первое приложение и режимы отрисовки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает компонент без режима отрисовки?

- A) Выполняется в браузере
- B) Отрисовывается на сервере в HTML и не реагирует на события
- C) Открывает SignalR-соединение
- D) Не отрисовывается

<details><summary>Ответ</summary>

**B.** Это Static SSR: один проход на запрос. A — это WebAssembly, C — Interactive Server. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Найди ошибку

```razor
<button @onclick="Increment()">+</button>
```

<details><summary>Ответ</summary>

Указан вызов, а не метод. Нужно `@onclick="Increment"` или `@onclick="() => Increment()"`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где выполняется C# в режиме `InteractiveServer`?

- A) В браузере
- B) На сервере
- C) В Service Worker
- D) Половина там, половина там

<details><summary>Ответ</summary>

**B.** В браузере только DOM и скрипт, события идут по SignalR. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет `<Greeting Name="&lt;b&gt;" />`, если в разметке `<h1>Hello, @Name!</h1>` передано значение `<b>`?

<details><summary>Ответ</summary>

Текст `Hello, <b>!` буквально: значения кодируются для HTML, тег не появляется. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Выбери все верные утверждения о пререндеринге

- [ ] A) Пользователь видит HTML до запуска интерактивности
- [ ] B) Интерактивный запуск использует тот же экземпляр компонента
- [ ] C) `RendererInfo.IsInteractive` при пререндеринге равно `false`
- [ ] D) Пререндеринг можно отключить

<details><summary>Ответ</summary>

**A, C, D.** B неверно: создаётся новый экземпляр. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет пререндеренная страница?

```razor
<p>@RendererInfo.Name @RendererInfo.IsInteractive</p>
```

Компонент подключён с `@rendermode="InteractiveServer"`; вопрос о первом HTML-ответе.

<details><summary>Ответ</summary>

```text
Static False
```

Первый ответ создаёт статический renderer; после подключения станет `Server True`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как ведёт себя режим Auto?

- A) Всегда WebAssembly
- B) Первый визит — Server, пока качается WebAssembly; потом браузер
- C) Выбирает по скорости сети на каждый клик
- D) Переключается посреди сеанса

<details><summary>Ответ</summary>

**B.** Режим выбирается при запуске компонента и не меняется, пока он жив. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что произойдёт?

```razor
<Box @rendermode="InteractiveServer" Factory="() => 1" />
```

<details><summary>Ответ</summary>

`InvalidOperationException`: делегат нельзя сериализовать через границу режима. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 На .NET 11 в интерактивный `Box` передали из статической страницы кнопку через `ChildContent`. Что будет при клике по ней?

<details><summary>Ответ</summary>

Ничего: фрагмент передан как готовая разметка, обработчик принадлежит статической странице. Ошибки нет. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Приложение после `dotnet bin/.../app.dll` показывает страницы, но ничего не кликается. Как будешь разбираться?

<details><summary>Ключевые пункты ответа</summary>

- Открыть Network: `_framework/blazor.web.js` отвечает ошибкой.
- Причина: окружение Production и неопубликованная сборка — статические веб-ресурсы не подключены.
- Решение: `dotnet run` для разработки, `dotnet publish` для запуска.

</details>
