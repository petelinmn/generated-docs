---
title: "systemd: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# systemd: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков в той же среде.

## Перезапуск при сбое

```console
$ pid=$(systemctl show -p MainPID --value hello); kill -9 $pid; sleep 2.5; systemctl show hello -p NRestarts -p ActiveState
ActiveState=active
NRestarts=1
$ journalctl -u hello --no-pager -o cat | tail -4
hello.service: Failed with result 'signal'.
hello.service: Scheduled restart job, restart counter is at 1.
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
```

`Restart=on-failure` сработал после `SIGKILL`: systemd записал причину (`signal`) и через `RestartSec` поднял новый процесс. Обычный `systemctl stop` или выход с кодом 0 перезапуск не вызывают.

| `Restart=` | Когда перезапускать |
|---|---|
| `no` (по умолчанию) | никогда |
| `on-failure` | ненулевой код, сигнал, таймаут, watchdog |
| `on-abnormal` | сигнал, таймаут, watchdog (но не ненулевой код) |
| `always` | всегда, включая код 0 |

## Упавшая служба

```console
$ systemctl start broken; systemctl is-failed broken; systemctl --failed --no-legend --plain | grep broken
failed
broken.service               loaded failed failed broken.service
$ systemctl status broken --no-pager | grep -E "Active|Process"
     Active: failed (Result: exit-code) since <t>; 483ms ago
    Process: 224 ExecStart=/bin/false (code=exited, status=1/FAILURE)
$ systemctl reset-failed broken; systemctl is-failed broken
inactive
```

`systemctl --failed` — первый взгляд при проблемах; `reset-failed` сбрасывает состояние после исправления.

## Drop-in: изменить без правки оригинала

```console
$ mkdir -p /etc/systemd/system/hello.service.d
$ printf '[Service]\nEnvironment=GREETING=override\n' > /etc/systemd/system/hello.service.d/override.conf
$ systemctl daemon-reload; systemctl restart hello; journalctl -u hello --no-pager -o cat | tail -1
hello-app started, GREETING=override
$ systemctl cat hello --no-pager | grep -E "^#|GREETING"
# /etc/systemd/system/hello.service
Environment=GREETING=hi
# /etc/systemd/system/hello.service.d/override.conf
Environment=GREETING=override
```

`systemctl cat` показывает итоговый набор файлов. Интерактивно то же делает `systemctl edit hello`. Так переопределяют и юниты из пакетов (`/usr/lib/systemd/system/`), не трогая их файлы.

## Таймеры

`/etc/systemd/system/tick.service` и `tick.timer`:

```ini
[Unit]
Description=Tick
[Service]
Type=oneshot
ExecStart=/bin/sh -c 'echo tick at $(date +%%s)'
```

```ini
[Unit]
Description=Tick every 2 seconds
[Timer]
OnActiveSec=1
OnUnitActiveSec=2
AccuracySec=100ms
[Install]
WantedBy=timers.target
```

```console
$ systemctl start tick.timer; sleep 5.5; journalctl -u tick --no-pager -o cat | head -6
Starting tick.service - Tick...
tick at <ts>
tick.service: Deactivated successfully.
Finished tick.service - Tick.
Starting tick.service - Tick...
tick at <ts>
$ journalctl -u tick --no-pager -o cat | grep -c "^tick at"
3
```

- Таймер запускает одноимённую службу (`tick.timer` → `tick.service`).
- `OnActiveSec`/`OnUnitActiveSec` — относительное время, `OnCalendar` — календарное.
- `%` в unit-файле — спецсимвол, поэтому `date +%%s`.

```console
$ systemd-analyze calendar "Mon..Fri 09:00" --iterations=2
Normalized form: Mon..Fri *-*-* 09:00:00
    Next elapse: <date>
$ systemd-analyze calendar daily | grep Normalized
Normalized form: *-*-* 00:00:00
$ systemd-analyze calendar "*-*-* *:00/15:00" | grep Normalized
Normalized form: *-*-* *:00/15:00
```

`systemd-analyze calendar` проверяет выражение до того, как вы его включите. Список таймеров — `systemctl list-timers`.

## Разовые задачи: systemd-run

```console
$ systemd-run --unit=learn-once --wait --quiet /bin/sh -c "echo transient; exit 3"; echo exit=$?
exit=3
$ journalctl -u learn-once --no-pager -o cat | head -1
Started learn-once.service - [systemd-run] /bin/sh -c "echo transient; exit 3".
```

Временный юнит получает журнал и учёт ресурсов; с `--wait` возвращает код выхода команды.

## Лучшие практики

- Свои юниты — в `/etc/systemd/system/`, изменения пакетных — через drop-in.
- `User=` и ограничения безопасности (`NoNewPrivileges=`, `ProtectSystem=`, см. [экспертную теорию](expert.ru.md#справочник)).
- `Restart=on-failure` с разумным `RestartSec`.
- Логи — в stdout/stderr, чтение — `journalctl -u`.
- Проверяйте файлы `systemd-analyze verify`, расписания — `systemd-analyze calendar`.

## Частые ошибки

- ❌ `Restart=always` для разовых задач → ✅ `Type=oneshot` без перезапуска.
- ❌ Править файлы в `/usr/lib/systemd/system/` → ✅ drop-in в `/etc`.
- ❌ Забыть `%%` в `ExecStart` → ✅ экранировать `%`.
- ❌ Ждать, что `stop` вызовет перезапуск → ✅ перезапускают только сбои (по `Restart=`).

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [systemd.service(5): Restart=](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html#Restart=)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd.time(7): calendar events](https://www.freedesktop.org/software/systemd/man/latest/systemd.time.html)
- [systemd-run(1)](https://www.freedesktop.org/software/systemd/man/latest/systemd-run.html)
- [systemd-analyze(1)](https://www.freedesktop.org/software/systemd/man/latest/systemd-analyze.html)
