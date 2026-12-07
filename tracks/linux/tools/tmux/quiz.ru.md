---
title: "Квиз: tmux"
lang: ru
track: linux
kind: library
doc: quiz
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Квиз: tmux

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит с командой в tmux при обрыве SSH?

- A) Перезапускается
- B) Продолжает работать
- C) Получает SIGHUP
- D) Приостанавливается

<details><summary>Ответ</summary>

**B.** Сервер tmux остаётся.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как подключиться к сессии `work`?

- A) `tmux ls work`
- B) `tmux kill-session -t work`
- C) `tmux attach -t work`
- D) `tmux new -s work`

<details><summary>Ответ</summary>

**C.** `new` создаёт.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `prefix z`?

- A) Приостанавливает процесс
- B) Закрывает окно
- C) Отсоединяет
- D) Разворачивает панель

<details><summary>Ответ</summary>

**D.** Повторное нажатие возвращает.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой файл настраивает tmux пользователя?

- A) `~/.tmux.conf`
- B) `~/.bashrc`
- C) `/etc/screenrc`
- D) `~/.inputrc`

<details><summary>Ответ</summary>

**A.** Читается при старте сервера.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как отправить команду в панель из скрипта?

- A) `tmux type`
- B) `tmux send-keys … Enter`
- C) `tmux exec`
- D) `echo > tmux`

<details><summary>Ответ</summary>

**B.** `Enter` — отдельный аргумент.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как прочитать содержимое панели?

- A) `list-panes`
- B) `cat /dev/tmux`
- C) `capture-pane -p`
- D) `show-buffer -a`

<details><summary>Ответ</summary>

**C.** `-p` печатает в stdout.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как не создать дубликат сессии в скрипте?

- A) Удалить все сессии
- B) Перезагрузить сервер
- C) Это невозможно
- D) Проверить `has-session`

<details><summary>Ответ</summary>

**D.** Или `new -A`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Увеличили `history-limit`, а в старой панели история та же. Почему?

- A) Опция действует на новые панели
- B) Нужен root
- C) Опция не существует
- D) Только для мыши

<details><summary>Ответ</summary>

**A.** Размер задаётся при создании.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Кто владеет псевдотерминалом программы в панели?

- A) init
- B) Сервер tmux
- C) sshd
- D) Клиент tmux

<details><summary>Ответ</summary>

**B.** Поэтому клиент можно закрыть.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что даёт доступ к вашему сокету tmux другому пользователю?

- A) Ничего
- B) Доступ к конфигу
- C) Полное управление вашими оболочками
- D) Только чтение экрана

<details><summary>Ответ</summary>

**C.** Относитесь к сокету как к паролю.
→ [Экспертная теория](expert.ru.md)

</details>
