---
title: "Квиз: Консольная утилита"
lang: ru
track: javascript
kind: recipe
doc: quiz
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Консольная утилита

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда писать сообщения об ошибках?

- A) Никуда
- B) В stderr
- C) В stdout
- D) В файл рядом

<details><summary>Ответ</summary>

**B.** stdout остаётся чистым для данных.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой код возврата означает успех?

- A) 2
- B) -1
- C) 0
- D) 1

<details><summary>Ответ</summary>

**C.** Ненулевой код — признак ошибки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Каким типом приходит значение `--times 3` из `parseArgs`?

- A) Числом
- B) Булевым
- C) Массивом
- D) Строкой

<details><summary>Ответ</summary>

**D.** Числа приводят и проверяют сами.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `allowPositionals: true`?

- A) Разрешает аргументы без имени
- B) Включает цвет
- C) Отключает проверку
- D) Читает stdin

<details><summary>Ответ</summary>

**A.** Без него лишний аргумент — ошибка.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем запуск утилиты под `import.meta.main`?

- A) Для чтения stdin
- B) Чтобы импорт из теста не запускал утилиту
- C) Для ускорения
- D) Для цвета

<details><summary>Ответ</summary>

**B.** `main()` остаётся тестируемой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что означает `process.stdin.isTTY === undefined`?

- A) stdin закрыт
- B) Ошибка
- C) stdin перенаправлен (конвейер или файл)
- D) Терминал

<details><summary>Ответ</summary>

**C.** В терминале `true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для установки файла как команды?

- A) Расширение `.exe`
- B) Поле `main`
- C) Только `chmod`
- D) Поле `bin` и shebang

<details><summary>Ответ</summary>

**D.** `npm link` создаёт ссылку на команду.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как отличить ошибку пользователя от сбоя?

- A) Собственный класс ошибки и код 2 против 1
- B) По длине сообщения
- C) Никак
- D) По времени

<details><summary>Ответ</summary>

**A.** Так утилита ведёт себя предсказуемо в скриптах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `process.exit()` может потерять вывод?

- A) Не теряет
- B) Завершает процесс, не дожидаясь отложенных задач
- C) Не пишет в stdout
- D) Меняет код

<details><summary>Ответ</summary>

**B.** `exitCode` позволяет завершиться штатно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какой код принято возвращать при `Ctrl+C`?

- A) 2
- B) 255
- C) 130
- D) 0

<details><summary>Ответ</summary>

**C.** 128 + номер сигнала `SIGINT` (2).
→ [Экспертная теория](expert.ru.md)

</details>
