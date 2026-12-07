---
title: "systemd-сервис для приложения: экспертная теория"
lang: ru
track: linux
kind: recipe
doc: expert
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# systemd-сервис для приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник директив

| Группа | Директивы |
|---|---|
| Тип | `Type=simple/exec/forking/oneshot/notify/dbus/idle` |
| Команды | `ExecStartPre=`, `ExecStart=`, `ExecStartPost=`, `ExecReload=`, `ExecStop=`, `ExecStopPost=` |
| Перезапуск | `Restart=`, `RestartSec=`, `RestartSteps=`, `WatchdogSec=`, `SuccessExitStatus=` |
| Порядок и зависимости | `After=`, `Before=`, `Wants=`, `Requires=`, `BindsTo=` |
| Идентичность | `User=`, `Group=`, `DynamicUser=`, `SupplementaryGroups=`, `AmbientCapabilities=` |
| Каталоги | `StateDirectory=`, `CacheDirectory=`, `LogsDirectory=`, `RuntimeDirectory=` |
| Изоляция | `ProtectSystem=`, `ProtectHome=`, `PrivateTmp=`, `PrivateDevices=`, `RestrictAddressFamilies=`, `SystemCallFilter=`, `CapabilityBoundingSet=` |
| Ресурсы | `MemoryMax=`, `CPUQuota=`, `TasksMax=`, `LimitNOFILE=` |

Оценка изоляции:

```console
$ systemd-analyze verify /etc/systemd/system/hello.service; echo "exit=$?"
exit=0
$ systemd-analyze security hello --no-pager | tail -1
→ Overall exposure level for hello.service: 8.1 EXPOSED :-(
```

Даже после настроек выше оценка высокая: есть что ужесточать.

> ⚠️ Проверить: не все перечисленные директивы проверялись запуском; семантика — по man-страницам.

## Масштаб и обновления

- **Несколько экземпляров:** шаблонный юнит `hello@.service` с `%i` (например, порт).
- **Без простоя:** socket activation или два экземпляра за reverse proxy с поочерёдным перезапуском.
- **Готовность:** `Type=notify` — приложение само сообщает «готов» через `sd_notify`.
- **Выкладка:** новые версии в отдельные каталоги и переключение симлинка, откат — обратно.

> ⚠️ Проверить: шаблонные юниты, socket activation и `Type=notify` здесь не проверялись.

## Подвохи

- **Нет оболочки в `ExecStart`:** `|`, `>`, `&&` не работают; нужен `/bin/sh -c`.
- **`~/.profile` и `PATH` пользователя не читаются** — указывайте полные пути.
- **Буферизация stdout** прячет логи (`flush=True`, `PYTHONUNBUFFERED=1`).
- **Приложение демонизируется само** — systemd считает его завершившимся.
- **`After=network.target` не значит «сеть готова»** — для этого `network-online.target` и `Wants=`.
- **`Restart=on-failure` не перезапускает** после выхода с кодом 0.
- **Забытый `daemon-reload`** — работает старая версия файла.

## Альтернативы

- **`systemd-run`** — временный юнит без файла.
- **User units** (`systemctl --user`) — без root.
- **supervisord** — там, где systemd нет.
- **Контейнер** — когда важна переносимость окружения.

## Вопросы с собеседований

<details><summary>1. Чем `enable` отличается от `start`?</summary>

Первый настраивает автозапуск, второй запускает сейчас.

→ [основы](basics.ru.md#минимальный-unit)

</details>

<details><summary>2. Что делать после правки unit-файла?</summary>

`daemon-reload`, затем `restart`.

→ [основы](basics.ru.md#минимальный-unit)

</details>

<details><summary>3. Что даёт `Restart=on-failure`?</summary>

Перезапуск после ненулевого кода или сигнала.

→ [основы](basics.ru.md#перезапуск-после-сбоя)

</details>

<details><summary>4. Зачем `DynamicUser=yes`?</summary>

Сервис работает без привилегий и без ручного создания пользователя.

→ [продвинутая](advanced.ru.md#production-unit)

</details>

<details><summary>5. Куда писать при `ProtectSystem=strict`?</summary>

В каталоги из `StateDirectory=` и подобных или `ReadWritePaths=`.

→ [продвинутая](advanced.ru.md#production-unit)

</details>

<details><summary>6. Что происходит при `stop`?</summary>

`SIGTERM`, ожидание, затем `SIGKILL`.

→ [продвинутая](advanced.ru.md#корректная-остановка)

</details>

<details><summary>7. Что ограничивает бесконечные перезапуски?</summary>

`StartLimitIntervalSec` и `StartLimitBurst`.

→ [продвинутая](advanced.ru.md#когда-не-запускается)

</details>

<details><summary>8. Почему не работает конвейер в `ExecStart`?</summary>

Команда запускается без оболочки.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>9. Почему в журнале нет вывода приложения?</summary>

Вывод буферизуется.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Что даёт `Type=notify`?</summary>

Зависимые юниты стартуют после сообщения о готовности.

→ [эксперт](expert.ru.md#масштаб-и-обновления)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
