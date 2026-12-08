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
updated: 2026-12-08
---

# Квиз: actionlint

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что проверяет actionlint без аргументов?

- A) Ничего
- B) Все workflow текущего репозитория
- C) Только `ci.yml`
- D) Все YAML на диске

<details><summary>Ответ</summary>

**B.** Он ищет `.github/workflows`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Нужен ли доступ к GitHub?

- A) Только для приватных репозиториев
- B) Да, всегда онлайн
- C) Нет
- D) Да, токен

<details><summary>Ответ</summary>

**C.** Анализ статический.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой код возврата при замечаниях?

- A) 0
- B) 100
- C) Всегда 0
- D) 1

<details><summary>Ответ</summary>

**D.** CI упадёт.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что найдёт actionlint?

- A) `branch` вместо `branches`
- B) Неверный пароль в секрете
- C) Падающий юнит-тест
- D) Нехватку диска на runner

<details><summary>Ответ</summary>

**A.** Это ошибка схемы.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `run: echo "${{ github.event.issue.title }}"` опасен?

- A) Не опасен в кавычках
- B) Текст станет частью скрипта
- C) Переполнит лог
- D) Раскроет секрет сам по себе

<details><summary>Ответ</summary>

**B.** Подстановка происходит до shell.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Job читает `needs.build.outputs.x` без `needs`:

- A) GitHub сам добавит зависимость
- B) Значение возьмётся из кэша
- C) actionlint сообщит об ошибке
- D) Всё работает

<details><summary>Ответ</summary>

**C.** Контекст `needs` пуст.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как объявить метку `gpu-large`?

- A) В secrets
- B) Комментарием в workflow
- C) Никак
- D) В `self-hosted-runner.labels` конфигурации

<details><summary>Ответ</summary>

**D.** Иначе метка считается неизвестной.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `-oneline`?

- A) Одна строка на ошибку
- B) Проверяет первую строку
- C) Объединяет файлы
- D) Только первую ошибку

<details><summary>Ответ</summary>

**A.** Удобно для программ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чистый отчёт actionlint означает:

- A) Тесты пройдут
- B) Статических ошибок не найдено
- C) Workflow точно сработает
- D) Секреты настроены

<details><summary>Ответ</summary>

**B.** Поведение не выполняется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Зачем закреплять версию в CI?

- A) Этого требует GitHub
- B) Чтобы отключить выражения
- C) Новые проверки не сломают сборку внезапно
- D) Старые быстрее

<details><summary>Ответ</summary>

**C.** Воспроизводимость.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как отключить shellcheck-интеграцию?

- A) `-no-shell`
- B) Удалить `run`
- C) Нельзя
- D) `-shellcheck=`

<details><summary>Ответ</summary>

**D.** Пустое имя команды.
→ [Экспертная теория](expert.ru.md)

</details>
