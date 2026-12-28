---
title: "Namespaces и cgroups: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces и cgroups: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Примеры выполнялись в привилегированном одноразовом контейнере Ubuntu 26.04: `unshare` и запись в cgroups требуют root. Не повторяйте эксперименты с cgroups на рабочей машине.

## О чём этот модуль

Контейнер — это не отдельная виртуальная машина, а обычный процесс Linux с двумя наборами ограничений: что он видит (namespaces) и сколько может потребить (cgroups). Модуль разбирает оба механизма руками, без Docker. Он опирается на [процессы](../06-processes/basics.ru.md) и [диагностику ресурсов](../15-performance-troubleshooting/basics.ru.md): те же `ps`, `vmstat` и состояния процессов помогают увидеть эффект.

К концу модуля читатель умеет:

- объяснить, что изолирует каждый вид namespace;
- запустить команду в новых namespaces через `unshare`;
- создать группу cgroup и задать лимиты памяти, процессов и процессора;
- прочитать по файлам cgroup, был ли лимит исчерпан.

## Виды namespaces

| Namespace | Изолирует |
|---|---|
| `mnt` | точки монтирования |
| `pid` | номера процессов |
| `net` | интерфейсы, порты, маршруты |
| `uts` | имя хоста |
| `ipc` | очереди и разделяемую память |
| `user` | пользователей и их права |
| `cgroup` | вид дерева cgroup |
| `time` | монотонные часы |

Каждый процесс принадлежит по одному namespace каждого вида:

```console
$ ls -l /proc/self/ns | awk 'NR>1 {print $9, $11}'
cgroup cgroup:[4026535780]
ipc ipc:[4026535651]
mnt mnt:[4026535649]
net net:[4026535781]
pid pid:[4026535779]
pid_for_children pid:[4026535779]
time time:[4026535851]
time_for_children time:[4026535851]
user user:[4026531837]
uts uts:[4026535650]
```

## unshare

Имя хоста внутри нового UTS namespace не влияет на внешнее:

```console
$ hostname outer
$ unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
inside: inner
$ echo "outside: $(hostname)"
outside: outer
```

В новом PID namespace команда видит только себя и получает PID 1:

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

Новый сетевой namespace содержит только выключенный loopback:

```console
$ unshare --net ip -br link
lo               DOWN           00:00:00:00:00:00 <LOOPBACK> 
```

## Cgroups

Группа — это каталог; контроллеры и членство читаются из файлов:

```console
$ cat /sys/fs/cgroup/cgroup.controllers
cpuset cpu io memory hugetlb pids rdma
$ cat /proc/self/cgroup
0::/init
```

Лимит памяти: процесс, превысивший его, убивается (код 137 = 128 + SIGKILL).

```console
$ mkdir /sys/fs/cgroup/demo
$ echo 20M > /sys/fs/cgroup/demo/memory.max
$ echo 0 > /sys/fs/cgroup/demo/memory.swap.max
$ cat /sys/fs/cgroup/demo/memory.max
20971520
$ bash -c 'echo $$ > /sys/fs/cgroup/demo/cgroup.procs && head -c 100M /dev/zero | tail > /dev/null'; echo "exit=$?"
bash: line 1:   521 Broken pipe                head -c 100M /dev/zero
       522 Killed                     | tail > /dev/null
exit=137
$ grep oom_kill /sys/fs/cgroup/demo/memory.events
oom_kill 1
```

## Аналогия: номер в гостинице

Гостиничный номер устроен как контейнер. Namespaces — это стены и табличка: из номера видны только свои вещи и свой телефон, а соседние номера и общая бухгалтерия скрыты. Cgroups — счётчики и лимиты: сколько воды, электричества и мест на парковке положено номеру. Здание при этом одно, и фундамент общий: номера не отдельные дома, а изолированные части одного ядра.

```mermaid
flowchart TB
    K["одно ядро Linux"]
    K --> N["namespaces: что видит процесс"]
    K --> G["cgroups: сколько может взять"]
    N --> U["uts: имя хоста"]
    N --> P["pid: процессы"]
    N --> W["net: сеть"]
    G --> M["memory"]
    G --> C["cpu"]
    G --> I["pids"]
```

## Сценарий: песочница вручную

Сначала `unshare` запускает `bash` в новых namespaces: UTS (имя хоста), PID (процессы) и сетевом. Затем создаются группы cgroup с лимитом числа процессов (`pids.max=5`) и процессора (`cpu.max=20000 100000`, то есть 20 мс из каждых 100 мс, одна пятая ядра), а для сравнения одна группа без лимита. Работа с cgroup идёт в одноразовом привилегированном контейнере Ubuntu 26.04 (`docker run --rm --privileged`), у которого своё пространство cgroup, поэтому хост не затрагивается. Корень cgroup нельзя одновременно использовать для процессов и для включения контроллеров в дочерних группах, поэтому оболочка сначала переносится в группу `init`:

