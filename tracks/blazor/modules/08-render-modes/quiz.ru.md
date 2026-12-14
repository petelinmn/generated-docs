---
title: "Квиз: режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: режимы отрисовки

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 В каком режиме `@onclick` не работает?

<details><summary>Ответ</summary>

Static SSR. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что нужно для WebAssembly?

<details><summary>Ответ</summary>

Клиентский проект и загрузка runtime и сборок в браузер. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чему равно `RendererInfo.IsInteractive` при пререндеринге?

<details><summary>Ответ</summary>

`false`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что в HTML при `prerender: false`?

<details><summary>Ответ</summary>

Только метка компонента. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой режим выбрать для офлайн-приложения?

<details><summary>Ответ</summary>

WebAssembly. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Известен ли `AssignedRenderMode` при пререндеринге?

<details><summary>Ответ</summary>

Да. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Что будет?

```razor
<Child OnDone="Done" @rendermode="InteractiveServer" />
```

на статической странице, где `OnDone` — `Action`.

<details><summary>Ответ</summary>

Ошибка сериализации, ответ 500. → [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Можно ли передать каскадное значение из статического макета в остров?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что будет с кнопкой в `ChildContent`, переданной в интерактивный компонент со статической страницы?

<details><summary>Ответ</summary>

Отобразится, но не будет реагировать. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: компонент в режиме Auto работает на первом визите и падает на втором. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Второй визит идёт в WebAssembly.
- Сервис зарегистрирован только на сервере или код обращается к серверным ресурсам.

</details>
