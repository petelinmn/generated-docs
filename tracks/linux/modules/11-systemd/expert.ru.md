---
title: "systemd: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# systemd: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: systemd 259 (Ubuntu 26.04).

## Справочник

### Типы юнитов

| Тип | Назначение |
|---|---|
| `.service` | служба |
| `.timer` | расписание для службы |
| `.target` | точка синхронизации, группа юнитов (`multi-user.target`) |
| `.socket` | запуск службы по входящему соединению |
| `.mount`, `.automount` | точки монтирования |
| `.path` | запуск при изменении файла |
| `.slice`, `.scope` | группировка процессов по cgroup |

### `[Service]`

| Ключ | Смысл |
|---|---|
| `Type=simple/exec/forking/oneshot/notify` | как определять готовность |
| `ExecStart`, `ExecStartPre`, `ExecReload`, `ExecStop` | команды |
| `User`, `Group`, `WorkingDirectory` | идентичность и каталог |
| `Environment`, `EnvironmentFile` | переменные |
| `Restart`, `RestartSec`, `StartLimitBurst`, `StartLimitIntervalSec` | перезапуск и его лимиты |
| `TimeoutStartSec`, `TimeoutStopSec`, `KillSignal` | таймауты и сигнал остановки (по умолчанию `SIGTERM`, 90 с) |
| `NoNewPrivileges`, `ProtectSystem`, `ProtectHome`, `PrivateTmp` | изоляция |
| `MemoryMax`, `CPUQuota` | ресурсы (cgroup) |

### `[Unit]` и `[Install]`

| Ключ | Смысл |
|---|---|
| `After`, `Before` | только порядок |
| `Wants`, `Requires`, `BindsTo` | зависимость (мягкая, жёсткая, связанная) |
| `WantedBy`, `RequiredBy` | куда подключить при `enable` |

### `[Timer]`

| Ключ | Смысл |
|---|---|
| `OnCalendar` | календарь (`daily`, `Mon..Fri 09:00`) |
| `OnBootSec`, `OnActiveSec`, `OnUnitActiveSec` | относительное время |
| `Persistent=true` | выполнить пропущенный запуск после включения машины |
| `RandomizedDelaySec`, `AccuracySec` | разброс и точность |

### Команды

| Команда | Назначение |
|---|---|
| `systemctl start/stop/restart/reload` | управление |
| `systemctl enable/disable [--now]`, `mask/unmask` | автозапуск, запрет |
| `systemctl status/show -p/cat/is-active/is-enabled/is-failed` | состояние |
| `systemctl --failed`, `list-units`, `list-timers`, `reset-failed` | обзор |
| `systemctl edit`, `daemon-reload` | изменения |
| `journalctl -u -f -n -p --since -b -o` | журнал |
| `systemd-analyze verify/calendar/blame/security` | анализ |
| `systemd-run [--unit] [--wait]` | временные юниты |

## Внутреннее устройство

- **PID 1:** systemd строит граф зависимостей юнитов и запускает их параллельно; `After=` задаёт порядок, `Wants=`/`Requires=` — что тянуть.
- **cgroup:** каждая служба живёт в своей cgroup, поэтому systemd останавливает все её процессы, а не только главный.
- **Журнал** (`systemd-journald`) собирает stdout/stderr служб, сообщения ядра и syslog в бинарный индексированный формат.
- **Остановка:** `KillSignal` (по умолчанию 15 = `SIGTERM`), через `TimeoutStopSec` (90 с) — `SIGKILL`.
- **Приоритет каталогов:** `/etc/systemd/system` > `/run/systemd/system` > `/usr/lib/systemd/system`.

## Подвохи

### `mask` не работает для юнита из `/etc`

```console
$ systemctl mask broken
Failed to mask unit: File '/etc/systemd/system/broken.service' already exists
$ systemctl mask cron && systemctl start cron; echo exit=$?
Created symlink '/etc/systemd/system/cron.service' → '/dev/null'.
Failed to start cron.service: Unit cron.service is masked.
exit=1
```

Маска — симлинк на `/dev/null` в `/etc/systemd/system`, поэтому юнит, чей файл уже лежит там, замаскировать нельзя. Для пакетного `cron` всё сработало.

### `verify` предупреждает, но код 0

```console
$ systemd-analyze verify /tmp/bad.service; echo exit=$?
/tmp/bad.service:3: Failed to parse Restart=sometimes, ignoring: Invalid argument
exit=0
```

Неверная настройка игнорируется, а юнит загружается со значением по умолчанию. Читайте вывод.

### Коды `is-active` и `is-enabled`

`systemctl is-active` для остановленной службы вернул 3, `is-enabled` для выключенной — 1. В скриптах проверяйте код, а не текст.

### `stop` против `kill`

```console
$ systemctl kill -s TERM hello; sleep 0.5; systemctl is-active hello
inactive
```

