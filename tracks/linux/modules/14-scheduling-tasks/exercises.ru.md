---
title: "Упражнения: Планирование задач"
lang: ru
track: linux
kind: module
doc: exercises
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Упражнения: Планирование задач

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Расписание по будням

**Задача:** запишите crontab-строку: скрипт `/opt/report.sh` в 09:15 по будням.

**Ожидаемый результат:** одна строка из шести частей.

<details><summary>Подсказка</summary>

дни недели 1-5.

</details>

<details><summary>Решение</summary>

```console
$ echo '15 9 * * 1-5 /opt/report.sh' | crontab -
$ crontab -l
15 9 * * 1-5 /opt/report.sh
$ crontab -r
```

</details>

## 2. Наверстать пропуск

**Задача:** напишите секцию `[Timer]` для ежедневного запуска, который догоняет пропуски.

**Ожидаемый результат:** две директивы.

<details><summary>Подсказка</summary>

`OnCalendar` и `Persistent`.

</details>

<details><summary>Решение</summary>

```console
$ printf '%s\n' '[Timer]' 'OnCalendar=daily' 'Persistent=true' '[Install]' 'WantedBy=timers.target' > /etc/systemd/system/daily.timer
$ printf '%s\n' '[Service]' 'Type=oneshot' 'ExecStart=/bin/true' > /etc/systemd/system/daily.service
$ systemctl daemon-reload
$ systemctl enable --now daily.timer 2>/dev/null
$ systemctl show daily.timer -p Persistent -p ActiveState
ActiveState=active
Persistent=yes
```

</details>

## 3. Один экземпляр

**Задача:** запустите команду так, чтобы второй запуск не ждал и вернул код 1.

**Ожидаемый результат:** код возврата 1 у второго.

<details><summary>Подсказка</summary>

`flock -n <file> <command>`.

</details>

<details><summary>Решение</summary>

```console
$ flock -n /lab/x.lock sleep 3 & sleep 1; flock -n /lab/x.lock true; echo "exit=$?"; wait
exit=1
```

</details>
