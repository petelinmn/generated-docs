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

## 1. 🟢 `{{ comment }}`, где `comment` содержит `<script>`:

- A) Ошибка компиляции
- B) Показывается текстом
- C) Выполняется
- D) Удаляется молча вместе с остальным текстом

<details><summary>Ответ</summary>

**B.** Интерполяция экранирует.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `[innerHTML]` с `<img onerror=...>`:

- A) Вставляется как текст
- B) Приложение падает
- C) Атрибут `onerror` удаляется
- D) Всё вставляется как есть

<details><summary>Ответ</summary>

**C.** Санитизация HTML.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где должна проверяться роль администратора?

- A) В guard маршрута
- B) В `@if` шаблона
- C) В interceptor
- D) На сервере

<details><summary>Ответ</summary>

**D.** Клиент под контролем пользователя.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `iframe [src]="url"` со строкой:

- A) Ошибка NG0904
- B) Добавится `unsafe:`
- C) Загрузится
- D) Пустой фрейм без ошибки

<details><summary>Ответ</summary>

**A.** Нужно доверенное значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Pipe `safe`, вызывающий `bypassSecurityTrustHtml` для любого входа:

- A) Нужен для `{{ }}`
- B) Открывает XSS везде, где применён
- C) Очищает HTML
- D) Безопасен, так как это pipe

<details><summary>Ответ</summary>

**B.** Метод отключает проверку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 К какому запросу добавится `X-XSRF-TOKEN`?

- A) `POST https://other.test/orders`
- B) Ко всем
- C) `POST /api/orders`
- D) `GET /api/orders`

<details><summary>Ответ</summary>

**C.** Изменяющий и того же происхождения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `this.host.nativeElement.innerHTML = userHtml`:

- A) Очищается Angular
- B) Не компилируется
- C) Показывает текстом
- D) Вставляет без очистки

<details><summary>Ответ</summary>

**D.** Angular не участвует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что нужно, если приложение с Trusted Types использует `bypassSecurityTrustUrl`?

- A) Политика `angular#unsafe-bypass`
- B) `unsafe-eval`
- C) Отключить CSP
- D) Ничего

<details><summary>Ответ</summary>

**A.** Обход требует отдельной политики.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Постоянный nonce, вшитый в сборку:

- A) Требуется Angular
- B) Обесценивает CSP
- C) Достаточен
- D) Ускоряет и безопасен

<details><summary>Ответ</summary>

**B.** Атакующий его узнает.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Ключ платного API в `environment.ts`:

- A) Виден только в разработке
- B) Шифруется Angular
- C) Доступен любому пользователю
- D) Скрыт минификацией

<details><summary>Ответ</summary>

**C.** Всё в бандле публично.
→ [Экспертная теория](expert.ru.md)

</details>
