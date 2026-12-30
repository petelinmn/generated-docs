---
title: "Квиз: Core Web Vitals"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Core Web Vitals

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что измеряет INP?

- A) время загрузки
- B) задержку отклика на действия
- C) сдвиги раскладки
- D) размер страницы

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 «Хорошее» значение LCP?

<details><summary>Ответ</summary>

Не больше 2,5 с.

</details>

## 3. 🟢 Что вызывает CLS?

- [ ] A) картинка без размеров
- [ ] B) `transform`
- [ ] C) баннер, вставленный сверху
- [ ] D) медленный сервер

<details><summary>Ответ</summary>

**A, C.**

</details>

## 4. 🟢 Где взять опыт настоящих пользователей?

<details><summary>Ответ</summary>

Полевые данные (RUM, Chrome UX Report).

</details>

## 5. 🟡 Что значит p75 = 2,4 с для LCP?

<details><summary>Ответ</summary>

75% посещений не хуже 2,4 с.

</details>

## 6. 🟡 Войдёт ли в CLS сдвиг через 100 мс после клика?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Измеряет ли Lighthouse INP при обычном запуске?

<details><summary>Ответ</summary>

Нет: нет пользователя; используют TBT.

</details>

## 8. 🟡 Как уменьшить INP долгого обработчика?

<details><summary>Ответ</summary>

Сначала показать отклик, затем делить или переносить работу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как суммируется CLS?

<details><summary>Ответ</summary>

Берётся наибольшее окно сдвигов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 LCP плохой. С чего начать?

<details><summary>Ключевые пункты ответа</summary>

- определить элемент;
- разложить на четыре части;
- чинить самую большую.

</details>
