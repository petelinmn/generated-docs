---
title: "Квиз: e2E и UI-тесты"
lang: ru
track: testing
kind: module
doc: quiz
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
status: draft
updated: 2026-12-16
---

# Квиз: e2E и UI-тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой локатор устойчивее?

- A) `//form/button[1]`
- B) `get_by_role("button", name="Sign in")`
- C) `.btn-7f3a`
- D) `div > div:nth-child(2)`

<details><summary>Ответ</summary>

**B.** Не зависит от классов и структуры.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что даёт новый контекст на тест?

- A) Новую базу
- B) Быстрый CPU
- C) Чистые cookie и storage
- D) Новый сервер

<details><summary>Ответ</summary>

**C.** Изоляция.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `fill`?

- A) Заполняет базу
- B) Ждёт сеть
- C) Кликает
- D) Вводит значение в поле

<details><summary>Ответ</summary>

**D.** После проверки доступности.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько E2E нужно?

- A) Только ключевые сценарии
- B) На каждый метод
- C) Больше, чем юнит
- D) Ни одного никогда

<details><summary>Ответ</summary>

**A.** Они дороги.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему `test_reads_too_early` упал?

- A) Нет email
- B) Прочитал текст до ответа
- C) Нет кнопки
- D) Неверный браузер

<details><summary>Ответ</summary>

**B.** `inner_text` не ждёт.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что повторяет попытки?

- A) `print`
- B) `goto`
- C) `expect`
- D) `assert`

<details><summary>Ответ</summary>

**C.** До таймаута.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем `page.route`?

- A) Менять URL приложения
- B) Открывать вкладки
- C) Сохранять trace
- D) Подменять сетевые ответы

<details><summary>Ответ</summary>

**D.** Управляемые зависимости.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что в `channel="msedge"`?

- A) Использовать установленный Edge
- B) Скачать Firefox
- C) Режим мобильного
- D) Прокси

<details><summary>Ответ</summary>

**A.** Браузер не нужно загружать.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что проверяет Playwright перед `click`?

- A) Ничего
- B) Видимость, стабильность, доступность, получение событий
- C) Только наличие в DOM
- D) Только текст

<details><summary>Ответ</summary>

**B.** Это actionability.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что такое strict mode локатора?

- A) Режим JS
- B) Проверка типов
- C) Действие падает, если элементов несколько
- D) Запрет CSS

<details><summary>Ответ</summary>

**C.** Защищает от случайного клика.
→ [Экспертная](expert.ru.md)

</details>
