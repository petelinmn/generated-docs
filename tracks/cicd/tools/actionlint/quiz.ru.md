---
title: "Квиз: actionlint"
lang: ru
track: cicd
kind: library
doc: quiz
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: actionlint

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужен ли доступ к GitHub?

- A) Да, всегда онлайн
- B) Нет
- C) Да, токен
- D) Только для приватных репозиториев

<details><summary>Ответ</summary>

**B.** Анализ статический.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой код возврата при замечаниях?

- A) 100
- B) Всегда 0
- C) 1
- D) 0

<details><summary>Ответ</summary>

**C.** CI упадёт.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что найдёт actionlint?

- A) Неверный пароль в секрете
- B) Падающий юнит-тест
- C) Нехватку диска на runner
- D) `branch` вместо `branches`

<details><summary>Ответ</summary>

**D.** Это ошибка схемы.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Почему `run: echo "${{ github.event.issue.title }}"` опасен?

- A) Текст станет частью скрипта
- B) Переполнит лог
- C) Раскроет секрет сам по себе
- D) Не опасен в кавычках

<details><summary>Ответ</summary>

**A.** Подстановка происходит до shell.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Job читает `needs.build.outputs.x` без `needs`:

- A) Значение возьмётся из кэша
- B) actionlint сообщит об ошибке
- C) Всё работает
- D) GitHub сам добавит зависимость

<details><summary>Ответ</summary>

**B.** Контекст `needs` пуст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как объявить метку `gpu-large`?

- A) Комментарием в workflow
- B) Никак
- C) В `self-hosted-runner.labels` конфигурации
- D) В secrets

<details><summary>Ответ</summary>

**C.** Иначе метка считается неизвестной.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `-oneline`?

- A) Проверяет первую строку
- B) Объединяет файлы
- C) Только первую ошибку
- D) Одна строка на ошибку

<details><summary>Ответ</summary>

**D.** Удобно для программ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чистый отчёт actionlint означает:

- A) Статических ошибок не найдено
- B) Workflow точно сработает
- C) Секреты настроены
- D) Тесты пройдут

<details><summary>Ответ</summary>

**A.** Поведение не выполняется.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Зачем закреплять версию в CI?

- A) Чтобы отключить выражения
- B) Новые проверки не сломают сборку внезапно
- C) Старые быстрее
- D) Этого требует GitHub

<details><summary>Ответ</summary>

**B.** Воспроизводимость.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как отключить shellcheck-интеграцию?

- A) Удалить `run`
- B) Нельзя
- C) `-shellcheck=`
- D) `-no-shell`

<details><summary>Ответ</summary>

**C.** Пустое имя команды.
→ [Экспертная теория](expert.ru.md)

</details>
