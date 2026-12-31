---
title: "Квиз: 09 · Тестирование"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Для чего нужен `httptest.NewServer`, а не `NewRecorder`?

- A) проверить ветку 404
- B) проверить клиента с cookie и перенаправлениями
- C) проверить тело ответа
- D) ускорить тест

<details>
<summary>Ответ</summary>


**B.** Остальное делает рекордер, и быстрее. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что даёт `t.Run`?

<details>
<summary>Ответ</summary>


Отдельный именованный тест на каждый случай. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему обработчик вызывают через `mux`?

<details>
<summary>Ответ</summary>


Иначе не проверен маршрут, а `PathValue` пуст. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем `t.Errorf` отличается от `t.Fatalf`?

<details>
<summary>Ответ</summary>


Первый продолжает тест, второй его прерывает. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Покрытие 90 %. Значит ли это, что 90 % проверено?

<details>
<summary>Ответ</summary>


Нет, только выполнено. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делать с файлом, который фаззинг создал в `testdata`?

<details>
<summary>Ответ</summary>


Добавить в Git: он станет обычным тестом. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему тест на 30 минут прошёл за доли секунды?

<details>
<summary>Ответ</summary>


В `synctest` время прыгает, когда все горутины ждут. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Эталонный файл не совпал. Что сначала?

<details>
<summary>Ответ</summary>


Понять причину по различию; `-update` — только если изменение ожидаемо. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему нельзя `t.Setenv` вместе с `t.Parallel`?

<details>
<summary>Ответ</summary>


Переменные окружения общие для процесса. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Замер показал ускорение на 3 %. Верить?

<details>
<summary>Ответ</summary>


После `-count=10` и `benchstat`: это может быть шум. → [Экспертная теория](expert.ru.md)


</details>
