---
title: "Квиз: systemd-сервис для приложения"
lang: ru
track: linux
kind: recipe
doc: quiz
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# Квиз: systemd-сервис для приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая секция нужна для `enable`?

- A) `[Timer]`
- B) `[Install]`
- C) `[Unit]`
- D) `[Service]`

<details><summary>Ответ</summary>

**B.** В ней `WantedBy=`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где смотреть логи сервиса?

- A) `systemctl log`
- B) `dmesg`
- C) `journalctl -u имя`
- D) `/var/log/systemd.txt`

<details><summary>Ответ</summary>

**C.** stdout попадает в журнал.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Куда положить свой unit-файл?

- A) `/usr/lib/systemd/system`
- B) `/var/lib/systemd`
- C) `/etc/init.d`
- D) `/etc/systemd/system`

<details><summary>Ответ</summary>

**D.** `/usr/lib` — для пакетов.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как должно работать приложение под systemd?

- A) На переднем плане
- B) Демоном с двойным fork
- C) Через nohup
- D) В tmux

<details><summary>Ответ</summary>

**A.** systemd сам управляет процессом.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `Restart=on-failure`, программа вышла с кодом 0. Что будет?

- A) Перезагрузится сервер
- B) Не перезапустится
- C) Перезапустится
- D) Перейдёт в failed

<details><summary>Ответ</summary>

**B.** Для этого `Restart=always`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сервис в `failed` после множества перезапусков. Что нужно после исправления?

- A) `disable`
- B) Удалить журнал
- C) `reset-failed` и `start`
- D) Перезагрузка машины

<details><summary>Ответ</summary>

**C.** Счётчик ограничения запусков сбрасывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как изменить юнит из пакета?

- A) Править в `/usr/lib`
- B) Удалить пакет
- C) Никак
- D) Drop-in через `systemctl edit`

<details><summary>Ответ</summary>

**D.** Обновление пакета перезаписывает `/usr/lib`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что ограничивает `MemoryMax=`?

- A) Память всех процессов сервиса
- B) Только главного процесса
- C) Размер журнала
- D) Диск

<details><summary>Ответ</summary>

**A.** Это лимит cgroup.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `ExecStart=/usr/bin/app > /var/log/app.log` приведёт к:

- A) Дублированию лога
- B) `>` и путь уйдут программе аргументами
- C) Перенаправлению
- D) Ошибке синтаксиса systemd

<details><summary>Ответ</summary>

**B.** Оболочки нет; есть `StandardOutput=`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Приложению нужна сеть при старте. Что указать?

- A) `Type=oneshot`
- B) `RestartSec=0`
- C) `Wants=` и `After=network-online.target`
- D) Только `After=network.target`

<details><summary>Ответ</summary>

**C.** И всё равно приложение должно повторять подключения.
→ [Экспертная теория](expert.ru.md)

</details>
