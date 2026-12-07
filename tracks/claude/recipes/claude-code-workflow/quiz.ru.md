---
title: "Квиз: Автоматизация репозитория с Claude Code"
lang: ru
track: claude
kind: recipe
doc: quiz
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Квиз: Автоматизация репозитория с Claude Code

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого принуждает, а не просит?

- A) комментарий в коде
- B) hook
- C) `CLAUDE.md`
- D) описание skill

<details><summary>Ответ</summary>

**B.** Hook выполняет программа.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой файл не коммитят?

- A) `CLAUDE.md`
- B) `SKILL.md`
- C) `.claude/settings.local.json`
- D) `.claude/settings.json`

<details><summary>Ответ</summary>

**C.** Он личный.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что получает hook на вход?

- A) аргументы командной строки с путём
- B) ничего
- C) HTTP-запрос от модели
- D) JSON на stdin

<details><summary>Ответ</summary>

**D.** Событие и аргументы инструмента.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Куда писать объяснение блокировки?

- A) в stderr
- B) в stdout
- C) в `CLAUDE.md`
- D) в имя файла

<details><summary>Ответ</summary>

**A.** Его увидит модель.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Hook выходит с кодом 1. Что с вызовом?

- A) Повторяется
- B) Он не блокируется
- C) Блокируется
- D) Сессия завершается

<details><summary>Ответ</summary>

**B.** Блокирует только 2.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Stop-hook всегда возвращает 2 при красных тестах и не смотрит на флаг. Риск?

- A) Никакого
- B) Пропуск тестов
- C) Бесконечный цикл
- D) Удаление файлов

<details><summary>Ответ</summary>

**C.** Нужен `stop_hook_active`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Защитный hook стоит на `Edit|Write`. Что он пропустит?

- A) Вызов Edit
- B) Вызов Write
- C) Ничего
- D) Изменение файла командой Bash

<details><summary>Ответ</summary>

**D.** Matcher сравнивается с именем инструмента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `timeout-minutes` в job?

- A) Ограничить затраты зависшего запуска
- B) Ускорить модель
- C) Для кэша
- D) Этого требует action

<details><summary>Ответ</summary>

**A.** Предохранитель.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 В `settings.json` лишняя запятая. Что будет в `claude -p`?

- A) Сработают только `deny`
- B) Файл проигнорируется без ошибки
- C) Запуск упадёт
- D) Запятую исправят

<details><summary>Ответ</summary>

**B.** Пропадают и hooks, и запреты.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что надёжнее всего не даст изменить main?

- A) `deny` для `git push`
- B) Описание skill
- C) Защита ветки на стороне репозитория
- D) Фраза в `CLAUDE.md`

<details><summary>Ответ</summary>

**C.** Не зависит от клиента.
→ [Экспертная теория](expert.ru.md)

</details>
