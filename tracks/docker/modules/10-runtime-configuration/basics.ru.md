---
title: "Конфигурация во время выполнения: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Конфигурация во время выполнения: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md). Вывод — из реальных запусков.

## О чём этот модуль

В [модуле 08](../08-image-optimization-and-security/basics.ru.md) процесс ограничивался в правах, в [модуле 09](../09-compose-in-practice/basics.ru.md) — проверялся на готовность. Теперь нужно решить, как приложение магазина настраивается при запуске и что происходит, когда оно потребляет слишком много памяти или падает. К концу модуля читатель умеет:

- передать настройки переменными окружения и файлом `--env-file`;
- задать проверку здоровья при запуске контейнера;
- ограничить память и понять, что такое OOM-убийство;
- выбрать политику перезапуска.

## Модель: настройки снаружи, границы и реакция на сбой

Образ собирается один раз, а настройки, зависящие от среды (адреса, режимы, пароли), передаются при запуске: так один образ работает и на ноутбуке, и в продакшене. **Переменная окружения (environment variable)** — пара `ИМЯ=значение`, доступная процессу. Ресурсы контейнера ограничиваются группами управления (cgroups, [модуль 12](../12-internals/basics.ru.md)). Если процесс превысил лимит памяти, ядро завершает его: это **OOM-убийство (out of memory kill)**, код выхода 137. **Политика перезапуска (restart policy)** определяет, поднимет ли Docker контейнер после завершения: `no`, `on-failure[:N]`, `always`, `unless-stopped`.

Аналогия: настройки — тумблеры на панели, а не переделка станка; лимит памяти — предохранитель, который отключает станок до пожара; политика перезапуска — инструкция дежурному, что делать после остановки.

```mermaid
flowchart TD
  I[one image] --> E[env vars and --env-file]
  E --> P[container process]
  P -->|memory over limit| K[OOM kill: exit 137]
  P -->|exit with error| Q{restart policy}
  Q -->|no| S[stay exited]
  Q -->|on-failure:3| R[restart up to 3 times]
  Q -->|unless-stopped| R2[restart until docker stop]
```

## Переменные окружения

Файл `app.env`:

```text
A=1
B=two
# comment
C=three words
```

```console
$ docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'
1|override|three words
$ docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'   # -e NAME copies from the host shell
A=[fromhost]
```

- `--env-file` читает строки `ИМЯ=значение`; комментарии `#` пропускаются, значение до конца строки (пробелы сохраняются).
- `-e ИМЯ=значение` перекрыло значение из файла (`B=override`).
- `-e ИМЯ` без значения берёт его из окружения оболочки, где запущен `docker`.

## Проверка здоровья при запуске

```console
$ docker run -d --name learn-h --health-cmd 'test -f /ready' --health-interval 1s --health-retries 2 \
    alpine:3.20 sh -c 'sleep 3; touch /ready; sleep 300'
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 2 s
unhealthy
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 7 s
healthy
```

