---
title: "systemd: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# systemd: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [процессы](../06-processes/basics.ru.md) и [пользователей](../08-users-and-groups/basics.ru.md). Вывод получен в контейнере с настоящим systemd 259 (Ubuntu 26.04). Обычный контейнер systemd не запускает, поэтому среда собиралась так:

```dockerfile
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends systemd systemd-sysv dbus procps cron at && rm -rf /var/lib/apt/lists/*
STOPSIGNAL SIGRTMIN+3
CMD ["/sbin/init"]
```

```bash
docker build -t learn/systemd:1 .
docker run -d --name learn-sysd --privileged --cgroupns=host -v /sys/fs/cgroup:/sys/fs/cgroup:rw --tmpfs /run --tmpfs /run/lock learn/systemd:1
docker exec -it learn-sysd bash
```

> ⚠️ `--privileged` и монтирование cgroup допустимы только в одноразовой среде для обучения. Удаление: `docker rm -f learn-sysd`. На обычной машине с systemd (виртуалка, WSL с включённым systemd) контейнер не нужен.

## О чём этот модуль

В [модуле 06](../06-processes/basics.ru.md) процессы запускались вручную, а `kill` останавливал их. Сервер должен сам запускать службы при загрузке, перезапускать упавшие и хранить их журналы. Эту работу выполняет systemd: первый процесс системы (PID 1), который управляет остальными по описаниям в unit-файлах.

К концу модуля читатель умеет:

- написать unit-файл службы и запустить её через `systemctl`;
- включить автозагрузку и читать состояние службы (`status`, `is-active`, `is-enabled`);
- настроить перезапуск при сбое и понимать лимит частоты перезапусков;
- читать журнал службы через `journalctl`.

## Служба: приложение и unit-файл

Приложение `/usr/local/bin/hello-app` (права `755`) и системный пользователь `hello` (`useradd -r -s /usr/sbin/nologin hello`):

```bash
#!/usr/bin/env bash
echo "hello-app started, GREETING=${GREETING:-none}"
trap 'echo "got SIGTERM, bye"; exit 0' TERM
while true; do sleep 1; done
```

Файл `/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello demo service
After=network.target

[Service]
Type=simple
User=hello
Environment=GREETING=hi
ExecStart=/usr/local/bin/hello-app
Restart=on-failure
RestartSec=1

[Install]
WantedBy=multi-user.target
```

| Секция | Ключ | Смысл |
|---|---|---|
| `[Unit]` | `Description`, `After` | описание; порядок запуска (после сети) |
| `[Service]` | `Type=simple` | главный процесс — тот, что в `ExecStart` |
| | `User`, `Environment` | от кого и с какими переменными |
| | `Restart`, `RestartSec` | перезапуск при сбое через 1 с |
| `[Install]` | `WantedBy` | к какой цели подключить при `enable` |

## Запуск и состояние

```console
$ systemctl daemon-reload; systemctl start hello; systemctl is-active hello
active
$ systemctl status hello --no-pager | sed -n "1,4p"
● hello.service - Hello demo service
     Loaded: loaded (/etc/systemd/system/hello.service; disabled; preset: enabled)
     Active: active (running) since <t>; 41ms ago
 Invocation: a8e617e22ec64e2d915c85645a47fcca
$ ps -o user=,comm= -p $(systemctl show -p MainPID --value hello)
hello    bash
```

- `Loaded: … disabled` — файл загружен, но в автозагрузку не включён.
- Процесс работает от `hello`, как указано в `User=`.

## Автозагрузка: enable

```console
$ systemctl is-enabled hello; echo exit=$?
disabled
exit=1
$ systemctl enable hello
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → '/etc/systemd/system/hello.service'.
$ systemctl is-enabled hello
enabled
```

`enable` создаёт симлинк в каталоге `*.wants/` цели из `WantedBy`; служба стартует при загрузке. Запустить и включить сразу — `systemctl enable --now hello`.

