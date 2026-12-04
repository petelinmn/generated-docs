---
title: "Квиз: Скорость и монорепозитории"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-04
---

# Квиз: Скорость и монорепозитории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Jobs: build 6 мин; unit 8 (needs build); e2e 15 (needs build). Сколько длится конвейер?

- A) 14 мин
- B) 21 мин
- C) 29 мин
- D) 15 мин

<details><summary>Ответ</summary>

**B.** Критический путь build → e2e.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 В том же конвейере unit ускорили до 2 минут. Сколько теперь?

- A) 8 мин
- B) 23 мин
- C) 21 мин
- D) 15 мин

<details><summary>Ответ</summary>

**C.** unit не на критическом пути.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `concurrency` с `cancel-in-progress: true` в PR?

- A) Запускает jobs параллельно
- B) Кэширует результаты
- C) Повторяет упавшие jobs
- D) Отменяет запуск для старого коммита, когда пришёл новый

<details><summary>Ответ</summary>

**D.** Экономит минуты и ожидание.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Workflow с `paths: [docs/**]` обязателен в защите ветки. PR меняет только `src/`. Что будет?

- A) Проверка в Pending, слияние заблокировано
- B) Проверка проходит
- C) Workflow запускается
- D) Проверка падает

<details><summary>Ответ</summary>

**A.** Пропущенный workflow не создаёт проверку.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Сколько по умолчанию хранится кэш, к которому не обращались?

- A) Бессрочно
- B) 7 дней
- C) 24 часа
- D) 30 дней

<details><summary>Ответ</summary>

**B.** Плюс лимит 10 ГБ на репозиторий.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Зависимости: api → core, web → api. Изменён `core`. Что затронуто?

- A) core и api
- B) Всё, включая docs
- C) core, api, web
- D) Только core

<details><summary>Ответ</summary>

**C.** Зависимые — транзитивно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему итоговый job `ci-ok` нужен с `if: always()`?

- A) Чтобы он запускался первым
- B) Чтобы кэш сохранялся
- C) Это не нужно
- D) Иначе при падении test он будет skipped, а skipped засчитывается как успех

<details><summary>Ответ</summary>

**D.** Проверять `needs.*.result`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Файлы тестов 210, 180, 95, 90, 60 с. Почему делить по количеству плохо?

- A) Долгие файлы могут попасть в один шард, время задаёт самый медленный
- B) Это запрещено
- C) Тесты упадут
- D) Это не плохо

<details><summary>Ответ</summary>

**A.** Делить по времени.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Тест проходит отдельно и падает после другого теста. Вероятная причина?

- A) Нехватка памяти
- B) Общее состояние между тестами
- C) Медленный раннер
- D) Кэш pip

<details><summary>Ответ</summary>

**B.** `setUp` с известным состоянием.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем `fetch-depth: 0` в job, который считает затронутые пакеты?

- A) Для скорости
- B) Не нужен
- C) Для `git diff base...HEAD` нужна история до общего предка
- D) Для кэша

<details><summary>Ответ</summary>

**C.** По умолчанию клонируется один коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Workflow запускается только на `pull_request` и сохраняет кэш. Почему новые PR всегда с промахом?

- A) Ключ слишком длинный
- B) Кэш удаляется через час
- C) Нужен `lookup-only`
- D) Кэш PR недоступен другим PR; main кэш не сохранял

<details><summary>Ответ</summary>

**D.** Сохранять из main.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Можно ли перезаписать кэш по существующему ключу?

- A) Нет, нужен новый ключ
- B) Да, всегда
- C) Да, с `fail-on-cache-miss`
- D) Только в main

<details><summary>Ответ</summary>

**A.** Записи неизменяемы.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 В PR изменено 5000 файлов, нужный файл не в первых 3000. Workflow с `paths`?

- A) Запустится дважды
- B) Не запустится
- C) Запустится всегда
- D) Упадёт с ошибкой

<details><summary>Ответ</summary>

**B.** Ограничение diff — 3000 файлов.
→ [Экспертная теория](expert.ru.md)

</details>
