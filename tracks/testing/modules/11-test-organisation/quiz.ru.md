---
title: "Квиз: организация тестов"
lang: ru
track: testing
kind: module
doc: quiz
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
status: draft
updated: 2026-12-16
---

# Квиз: организация тестов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что даёт билдер?

- A) Заменяет моки
- B) Генерирует отчёт
- C) В тесте видно только важное
- D) Ускоряет БД

<details><summary>Ответ</summary>

**C.** Остальное по умолчанию.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как исключить медленные тесты?

- A) `-k slow`
- B) `-x`
- C) `--lf`
- D) `-m "not slow"`

<details><summary>Ответ</summary>

**D.** Отбор по маркеру.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где общие фикстуры?

- A) `conftest.py`
- B) `setup.py`
- C) `__main__.py`
- D) `README`

<details><summary>Ответ</summary>

**A.** pytest находит его сам.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что показывает `--durations`?

- A) Мутантов
- B) Самые медленные тесты
- C) Покрытие
- D) Память

<details><summary>Ответ</summary>

**B.** Для оптимизации.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем `--strict-markers`?

- A) Запрещает skip
- B) Включает параллельность
- C) Опечатка в маркере становится ошибкой
- D) Ускоряет

<details><summary>Ответ</summary>

**C.** Иначе тест молча не отберётся.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает `-n 4`?

- A) 4 повтора
- B) 4 теста
- C) 4 маркера
- D) Запускает 4 процесса

<details><summary>Ответ</summary>

**D.** Нужен xdist.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что изменится при новом поле `Order`?

- A) Только билдер
- B) Все тесты
- C) Конфигурация CI
- D) Маркеры

<details><summary>Ответ</summary>

**A.** Тесты не зависят от полного конструктора.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему тест падает только параллельно?

- A) Ошибка маркера
- B) Общий ресурс
- C) Медленный CPU
- D) Меньше памяти всегда

<details><summary>Ответ</summary>

**B.** Файл, порт или база.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где `session`-фикстуры при xdist?

- A) В главном процессе
- B) Не работают
- C) В каждом процессе свои
- D) Одна на всех

<details><summary>Ответ</summary>

**C.** Процессы не делят память.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что выносить на этап PR?

- A) Только нагрузочные
- B) Ничего
- C) Только E2E
- D) Быстрые и интеграционные

<details><summary>Ответ</summary>

**D.** Баланс времени и сигнала.
→ [Экспертная](expert.ru.md)

</details>
