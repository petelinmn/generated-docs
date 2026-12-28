---
title: "Внутреннее устройство Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/expert.ru.md#внутреннее-устройство). Вывод — из реальных запусков (Docker Engine 29.6 на Docker Desktop, WSL2).

## О чём этот модуль

В предыдущих модулях контейнер был чёрным ящиком: `docker run` запускал его, а Docker «как-то» ограничивал и изолировал. Чтобы понимать поведение магазина в продакшене и разбирать сбои, нужно знать, из каких частей состоит Docker и какие механизмы ядра стоят за изоляцией. К концу модуля читатель умеет:

- назвать компоненты `docker`, `dockerd`, `containerd`, `runc` и их роли;
- объяснить, что такое пространства имён (namespaces) и группы управления (cgroups);
- увидеть эти объекты изнутри контейнера;
- объяснить, почему на Windows и macOS контейнеры работают в виртуальной машине Linux.

## Модель: цепочка от команды до процесса и два механизма ядра

Команда `docker run` проходит цепочку: клиент `docker` отправляет запрос по API демону **`dockerd`**; тот управляет образами, сетями и томами и поручает запуск **`containerd`**; `containerd` вызывает **`runc`** — программу, которая создаёт изоляцию и запускает процесс. Изоляцию даёт ядро Linux. **Пространство имён (namespace)** ограничивает, что процесс видит: процессы (pid), сеть (net), точки монтирования (mnt), имя хоста (uts) и другое. **Группа управления (cgroup)** ограничивает, сколько ресурсов он использует: память, процессор. Контейнер — обычный процесс, у которого эти настройки применены.

Аналогия: клиент — заказчик, `dockerd` — менеджер, `containerd` — бригадир, `runc` — рабочий, который огораживает участок (namespaces) и вешает счётчики (cgroups).

```mermaid
flowchart TD
  CLI[docker CLI] -->|API| D[dockerd]
  D --> C[containerd]
  C --> R[runc]
  R --> NS[namespaces: what the process sees]
  R --> CG[cgroups: how much it can use]
  NS --> P[container process]
  CG --> P
  P --> K[shared Linux kernel]
```

## Компоненты

| Компонент | Роль |
|---|---|
| `docker` (CLI) | отправляет команды по API |
| `dockerd` | демон: образы, сети, тома, API |
| `containerd` | управляет жизненным циклом контейнеров и хранилищем образов |
| `runc` | создаёт namespaces и cgroups и запускает процесс (эталонный рантайм OCI) |

```console
$ docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
storage=overlayfs runtime=runc cgroup=2 os=linux
$ docker run --rm alpine:3.20 ls /proc/self/ns   # namespaces of the container process
cgroup ipc mnt net pid pid_for_children time time_for_children user uts
$ docker run --rm alpine:3.20 cat /proc/self/cgroup
0::/
$ docker run --rm alpine:3.20 sh -c 'grep " / / " /proc/self/mountinfo | cut -d" " -f9'
overlay
```

- `runtime=runc` — рантайм по умолчанию; `cgroup=2` — cgroups v2; `storage=overlayfs` — в нашем окружении образы хранит containerd с снапшоттером `overlayfs`.
- В контейнере видны десять ссылок в `/proc/self/ns`: `cgroup ipc mnt net pid pid_for_children time time_for_children user uts`.
- `/proc/self/cgroup` внутри показывает `0::/`: контейнер видит свою cgroup как корень.
- Корневая файловая система контейнера — `overlay`: слои образа только для чтения плюс записываемый слой.

## Что это значит на практике

