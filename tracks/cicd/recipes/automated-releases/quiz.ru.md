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
updated: 2026-12-08
---

# Квиз: Автоматические релизы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fix:` после `v1.4.2` даёт:

- A) Ничего
- B) 1.4.3
- C) 1.5.0
- D) 2.0.0

<details><summary>Ответ</summary>

**B.** Patch.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `feat:` после `v1.4.2` даёт:

- A) 2.0.0
- B) 1.4.2
- C) 1.5.0
- D) 1.4.3

<details><summary>Ответ</summary>

**C.** Minor обнуляет patch.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Только `docs:` после релиза:

- A) Patch
- B) Minor
- C) Major
- D) Релиза нет

<details><summary>Ответ</summary>

**D.** Тип не вызывает релиз.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `--dry-run`?

- A) Вычисляет и показывает без публикации
- B) Публикует черновик
- C) Удаляет теги
- D) Запускает тесты

<details><summary>Ответ</summary>

**A.** Теги не создаются.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как гарантированно получить major в конфигурации по умолчанию?

- A) Тип `major:`
- B) Подвал `BREAKING CHANGE:`
- C) `feat!:`
- D) Заглавными буквами

<details><summary>Ответ</summary>

**B.** Подвал понимают оба пресета.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно пресету conventionalcommits?

- A) Ничего
- B) Python
- C) Отдельный npm-пакет
- D) Платная подписка

<details><summary>Ответ</summary>

**C.** Пресет не входит в набор по умолчанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Squash-слияние: что анализируется?

- A) Все исходные коммиты
- B) Название ветки
- C) Комментарии ревью
- D) Сообщение итогового коммита

<details><summary>Ответ</summary>

**D.** В `main` один коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Версия `1.2.0-beta.1` получается:

- A) Из ветки предрелиза
- B) Из любой ветки
- C) Из pull request
- D) Только вручную

<details><summary>Ответ</summary>

**A.** Ветка объявлена `prerelease`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Релиз создан, workflow `on: release` молчит. Почему?

- A) Сбой GitHub
- B) Релиз создан с `GITHUB_TOKEN`
- C) Релизы не вызывают событий
- D) Нужен `fetch-depth`

<details><summary>Ответ</summary>

**B.** Защита от рекурсии.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Выпущена плохая версия. Что делать?

- A) Удалить историю
- B) Ничего
- C) Выпустить исправляющую
- D) Переставить тег

<details><summary>Ответ</summary>

**C.** Опубликованное неизменяемо.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Мелкий клон приведёт к тому, что:

- A) Релиз станет быстрее и верным
- B) Ничего не изменится
- C) Тег удалится
- D) Прошлый тег не найден, версия вычислена неверно или сбой

<details><summary>Ответ</summary>

**D.** Анализ опирается на теги.
→ [Экспертная теория](expert.ru.md)

</details>
