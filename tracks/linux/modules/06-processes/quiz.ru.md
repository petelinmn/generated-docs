---
title: "Квиз: Процессы и сигналы"
lang: ru
track: linux
kind: module
doc: quiz
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-03
---

# Квиз: Процессы и сигналы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой сигнал `kill` посылает по умолчанию?

- A) `INT` (2)
- B) `TERM` (15)
- C) `KILL` (9)
- D) `HUP` (1)

<details><summary>Ответ</summary>

**B.** Это вежливая просьба завершиться.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой код выхода у процесса, убитого `kill -9`?

- A) 143
- B) 0
- C) 137
- D) 9

<details><summary>Ответ</summary>

**C.** 128 + 9 = 137.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что содержит `$!`?

- A) PID оболочки
- B) Код выхода
- C) PID родителя
- D) PID последнего фонового процесса

<details><summary>Ответ</summary>

**D.** `$$` — оболочка, `$PPID` — родитель оболочки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `kill -0 PID`?

- A) Проверяет существование процесса
- B) Завершает процесс
- C) Приостанавливает процесс
- D) Ничего не проверяет

<details><summary>Ответ</summary>

**A.** Сигнал не посылается; код выхода 0 или 1.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `trap '' TERM` в скрипте?

- A) Ничего
- B) Игнорирует `TERM`
- C) Ловит `TERM` и выходит
- D) Блокирует `KILL`

<details><summary>Ответ</summary>

**B.** `KILL` по-прежнему работает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что значит `Z` в `STAT`?

- A) Остановлен
- B) Высокий приоритет
- C) Зомби
- D) Сон

<details><summary>Ответ</summary>

**C.** Процесс завершился, но родитель не забрал код.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как избавиться от зомби?

- A) `kill -9` зомби
- B) `renice`
- C) Перезапустить `ps`
- D) Разобраться с родителем

<details><summary>Ответ</summary>

**D.** Зомби уже мёртв; его убирает `wait` родителя или усыновление PID 1.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой сигнал переводит процесс в состояние `T`?

- A) `STOP`
- B) `TERM`
- C) `USR1`
- D) `CONT`

<details><summary>Ответ</summary>

**A.** `CONT` возвращает его в работу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `nohup`?

- A) Ловит `KILL`
- B) Игнорирует `HUP`, процесс переживает терминал
- C) Повышает приоритет
- D) Запускает в контейнере

<details><summary>Ответ</summary>

**B.** Для служб лучше systemd.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `yes | head -1` даёт `PIPESTATUS` `141 0`?

- A) Ошибка в `bash`
- B) `yes` убит `KILL`
- C) `yes` получил `SIGPIPE` (128+13)
- D) `head` упал

<details><summary>Ответ</summary>

**C.** Читающая сторона закрылась раньше.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему `wait 99999` возвращает 127?

- A) Такого PID не бывает
- B) `wait` не принимает числа
- C) Нет прав
- D) Процесс не дочерний для оболочки

<details><summary>Ответ</summary>

**D.** `wait` ждёт только своих потомков.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что особенного в PID 1?

- A) Ядро не доставляет ему сигналы без обработчика
- B) Его нельзя запустить
- C) Он не может иметь потомков
- D) Он всегда root в `nice -20`

<details><summary>Ответ</summary>

**A.** В контейнере приложение как PID 1 должно обрабатывать `TERM` само.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Как отличить процесс, запущенный через `exec -a`?

- A) Отличить нельзя
- B) Различаются `comm` и `args` в `ps`
- C) Он помечен `Z`
- D) Он получает PID 1

<details><summary>Ответ</summary>

**B.** `pkill -f` ищет по `args`, `pkill` без `-f` — по `comm`.
→ [Экспертная теория](expert.ru.md)

</details>
