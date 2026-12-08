---
title: "Квиз: 18 · Безопасность"
lang: ru
track: angular
kind: module
doc: quiz
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 18 · Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `[innerHTML]` с `<img onerror=...>`:

- A) Приложение падает
- B) Атрибут `onerror` удаляется
- C) Всё вставляется как есть
- D) Вставляется как текст

<details><summary>Ответ</summary>

**B.** Санитизация HTML.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где должна проверяться роль администратора?

- A) В `@if` шаблона
- B) В interceptor
- C) На сервере
- D) В guard маршрута

<details><summary>Ответ</summary>

**C.** Клиент под контролем пользователя.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `iframe [src]="url"` со строкой:

- A) Добавится `unsafe:`
- B) Загрузится
- C) Пустой фрейм без ошибки
- D) Ошибка NG0904

<details><summary>Ответ</summary>

**D.** Нужно доверенное значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Pipe `safe`, вызывающий `bypassSecurityTrustHtml` для любого входа:

- A) Открывает XSS везде, где применён
- B) Очищает HTML
- C) Безопасен, так как это pipe
- D) Нужен для `{{ }}`

<details><summary>Ответ</summary>

**A.** Метод отключает проверку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 К какому запросу добавится `X-XSRF-TOKEN`?

- A) Ко всем
- B) `POST /api/orders`
- C) `GET /api/orders`
- D) `POST https://other.test/orders`

<details><summary>Ответ</summary>

**B.** Изменяющий и того же происхождения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `this.host.nativeElement.innerHTML = userHtml`:

- A) Не компилируется
- B) Показывает текстом
- C) Вставляет без очистки
- D) Очищается Angular

<details><summary>Ответ</summary>

**C.** Angular не участвует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Что нужно, если приложение с Trusted Types использует `bypassSecurityTrustUrl`?

- A) `unsafe-eval`
- B) Отключить CSP
- C) Ничего
- D) Политика `angular#unsafe-bypass`

<details><summary>Ответ</summary>

**D.** Обход требует отдельной политики.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Постоянный nonce, вшитый в сборку:

- A) Обесценивает CSP
- B) Достаточен
- C) Ускоряет и безопасен
- D) Требуется Angular

<details><summary>Ответ</summary>

**A.** Атакующий его узнает.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Ключ платного API в `environment.ts`:

- A) Шифруется Angular
- B) Доступен любому пользователю
- C) Скрыт минификацией
- D) Виден только в разработке

<details><summary>Ответ</summary>

**B.** Всё в бандле публично.
→ [Экспертная теория](expert.ru.md)

</details>