- Изоляция — свойство ядра, не гостевой ОС ([модуль 01](../01-containers-and-docker/basics.ru.md#что-видит-процесс-внутри)).
- Лимиты ресурсов — файлы cgroup ([модуль 01](../01-containers-and-docker/advanced.ru.md#лимиты-ресурсов)).
- Слои образа и записываемый слой — overlayfs ([модуль 02](../02-images-and-registries/expert.ru.md#внутреннее-устройство)).

## Сценарий: пространства имён и лимиты изнутри

Три контейнера: `learn-a` с лимитами памяти и процессора, `learn-b` без лимитов, `learn-c` присоединён к пространству процессов контейнера `a` флагом `--pid container:learn-a`. Скрипт сравнивает пространства имён и читает файлы cgroup внутри контейнеров:

`ns.sh`:

```bash
#!/usr/bin/env bash
# Look at the kernel objects behind a container: namespaces and cgroup limits.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-a learn-b learn-c >/dev/null 2>&1
docker run -d --name learn-a --memory 64m --cpus 0.5 alpine:3.20 sleep 120 >/dev/null
docker run -d --name learn-b alpine:3.20 sleep 120 >/dev/null
docker run -d --name learn-c --pid container:learn-a alpine:3.20 sleep 120 >/dev/null
sleep 1
ns() { docker exec "$1" readlink /proc/self/ns/pid; }
[ "$(ns learn-a)" = "$(ns learn-b)" ] && echo "a and b share a pid namespace: yes" || echo "a and b share a pid namespace: no"
[ "$(ns learn-a)" = "$(ns learn-c)" ] && echo "a and c share a pid namespace: yes" || echo "a and c share a pid namespace: no"
echo "c sees processes: $(docker exec learn-c ps -o pid,args | grep -c 'sleep 120') x 'sleep 120' (its own and a's)"
echo "b sees processes: $(docker exec learn-b ps -o pid,args | grep -c 'sleep 120') x 'sleep 120'"
echo "a memory.max: $(docker exec learn-a cat /sys/fs/cgroup/memory.max)"
echo "a cpu.max:    $(docker exec learn-a cat /sys/fs/cgroup/cpu.max)"
echo "b memory.max: $(docker exec learn-b cat /sys/fs/cgroup/memory.max)"
docker rm -f learn-a learn-b learn-c >/dev/null
```

```text
a and b share a pid namespace: no
a and c share a pid namespace: yes
c sees processes: 2 x 'sleep 120' (its own and a's)
b sees processes: 1 x 'sleep 120'
a memory.max: 67108864
a cpu.max:    50000 100000
b memory.max: max
```

### Разбор

- `a` и `b` имеют разные пространства процессов: каждый видит только свои процессы (`b` — один `sleep 120`).
- `c` присоединён к пространству `a`: идентификатор совпадает, и `c` видит два `sleep 120` — свой и процесс `a`. Контейнер — это набор пространств имён, которыми можно делиться; так работают общие сети в Kubernetes Pod ([трек Kubernetes](../../../kubernetes/overview.ru.md)).
- `memory.max` у `a` — `67108864` (64 МиБ), `cpu.max` — `50000 100000`: половина процессорного времени (квота 50 мс на период 100 мс). У `b` лимита нет (`max`).
- Лимиты — обычные файлы cgroup: их видит процесс внутри контейнера, а выставляет `runc` при запуске.

## Когда что использовать

| Вопрос | Куда смотреть | Не подходит, лучше |
|---|---|---|
| почему контейнер не может записать файл | права и файловая система контейнера ([модуль 08](../08-image-optimization-and-security/basics.ru.md)) | искать в `dockerd` |
| контейнер убит по памяти | cgroup и `OOMKilled` ([модуль 10](../10-runtime-configuration/basics.ru.md)) | искать утечку без проверки лимита |
| нужна сильная изоляция недоверенного кода | виртуальная машина или песочница (gVisor, Kata) | обычный контейнер: ядро общее |
| другая среда запуска | другой OCI-совместимый runtime | менять образы |

Сравнение с аналогами: Podman запускает контейнеры без постоянного демона, а Kubernetes работает напрямую с `containerd` или CRI-O без `dockerd`. Образы остаются теми же: их формат стандартизован (OCI). Механизмы ядра подробнее — в [треке Linux](../../../linux/overview.ru.md).

## Попробуйте сами

1. Запустите контейнер с `--net container:learn-a`. Что у него общего с `learn-a` в сети?
2. Каким будет `memory.max` при `--memory 1g`?
3. Почему `uname -s` в контейнере на Windows выводит `Linux`?

<details>
<summary>Ответы</summary>

1. Всё сетевое пространство: одно имя хоста и тот же IP-адрес (проверено запуском: оба контейнера показали один адрес и имя).
2. `1073741824` (1024 × 1024 × 1024 байт).
3. Docker Desktop запускает контейнеры в лёгкой виртуальной машине Linux (WSL2), и общее ядро — ядро этой машины ([модуль 01](../01-containers-and-docker/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Считать Docker «виртуальной машиной» → ✅ процессы на общем ядре.
- ❌ Путать `dockerd` и `containerd` → ✅ первый — API и сети, второй — исполнение и образы.
- ❌ Ожидать одинаковое поведение на Windows/macOS и Linux → ✅ там контейнеры в Linux-VM.

## Итоги

- Цепочка запуска: `docker` → `dockerd` → `containerd` → `runc`; последний создаёт изоляцию.
- Пространства имён определяют, что процесс видит; контейнеры могут делить их (`--pid container:…`, `--net container:…`).
- Группы управления ограничивают ресурсы: лимиты видны как файлы `memory.max` и `cpu.max`.
- Контейнер — процесс на общем ядре; на Windows и macOS ядро принадлежит виртуальной машине Linux.
- Формат образов и среду запуска стандартизирует OCI, поэтому компоненты заменяемы.

**Дальше:** какие угрозы остаются при общем ядре и как их снижать — в [модуле 13](../13-security-deep-dive/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/expert.ru.md)

## Источники

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [containerd — документация](https://containerd.io/docs/)
- [runc — репозиторий](https://github.com/opencontainers/runc)
