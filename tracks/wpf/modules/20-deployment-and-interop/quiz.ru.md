---
title: "Квиз: Развёртывание и интероп"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Развёртывание и интероп

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что требует framework-dependent приложение?

<details><summary>Ответ</summary>

Установленный .NET Desktop Runtime. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой вариант крупнее всего?

<details><summary>Ответ</summary>

Self-contained (около 147 МБ в примере). → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что происходит при `PublishTrimmed=true` для WPF?

<details><summary>Ответ</summary>

Ошибка `NETSDK1168`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой RID подходит WPF?

- A) `linux-x64`
- B) `win-x64`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Где хранить настройки пользователя?

<details><summary>Ответ</summary>

`%LocalAppData%`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Когда появляется `HWND`?

<details><summary>Ответ</summary>

К `SourceInitialized`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему `Application` стало неоднозначным?

<details><summary>Ответ</summary>

Неявный `using System.Windows.Forms`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нельзя сделать с `WindowsFormsHost`?

<details><summary>Ответ</summary>

Перекрыть содержимым WPF или повернуть. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что оставляет «один файл» рядом по умолчанию?

<details><summary>Ответ</summary>

Нативные библиотеки WPF. → [Базовая](basics.ru.md)

</details>

## 10. 🔴 Кто обновляет .NET в self-contained приложении?

<details><summary>Ответ</summary>

Издатель приложения, переиздав его. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что учесть при позиционировании окна через Win32?

<details><summary>Ключевые пункты ответа</summary>

- Win32 считает в физических пикселях;
- WPF — в независимых единицах;
- масштаб может различаться по мониторам.

</details>