## Журнал

```console
$ journalctl -u hello --no-pager -o cat
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
$ systemctl stop hello; systemctl is-active hello; echo exit=$?
inactive
exit=3
$ journalctl -u hello --no-pager -o cat | tail -2
hello.service: Deactivated successfully.
Stopped hello.service - Hello demo service.
```

| Флаг `journalctl` | Смысл |
|---|---|
| `-u юнит` | только этот юнит |
| `-f` | следить в реальном времени |
| `-n N` | последние N строк |
| `--since "10 min ago"` | за период |
| `-p err` | приоритет не ниже `err` |
| `-o cat`, `-o short-iso` | без метаданных, с ISO-временем |
| `-b` | с текущей загрузки |

## Аналогия: диспетчер смены

systemd — диспетчер смены. Unit-файл — должностная инструкция: что запускать, от чьего имени, после чего и что делать, если исполнитель ушёл. Диспетчер сам вызывает исполнителей при открытии цеха (загрузка), перезванивает упавшему (`Restart=`), но не бесконечно: если исполнитель падает три раза за минуту, диспетчер перестаёт звонить и записывает это в журнал, чтобы человек разобрался.

```mermaid
stateDiagram-v2
    [*] --> inactive
    inactive --> active: systemctl start
    active --> activating: сбой, Restart=on-failure
    activating --> active: перезапуск через RestartSec
    activating --> failed: лимит перезапусков исчерпан
    failed --> inactive: reset-failed
    active --> inactive: systemctl stop
```

## Сценарий: служба, которая падает

Служба `flaky` работает две секунды и завершается с кодом 3. Её unit-файл включает `Restart=on-failure` с паузой `RestartSec=1` и ограничение: не более трёх запусков за 60 секунд. Опыт выполнен в контейнере с systemd из подготовки модуля (`learn/systemd:1`), команды введены внутри контейнера.

Приложение:

```bash
cat > /usr/local/bin/flaky-app <<'EOF'
#!/usr/bin/env bash
# Starts, works for 2 seconds, then crashes with exit code 3.
echo "flaky-app: started"
sleep 2
echo "flaky-app: fatal error" >&2
exit 3
EOF
chmod 755 /usr/local/bin/flaky-app
```

Unit-файл, запуск и состояние через девять секунд:

```bash
cat > /etc/systemd/system/flaky.service <<'EOF'
[Unit]
Description=Flaky demo service
StartLimitIntervalSec=60
StartLimitBurst=3

[Service]
ExecStart=/usr/local/bin/flaky-app
Restart=on-failure
RestartSec=1
EOF
systemctl daemon-reload
systemctl start flaky
sleep 9
echo "--- state after ~9 s"
systemctl show flaky -p ActiveState,SubState,NRestarts,Result,ExecMainStatus
echo "--- journal"
journalctl -u flaky --no-pager -o cat | head -14
echo "--- status"
systemctl is-failed flaky
systemctl reset-failed flaky; systemctl is-active flaky; sleep 1; systemctl is-active flaky
```

```text
--- state after ~9 s
ActiveState=activating
SubState=auto-restart
Result=exit-code
NRestarts=2
ExecMainStatus=3
--- journal
Started flaky.service - Flaky demo service.
flaky-app: started
flaky-app: fatal error
flaky.service: Main process exited, code=exited, status=3/NOTIMPLEMENTED
flaky.service: Failed with result 'exit-code'.
flaky.service: Scheduled restart job, restart counter is at 1.
Started flaky.service - Flaky demo service.
flaky-app: started
flaky-app: fatal error
flaky.service: Main process exited, code=exited, status=3/NOTIMPLEMENTED
flaky.service: Failed with result 'exit-code'.
flaky.service: Scheduled restart job, restart counter is at 2.
Started flaky.service - Flaky demo service.
flaky-app: started
```