```bash
apt-get update -qq >/dev/null 2>&1; apt-get install -y -qq iproute2 >/dev/null 2>&1
hostname shop-host
CG=/sys/fs/cgroup
mkdir $CG/init; echo $$ > $CG/init/cgroup.procs   # the root group may not hold processes and children at once
echo "+cpu +pids" > $CG/cgroup.subtree_control
echo "=== a sandbox: new namespaces"
unshare --uts --pid --fork --mount-proc --net bash -c '
  hostname sandbox
  echo "hostname: $(hostname)"
  echo "processes:"; ps -eo pid,comm
  echo "interfaces:"; ip -br link | awk "{print \$1, \$2}"
'
echo "hostname outside: $(hostname)"
echo "=== limit processes: pids.max=5"
mkdir $CG/box1; echo 5 > $CG/box1/pids.max
bash -c 'echo $$ > '$CG'/box1/cgroup.procs
exec 3<> <(:)                      # a pipe nobody writes to: lets the shell wait without forking
for i in 1 2 3 4 5 6 7 8; do sleep 20 & done 2>/tmp/err
read -t 3 -u 3' &
sleep 2
echo "processes in the group: $(cat $CG/box1/pids.current) (limit $(cat $CG/box1/pids.max))"
grep max $CG/box1/pids.events
sed "s/^bash: line [0-9]*: //" /tmp/err | sort -u
echo 1 > $CG/box1/cgroup.kill; { wait; } 2>/dev/null
echo "=== limit CPU: cpu.max=20000 100000 (20% of one core)"
mkdir $CG/box2; echo "20000 100000" > $CG/box2/cpu.max
bash -c 'echo $$ > '$CG'/box2/cgroup.procs; timeout 5 sh -c "while :; do :; done"'
awk '$1=="usage_usec" {printf "CPU used in 5 s of wall time: %.1f s\n", $2/1000000} $1=="nr_throttled" {print "periods throttled:", ($2>0 ? "yes" : "no")}' $CG/box2/cpu.stat
echo "=== no limit, for comparison"
mkdir $CG/box3
bash -c 'echo $$ > '$CG'/box3/cgroup.procs; timeout 5 sh -c "while :; do :; done"'
awk '$1=="usage_usec" {printf "CPU used in 5 s of wall time: %.1f s\n", $2/1000000}' $CG/box3/cpu.stat
echo $$ > $CG/cgroup.procs 2>/dev/null; rmdir $CG/box1 $CG/box2 $CG/box3 2>/dev/null
```

```text
=== a sandbox: new namespaces
hostname: sandbox
processes:
    PID COMMAND
      1 bash
      4 ps
interfaces:
lo DOWN
hostname outside: shop-host
=== limit processes: pids.max=5
processes in the group: 5 (limit 5)
max 2
bash: fork: retry: Resource temporarily unavailable
=== limit CPU: cpu.max=20000 100000 (20% of one core)
CPU used in 5 s of wall time: 1.0 s
periods throttled: yes
=== no limit, for comparison
CPU used in 5 s of wall time: 5.0 s
```

### Разбор

- Внутри новых namespaces `hostname` возвращает `sandbox`, а снаружи остаётся `shop-host`: UTS изолирует имя хоста. В PID namespace `bash` получил номер 1, а `ps` видит только два процесса, свой `bash` и сам `ps`; хостовых процессов не видно. Новый сетевой namespace содержит только выключенный `lo` (`DOWN`): ни интерфейсов хоста, ни его портов. Из этих трёх изоляций и состоит «контейнер»: у него свои имя, процессы и сеть.
- `pids.max=5`: после пяти процессов в группе (`pids.current` равен 5) `fork` перестаёт работать. `bash: fork: retry: Resource temporarily unavailable` — сообщение оболочки о том, что создать ещё один `sleep` не удалось, а `pids.events` со строкой `max 2` считает, сколько раз лимит отклонил создание процесса. Это защита от fork-бомб.
- `cpu.max=20000 100000` разрешает 20 мс процессорного времени за каждый период в 100 мс. Бесконечный цикл за 5 секунд стенного времени получил лишь 1.0 секунду CPU (`usage_usec`, 20%), а `cpu.stat` отметил троттлинг. Группа без лимита за то же время использовала все 5.0 секунд. Процесс не убивается, а замедляется: так работают CPU limits в Kubernetes.
- Различие в поведении принципиально: превышение лимита памяти убивает процесс (OOM kill, как в опыте с `memory.max` выше: код выхода 137), превышение CPU лишь замедляет, превышение `pids.max` блокирует создание процессов.

## Как это связано с Docker и systemd

Docker и containerd не изобретают изоляцию, а создают те же namespaces и cgroups. Флаг `docker run --memory 256m` записывает значение в `memory.max` группы контейнера, `--cpus 0.5` — в `cpu.max`, `--pids-limit 100` — в `pids.max`. Поэтому знание этих файлов позволяет понять, почему контейнер завершился с кодом 137: сработал `memory.max`, и в `memory.events` счётчик `oom_kill` вырос. В systemd у каждой службы своя группа, и директивы `MemoryMax=`, `CPUQuota=` и `TasksMax=` в unit-файле ([systemd](../11-systemd/basics.ru.md)) управляют теми же файлами. Команда `systemd-cgls` показывает дерево групп, а `systemd-cgtop` — потребление по ним.