`systemctl kill` шлёт сигнал всем процессам службы. Приложение вышло с кодом 0 по своему обработчику, поэтому `on-failure` перезапуск не запустил.

### `%` и спецификаторы

`ExecStart=/bin/sh -c 'echo $(date +%s)'` подставит вместо `%s` спецификатор systemd — оболочку пользователя (в проверке `echo spec=%s` дал `spec=/bin/bash`, а `%%s` — литерал `%s`), а не формат `date`. Литерал — `%%`.

### Значения по умолчанию остановки

```console
$ systemctl show hello -p Restart -p KillSignal -p TimeoutStopUSec
Restart=on-failure
TimeoutStopUSec=1min 30s
KillSignal=15
```

Если приложение игнорирует `SIGTERM`, `stop` будет ждать 90 секунд.

## Компромиссы и альтернативы

- **Таймеры или cron:** таймеры богаче (журнал, зависимости, `Persistent=`), cron проще и привычнее.
- **systemd или supervisord/runit:** systemd уже есть в системе; другие — в контейнерах и минимальных системах.
- **Служба на хосте или контейнер:** контейнер упаковывает зависимости; оркестраторы берут на себя перезапуск.
- **Журнал или файлы логов:** журнал индексирован и централизован; для долгого хранения — отправка во внешнюю систему.

## Вопросы с собеседований

<details><summary>1. Чем `start` отличается от `enable`?</summary>

`start` запускает сейчас, `enable` создаёт симлинк в `*.wants/` для запуска при загрузке; `enable --now` делает оба.

→ [Основы](basics.ru.md#автозагрузка-enable)

</details>

<details><summary>2. Зачем `daemon-reload`?</summary>

systemd кэширует юниты; после правки файлов их нужно перечитать.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>3. Где лежат свои юниты, а где пакетные?</summary>

Свои и переопределения — `/etc/systemd/system/`, пакетные — `/usr/lib/systemd/system/`; `/etc` имеет приоритет.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>4. Что такое drop-in?</summary>

Файл `имя.service.d/*.conf`, который дополняет или переопределяет настройки юнита без правки оригинала.

→ [Продвинутый](advanced.ru.md#drop-in-изменить-без-правки-оригинала)

</details>

<details><summary>5. Чем `Restart=on-failure` отличается от `always`?</summary>

`on-failure` — при ненулевом коде, сигнале, таймауте; `always` — и при коде 0.

→ [Продвинутый](advanced.ru.md#перезапуск-при-сбое)

</details>

<details><summary>6. Перезапустит ли `on-failure` службу после `systemctl stop`?</summary>

Нет: ручная остановка — не сбой.

→ [Продвинутый](advanced.ru.md#перезапуск-при-сбое)

</details>

<details><summary>7. Как посмотреть логи службы за последние 10 минут?</summary>

`journalctl -u имя --since "10 min ago"`.

→ [Основы](basics.ru.md#журнал)

</details>

<details><summary>8. Как найти все упавшие юниты?</summary>

`systemctl --failed`; сбросить — `systemctl reset-failed`.

→ [Продвинутый](advanced.ru.md#упавшая-служба)

</details>

<details><summary>9. Чем таймер systemd лучше cron?</summary>

Логи в журнале, зависимости, `Persistent=` для пропущенных запусков, проверка `systemd-analyze calendar`, учёт ресурсов.

→ [Продвинутый](advanced.ru.md#таймеры)

</details>

<details><summary>10. Что значат типы `simple`, `forking`, `oneshot`, `notify`?</summary>

`simple` — главный процесс из `ExecStart`; `forking` — процесс уходит в фон, systemd следит за потомком; `oneshot` — разовая задача; `notify` — служба сама сообщает о готовности.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>11. Почему `%` в `ExecStart` надо удваивать?</summary>

`%` — спецификатор systemd (`%n`, `%i`…); литерал пишут как `%%`.

→ [Продвинутый](advanced.ru.md#таймеры)

</details>

<details><summary>12. Чем `mask` отличается от `disable`?</summary>

`disable` убирает автозапуск, `mask` делает юнит незапускаемым вообще (симлинк на `/dev/null`).

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>13. Какой код вернёт `systemctl is-active` для остановленной службы?</summary>

3 (`inactive`); это удобно в скриптах.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Ловит ли `systemd-analyze verify` неверное значение `Restart=`?</summary>

Печатает предупреждение, но в нашем запуске вернул код 0 — смотрите на вывод, а не только на код.

→ [Экспертный](expert.ru.md#подвохи)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Аналоги: [Docker: конфигурация во время выполнения](../../../docker/modules/10-runtime-configuration/overview.ru.md)

## Источники

- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.kill(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.kill.html)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd-journald.service(8)](https://www.freedesktop.org/software/systemd/man/latest/systemd-journald.service.html)