Продолжение: ещё через пять секунд служба останавливается совсем.

```bash
systemctl stop flaky; systemctl reset-failed flaky
systemctl start flaky
sleep 14
systemctl show flaky -p ActiveState,SubState,NRestarts,Result
journalctl -u flaky --no-pager -o cat | tail -4
echo "--- is-failed:"; systemctl is-failed flaky
echo "--- after reset-failed and a manual start the loop begins again"
systemctl reset-failed flaky; systemctl start flaky; sleep 1; systemctl is-active flaky
systemctl stop flaky
```

```text
ActiveState=failed
SubState=failed
Result=exit-code
NRestarts=3
flaky.service: Scheduled restart job, restart counter is at 3.
flaky.service: Start request repeated too quickly.
flaky.service: Failed with result 'exit-code'.
Failed to start flaky.service - Flaky demo service.
--- is-failed:
failed
--- after reset-failed and a manual start the loop begins again
active
```

### Разбор

- Через девять секунд служба находится в состоянии `activating (auto-restart)`: systemd ждёт `RestartSec` перед очередным запуском. `NRestarts=2` и `ExecMainStatus=3` фиксируют два перезапуска и код выхода последнего запуска.
- Журнал хранит и вывод приложения (`flaky-app: started`), и решения systemd: код выхода (`status=3/NOTIMPLEMENTED` — это имя кода 3 в таблице кодов выхода systemd, а не ошибка самого systemd), `Failed with result 'exit-code'` и `Scheduled restart job, restart counter is at N`. Всё это доступно одной командой `journalctl -u flaky`.
- После третьего падения за 60 секунд systemd пишет `Start request repeated too quickly` и переводит службу в `failed`: перезапуски прекращены, пока человек не вмешается. Без такого ограничения неисправная служба бесконечно запускалась бы и нагружала машину.
- Выход из состояния `failed` — `systemctl reset-failed flaky` с последующим `start`; после исправления причины служба стартует нормально. Сообщение `Unit flaky.service not loaded` после остановки в первой строке второго фрагмента безвредно: сброс выполнен для уже выгруженной службы.
- `Restart=on-failure` перезапускает службу при ненулевом коде, сигнале и таймауте, но не при чистом завершении (код 0) и не после ручной остановки `systemctl stop`. Для служб, которые должны работать постоянно, часто выбирают `Restart=always`, а ограничение частоты оставляют.

## Единицы, цели и порядок запуска

systemd управляет не только службами, а «единицами» (units) нескольких видов: служба (`.service`), таймер (`.timer`), точка монтирования (`.mount`), сокет (`.socket`) и цель (`.target`). Цель — именованный набор единиц, например `multi-user.target` означает «система загружена и работает в многопользовательском режиме». Строка `WantedBy=multi-user.target` в секции `[Install]` говорит: при `enable` подключить службу к этой цели, чтобы она запускалась вместе с ней.

Порядок запуска задаётся отдельно от зависимости. `After=network.target` означает «запускаться после сети», но сам по себе сеть не включает, а `Requires=` и `Wants=` описывают, что нужно запустить вместе. Эти два понятия комбинируют: служба, которой нужна база данных, пишет `Wants=postgresql.service` и `After=postgresql.service`. Полное описание зависимостей и сокетной активации находится в [продвинутой теории](advanced.ru.md).

## Служба с ограничениями