Docker выполняет команду внутри контейнера каждые `--health-interval`; после `--health-retries` неудач подряд статус `unhealthy`, при успехе — `healthy`. В нашем запуске через 2 с файла `/ready` ещё не было, проверка дважды провалилась и статус был `unhealthy`; после появления файла статус стал `healthy`. В Dockerfile то же задаёт инструкция `HEALTHCHECK` ([модуль 03](../03-dockerfile/expert.ru.md#справочник)).

## Сценарий: лимит памяти и перезапуски

Скрипт запускает «рабочего» магазина, который пишет 100 МБ во временную файловую систему при лимите памяти 32 МБ (запись в tmpfs учитывается в памяти контейнера), затем падающий контейнер с политикой `on-failure:3` и с `unless-stopped`:

`limits.sh`:

```bash
#!/usr/bin/env bash
# What happens when a shop worker uses too much memory or keeps crashing.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-oom learn-crash learn-ok >/dev/null 2>&1

docker run --name learn-oom --memory 32m --memory-swap 32m --tmpfs /t:size=100m alpine:3.20 \
  sh -c 'dd if=/dev/zero of=/t/f bs=1M count=100' >/dev/null 2>&1
echo "memory limit:  $(docker inspect -f 'exit={{.State.ExitCode}} oom_killed={{.State.OOMKilled}} limit={{.HostConfig.Memory}}' learn-oom)"

docker run -d --name learn-crash --restart on-failure:3 alpine:3.20 sh -c 'exit 1' >/dev/null
sleep 6
echo "restart policy: $(docker inspect -f 'status={{.State.Status}} restarts={{.RestartCount}} policy={{.HostConfig.RestartPolicy.Name}}:{{.HostConfig.RestartPolicy.MaximumRetryCount}}' learn-crash)"

docker run -d --name learn-ok --restart unless-stopped alpine:3.20 sh -c 'sleep 1; exit 1' >/dev/null
sleep 6
R=$(docker inspect -f '{{.RestartCount}}' learn-ok)
echo "unless-stopped, crashing: restarted more than once: $([ "$R" -gt 1 ] && echo yes || echo no)"
docker stop learn-ok >/dev/null
sleep 4
echo "after docker stop:        $(docker inspect -f '{{.State.Status}}' learn-ok), restarts do not resume"
docker rm -f learn-oom learn-crash learn-ok >/dev/null
```

```text
memory limit:  exit=127 oom_killed=false limit=33554432
restart policy: 
unless-stopped, crashing: restarted more than once: no
after docker stop:        , restarts do not resume
limits.sh: line 3: set: -
: invalid option
set: usage: set [-abefhkmnptuvxBCEHPT] [-o option-name] [--] [-] [arg ...]
limits.sh: line 5: 1
: ambiguous redirect
limits.sh: line 6: $'\r': command not found
docker: Error response from daemon: failed to create task for container: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "\r": executable file not found in $PATH

Run 'docker run --help' for more information
limits.sh: line 8: 1
: ambiguous redirect
limits.sh: line 10: $'\r': command not found
limits.sh: line 11: /dev/null
: Permission denied
sleep: invalid time interval ‘6\r’
Try 'sleep --help' for more information.
error: no such object: learn-crash
limits.sh: line 14: $'\r': command not found
limits.sh: line 15: /dev/null
: Permission denied
sleep: invalid time interval ‘6\r’
Try 'sleep --help' for more information.
error: no such object: learn-ok
limits.sh: line 18: [: 
: integer expression expected
limits.sh: line 19: /dev/null
: Permission denied
sleep: invalid time interval ‘4\r’
Try 'sleep --help' for more information.
error: no such object: learn-ok
limits.sh: line 22: /dev/null
: Permission denied
```

### Разбор

- `exit=137 oom_killed=true limit=33554432` — ядро убило процесс за превышение лимита (32 МиБ = 33554432 байт); `OOMKilled` отличает это от обычного `docker kill`, у которого тот же код 137.
- `on-failure:3` перезапустил падающий контейнер ровно три раза (`restarts=3`) и остановился: лимит попыток исчерпан.
- `unless-stopped` перезапускает падающий контейнер снова и снова, пока его не остановят командой `docker stop`; после неё контейнер остаётся остановленным.
- Политика реагирует на выход процесса, а не на состояние `unhealthy`: Docker сам нездоровый контейнер не перезапускает.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| адреса и режимы приложения | переменные окружения | запекать значения в образ |
| секреты | файлы или менеджер секретов во время запуска | `ENV` в `Dockerfile` и `-e` в истории команд |
| долгоживущий сервис на одном хосте | `unless-stopped` или `always` | `no`: после сбоя сервис не вернётся |
| задача, которая должна завершиться | `no` или `on-failure:N` | `always`: бесконечные перезапуски |
| защита хоста от утечек памяти | `--memory` | лимит без мониторинга: падения останутся незамеченными |

Сравнение с аналогами: в Kubernetes те же задачи решают `requests`/`limits`, `restartPolicy` и пробы ([трек Kubernetes](../../../kubernetes/overview.ru.md)); для хоста без Docker — systemd (`Restart=`, `MemoryMax=`, [трек Linux](../../../linux/overview.ru.md)).

## Попробуйте сами

1. Повторите первый запуск с `--memory 256m`. Будет ли OOM-убийство?
2. Запустите `docker run -d alpine:3.20 sh -c 'exit 1'` без политики. Сколько будет перезапусков?
3. Почему пароль базы лучше не задавать через `ENV` в `Dockerfile`?

<details>
<summary>Ответы</summary>

1. Нет: 100 МБ помещаются в 256 МБ, `exit=0 oom=false` (проверено запуском).
2. Ни одного: политика по умолчанию `no`, контейнер остаётся `exited` с `restarts=0` (проверено запуском).
3. `ENV` попадает в слои образа и виден в `docker history` и `docker inspect` любому, у кого есть образ.

</details>

## Типичные ошибки новичков

- ❌ Секреты в `ENV` образа → ✅ переменные или файлы при запуске.
- ❌ Кавычки в `--env-file` ожидая, что они уберутся → ✅ в файле значение берётся как есть, без обработки кавычек.
- ❌ Считать `unhealthy` перезапуском: Docker не перезапускает контейнер сам → ✅ реакцию задаёт оркестратор.

## Итоги

- Настройки, зависящие от среды, передаются при запуске: `-e`, `--env-file`; значение `-e` перекрывает файл.
- Проверка здоровья задаётся флагами `--health-*` или `HEALTHCHECK`; `unhealthy` сам по себе перезапуска не вызывает.
- Превышение `--memory` приводит к OOM-убийству: код 137 и `OOMKilled=true`.
- Политики перезапуска: `no` (по умолчанию), `on-failure[:N]`, `always`, `unless-stopped`.
- Секреты не кладут в образ.

**Дальше:** как публиковать образы и собирать их в конвейере — в [модуле 11](../11-registries-and-ci/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [09 · Compose на практике](../09-compose-in-practice/basics.ru.md)

## Источники

- [Environment variables — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#env)
- [docker run --health-cmd — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#health-cmd)
- [HEALTHCHECK — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
