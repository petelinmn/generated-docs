---
title: "Квиз: Claude Code как инструмент"
lang: ru
track: claude
kind: library
doc: quiz
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Квиз: Claude Code как инструмент

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как получить один ответ и выйти?

- A) `claude --once`
- B) `claude -p "..."`
- C) `claude -c "..."`
- D) `claude -r "..."`

<details><summary>Ответ</summary>

**B.** `-p` — это `--print`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где лежат общие для команды настройки?

- A) Только в облаке
- B) В переменной окружения
- C) В репозитории, в `.claude/settings.json`
- D) В домашнем каталоге

<details><summary>Ответ</summary>

**C.** Домашние настройки личные.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой формат удобен скрипту?

- A) `text` с regex
- B) `--verbose`
- C) `--debug`
- D) `--output-format json`

<details><summary>Ответ</summary>

**D.** Структурированный результат.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Для чего Agent SDK?

- A) Встроить агента в свою программу
- B) Установить расширение
- C) Хранить настройки
- D) Считать токены

<details><summary>Ответ</summary>

**A.** CLI — для людей и скриптов.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `-p` завершился с кодом 0, но тесты не запускались. Почему возможно?

- A) Модель не та
- B) Инструмент был отклонён разрешениями
- C) Это невозможно
- D) Не хватило денег

<details><summary>Ответ</summary>

**B.** Смотрите `permission_denials`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `--max-budget-usd`?

- A) Ограничивает время
- B) Ограничивает размер файлов
- C) Ограничивает расход на API в `-p`
- D) Выбирает тариф

<details><summary>Ответ</summary>

**C.** Работает только с `--print`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Две параллельные задачи в одном репозитории. Что сделать?

- A) Запустить в одном каталоге
- B) Использовать `--bare`
- C) Увеличить effort
- D) Дать каждой свой worktree

<details><summary>Ответ</summary>

**D.** Иначе правки пересекутся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `/web-setup`?

- A) Передаёт токен `gh` в аккаунт Claude
- B) Создаёт сайт
- C) Ставит расширение браузера
- D) Клонирует репозиторий локально

<details><summary>Ответ</summary>

**A.** Оцените права токена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Нужно искать, какая кастомизация ломает сессию.

- A) `--ide`
- B) `--safe-mode`
- C) `--bg`
- D) `--fork-session`

<details><summary>Ответ</summary>

**B.** Отключает кастомизации.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 В CI запрет из `settings.json` не сработал. Вероятная причина?

- A) Нужен `--verbose`
- B) JSON чувствителен к пробелам
- C) Файл не прошёл проверку и был молча пропущен
- D) `deny` не работает в CI

<details><summary>Ответ</summary>

**C.** Проверяйте файл отдельно.
→ [Экспертная теория](expert.ru.md)

</details>