Unit-файл не только запускает программу, но и ограничивает её. Директива `User=` понижает права, `MemoryMax=` задаёт потолок памяти, `NoNewPrivileges=true` запрещает получать дополнительные привилегии, а `ProtectSystem=strict` делает почти всю файловую систему доступной только для чтения. Такие настройки превращают unit-файл в первую линию защиты: взломанное приложение окажется в тесных рамках. Команда `systemd-analyze security имя` оценивает службу по этим параметрам. Для постоянных сервисов правило простое: начинать с минимальных прав и расширять их только при необходимости, а не наоборот ([пользователи и группы](../08-users-and-groups/basics.ru.md), [безопасность](../16-security/basics.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| приложение должно работать постоянно | служба systemd | запуск при загрузке, перезапуск, журнал |
| запустить по расписанию | таймер systemd или cron ([модуль 14](../14-scheduling-tasks/basics.ru.md)) | без постоянного процесса |
| разовая задача сейчас | `systemd-run` или обычный запуск | unit-файл не нужен |
| приложение падает при старте | `Restart=on-failure` с лимитом | восстановление без бесконечного цикла |
| нужны журналы | `journalctl -u имя` | единый журнал, фильтры по времени |
| в контейнере один процесс | сам процесс как PID 1, без systemd | контейнер — не полная ОС |
| приложение в кластере | Deployment ([Kubernetes](../../../kubernetes/modules/05-deployments/basics.ru.md)) | перезапуск и масштабирование на уровне кластера |

Сравнение: прежние системы (SysV init) запускали службы скриптами по порядку, не следили за ними и не вели общего журнала. systemd запускает независимые службы параллельно, следит за ними, перезапускает и собирает журнал. Аналог в Windows — службы и менеджер управления службами; в Kubernetes ту же роль на уровне кластера выполняют контроллеры ([Kubernetes: Deployment](../../../kubernetes/modules/05-deployments/basics.ru.md)).

## Попробуйте сами

1. Почему служба `flaky` перешла в `failed` и как запустить её снова?
2. Какие настройки ограничивают частоту перезапусков?
3. Что показывает `NRestarts`?

<details>
<summary>Ответы</summary>

1. Служба упала три раза подряд быстрее, чем за 60 секунд (`StartLimitBurst=3`, `StartLimitIntervalSec=60`), и systemd прекратил перезапуски: «Start request repeated too quickly». Чтобы запустить снова, сбрасывают состояние `systemctl reset-failed flaky`, а затем `start`.
2. Ограничение задают `StartLimitBurst` (число запусков) и `StartLimitIntervalSec` (окно времени). Без них бесконечные перезапуски упавшей службы нагружали бы машину и забивали журнал.
3. `NRestarts` — число автоматических перезапусков, выполненных systemd; значение растёт на каждый сбой (`restart counter is at N` в журнале) и показывает, что служба «живёт» нестабильно, даже если сейчас `active`.

</details>

## Типичные ошибки новичков

- ❌ Править unit-файл и не делать `daemon-reload` → ✅ `systemctl daemon-reload`.
- ❌ Путать `start` и `enable` → ✅ `enable --now` для обоих действий.
- ❌ Писать логи службы в свой файл без ротации → ✅ stdout/stderr в журнал.
- ❌ Запускать службу от root без нужды → ✅ `User=`.

## Итоги

- systemd — первый процесс системы, который запускает службы по unit-файлам и следит за ними.
- Unit-файл службы состоит из секций `[Unit]`, `[Service]` и `[Install]`; `systemctl daemon-reload` перечитывает файлы, `start` и `stop` управляют службой, `enable` включает автозагрузку.
- `Restart=on-failure` с `RestartSec` перезапускает упавшую службу, а `StartLimitBurst` и `StartLimitIntervalSec` не дают ей перезапускаться бесконечно; из `failed` выходят через `reset-failed`.
- Вывод приложения и сообщения systemd собираются в журнале: `journalctl -u имя`.
- Состояние читают через `systemctl status`, `is-active`, `is-enabled` и `show -p`.

**Дальше:** службы работают на одной машине, а управлять ими нужно удалённо. [Модуль 12](../12-ssh/basics.ru.md) объясняет SSH: ключи, конфигурацию и туннели.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Процессы и сигналы](../06-processes/basics.ru.md)

## Источники

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemctl(1)](https://www.freedesktop.org/software/systemd/man/latest/systemctl.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
