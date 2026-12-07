---
title: "Квиз: Автоматические релизы"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: Автоматические релизы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `feat:` после `v1.4.2` даёт:

- A) 1.4.2
- B) 1.5.0
- C) 1.4.3
- D) 2.0.0

<details><summary>Ответ</summary>

**B.** Minor обнуляет patch.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Только `docs:` после релиза:

- A) Minor
- B) Major
- C) Релиза нет
- D) Patch

<details><summary>Ответ</summary>

**C.** Тип не вызывает релиз.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `--dry-run`?

- A) Публикует черновик
- B) Удаляет теги
- C) Запускает тесты
- D) Вычисляет и показывает без публикации

<details><summary>Ответ</summary>

**D.** Теги не создаются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Как гарантированно получить major в конфигурации по умолчанию?

- A) Подвал `BREAKING CHANGE:`
- B) `feat!:`
- C) Заглавными буквами
- D) Тип `major:`

<details><summary>Ответ</summary>

**A.** Подвал понимают оба пресета.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что нужно пресету conventionalcommits?

- A) Python
- B) Отдельный npm-пакет
- C) Платная подписка
- D) Ничего

<details><summary>Ответ</summary>

**B.** Пресет не входит в набор по умолчанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Squash-слияние: что анализируется?

- A) Название ветки
- B) Комментарии ревью
- C) Сообщение итогового коммита
- D) Все исходные коммиты

<details><summary>Ответ</summary>

**C.** В `main` один коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Версия `1.2.0-beta.1` получается:

- A) Из любой ветки
- B) Из pull request
- C) Только вручную
- D) Из ветки предрелиза

<details><summary>Ответ</summary>

**D.** Ветка объявлена `prerelease`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Релиз создан, workflow `on: release` молчит. Почему?

- A) Релиз создан с `GITHUB_TOKEN`
- B) Релизы не вызывают событий
- C) Нужен `fetch-depth`
- D) Сбой GitHub

<details><summary>Ответ</summary>

**A.** Защита от рекурсии.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Выпущена плохая версия. Что делать?

- A) Ничего
- B) Выпустить исправляющую
- C) Переставить тег
- D) Удалить историю

<details><summary>Ответ</summary>

**B.** Опубликованное неизменяемо.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Мелкий клон приведёт к тому, что:

- A) Ничего не изменится
- B) Тег удалится
- C) Прошлый тег не найден, версия вычислена неверно или сбой
- D) Релиз станет быстрее и верным

<details><summary>Ответ</summary>

**C.** Анализ опирается на теги.
→ [Экспертная теория](expert.ru.md)

</details>
