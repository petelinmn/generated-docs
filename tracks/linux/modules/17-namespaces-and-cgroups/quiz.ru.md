---
title: "Квиз: Namespaces и cgroups"
lang: ru
track: linux
kind: module
doc: quiz
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Квиз: Namespaces и cgroups

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что отвечает за «сколько памяти можно»?

- A) sudo
- B) cgroups
- C) namespaces
- D) chroot

<details><summary>Ответ</summary>

**B.** namespaces — про видимость.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой командой создать новый namespace?

- A) `chroot`
- B) `mount`
- C) `unshare`
- D) `nsenter`

<details><summary>Ответ</summary>

**C.** `nsenter` входит в существующий.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где находится дерево cgroup v2?

- A) `/proc/cgroups.d`
- B) `/etc/cgroup`
- C) `/var/cgroup`
- D) `/sys/fs/cgroup`

<details><summary>Ответ</summary>

**D.** Это виртуальная файловая система.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Имя хоста изолирует namespace:

- A) `uts`
- B) `ipc`
- C) `net`
- D) `mnt`

<details><summary>Ответ</summary>

**A.** UTS — имя узла.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Процесс превысил `memory.max` и освободить нечего. Что будет?

- A) Перезагрузится хост
- B) OOM killer убьёт процесс в группе
- C) Он замедлится
- D) Получит больше памяти

<details><summary>Ответ</summary>

**B.** Мягкий лимит — `memory.high`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Процесс превысил CPU-квоту. Что будет?

- A) Получит SIGTERM
- B) Квота увеличится
- C) Будет ждать следующего периода
- D) Будет убит

<details><summary>Ответ</summary>

**C.** CPU — сжимаемый ресурс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает запись PID в `cgroup.procs`?

- A) Убивает процесс
- B) Задаёт лимит
- C) Создаёт namespace
- D) Переносит процесс в группу

<details><summary>Ответ</summary>

**D.** Потомки наследуют группу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой параметр systemd соответствует `memory.max`?

- A) `MemoryMax=`
- B) `LimitAS=`
- C) `Nice=`
- D) `TasksMax=`

<details><summary>Ответ</summary>

**A.** `TasksMax` — это `pids.max`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `unshare --pid bash` без `--fork` приводит к:

- A) Перезагрузке
- B) Ошибкам fork после выхода первого потомка
- C) Полной изоляции
- D) PID 1 у самого bash

<details><summary>Ответ</summary>

**B.** Первый потомок становится init namespace и завершается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Root внутри user namespace может:

- A) Читать `/etc/shadow` хоста
- B) Загружать модули ядра
- C) Управлять только ресурсами своих namespaces
- D) Всё на хосте

<details><summary>Ответ</summary>

**C.** Снаружи это обычный UID.
→ [Экспертная теория](expert.ru.md)

</details>