## Что не изолируется

Namespaces скрывают ресурсы, но не создают ядро. Все контейнеры хоста работают на одном ядре: уязвимость ядра затрагивает их все, а общие системные вызовы остаются доступными, если их не ограничить seccomp. Часть данных ядра тоже не виртуализирована: в контейнере `nproc`, `free` и load average показывают значения хоста ([диагностика](../15-performance-troubleshooting/basics.ru.md)), а не лимиты cgroup, поэтому программам, которые определяют число потоков по `nproc`, лимиты нужно передавать явно. Изоляция по умолчанию не заменяет прав: процесс с root внутри контейнера без user namespace остаётся root для ядра.

## Инструменты для осмотра

Чтобы увидеть, в каких namespaces находится процесс, достаточно каталога `/proc/<pid>/ns`: два процесса в одном namespace показывают одинаковый номер `inode`. Команда `lsns` перечисляет namespaces системы, а `nsenter -t <pid> --net ip addr` выполняет команду в сетевом namespace чужого процесса, например контейнера, в образе которого нет нужных утилит. Для групп служат `cat /proc/<pid>/cgroup` (в какой группе процесс) и `systemd-cgls`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| изолировать процесс от остальных | `unshare` с нужными namespaces | без Docker |
| войти в чужой namespace для отладки | `nsenter` | диагностика контейнера с хоста |
| ограничить память службы | `MemoryMax=` в systemd (cgroup) | OOM только у неё |
| ограничить процессор | `CPUQuota=` или `cpu.max` | троттлинг |
| защититься от fork-бомб | `pids.max` / `TasksMax=` | лимит процессов |
| полноценный контейнер | Docker, containerd | образы, сеть, тома поверх тех же механизмов |

Сравнение: виртуальная машина изолирует всё вплоть до ядра, но тяжелее и стартует дольше; контейнер использует общее ядро, поэтому лёгок, но уязвим к ошибкам ядра. Изоляция namespaces отвечает на вопрос «что видно», а не «что разрешено»: для запретов нужны права, capabilities и seccomp ([безопасность](../16-security/basics.ru.md)). Те же механизмы лежат в основе [Docker](../../../docker/modules/01-containers-and-docker/basics.ru.md) и ресурсов в [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/basics.ru.md).

## Попробуйте сами

1. Почему внутри `unshare --pid --fork --mount-proc` процесс `bash` получил номер 1?
2. Чем отличается поведение при превышении `memory.max`, `cpu.max` и `pids.max`?
3. Почему в сценарии пришлось перенести оболочку в группу `init`?

<details>
<summary>Ответы</summary>

1. В новом PID namespace нумерация начинается заново, и первый процесс получает номер 1. `--fork` нужен, чтобы команда стала дочерней по отношению к новому пространству, а `--mount-proc` монтирует свой `/proc`, чтобы `ps` показывал только его процессы.
2. Память: процесс убивается (OOM kill). Процессор: процесс замедляется, группа троттлится. Число процессов: создание нового процесса завершается ошибкой.
3. В cgroup v2 группа, в которой есть процессы, не может включать контроллеры для дочерних групп (правило «нет внутренних процессов»). Чтобы включить `+cpu +pids` в корне, процессы из него переносят в дочернюю группу.

</details>

## Итоги

- Контейнер — процесс Linux в namespaces (что он видит) и cgroups (сколько он берёт); отдельного ядра у него нет.
- Namespaces бывают нескольких видов (`uts`, `pid`, `net`, `mnt`, `ipc`, `user`, `cgroup`, `time`); `unshare` создаёт их для команды.
- Cgroups v2 — каталоги в `/sys/fs/cgroup`: лимиты задаются записью в файлы (`memory.max`, `cpu.max`, `pids.max`), статистика читается из `memory.events`, `cpu.stat`, `pids.events`.
- Память при превышении убивает процесс, процессор замедляет, число процессов блокирует создание новых.
- Изоляция показывает, а не запрещает: права, capabilities и seccomp остаются отдельной темой.

**Дальше:** процесс изолирован и ограничен, и остаётся вопрос, как система вообще запускается. [Модуль 18](../18-boot-and-kernel/basics.ru.md) идёт от включения питания до первого процесса и ядра.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [Kubernetes: ресурсы и QoS](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Docker: основы контейнеров](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7)](https://man7.org/linux/man-pages/man7/cgroups.7.html)
- [unshare(1)](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [nsenter(1)](https://man7.org/linux/man-pages/man1/nsenter.1.html)
- [Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [user_namespaces(7)](https://man7.org/linux/man-pages/man7/user_namespaces.7.html)
