---
title: "Виртуализация и контейнеры: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Виртуализация и контейнеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы и режимы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 01](../01-os-structure/basics.ru.md) ядро изолировало программы друг от друга. Модуль объясняет, как изолировать целые системы: виртуальные машины и контейнеры. К концу модуля читатель умеет:

- объяснить, чем виртуальная машина отличается от контейнера;
- назвать два механизма контейнеров: пространства имён (что видно) и cgroups (сколько можно);
- предсказать поведение контейнера при нехватке памяти.

## Модель: два способа жить в одном здании

**Виртуальная машина** (virtual machine, VM) притворяется целым компьютером: **гипервизор** (hypervisor) даёт гостевой ОС виртуальное оборудование; обычные команды процессор выполняет напрямую, а привилегированные приводят к перехвату (VM exit), и гипервизор их эмулирует. У гостя своё ядро. **Контейнер** (container) — обычные процессы хоста с ограничениями: у них то же ядро, но свои **пространства имён** (namespaces: свои номера процессов, сеть, файловая система — «что видно») и **cgroups** (control groups: лимиты памяти и процессора — «сколько можно»). Аналогия — отдельные квартиры в одном доме (VM, свои стены и коммуникации) и комнаты с общими коммуникациями (контейнеры).

```mermaid
flowchart TB
  subgraph VM["virtual machine"]
    G["guest OS + own kernel"] --> HV["hypervisor"]
  end
  subgraph CT["containers"]
    C1["process + namespaces + cgroup"] --> HK["host kernel"]
    C2["process + namespaces + cgroup"] --> HK
  end
  HV --> HW["hardware"]
  HK --> HW
```

## Подготовка

Нужен Docker (Linux-контейнеры). Модели в разделах ниже выполняются обычным Python; команды сценария запускаются в терминале хоста.

## Зачем это нужно

Один физический сервер делят многие системы: изолированно, с переносом между машинами и быстрым развёртыванием.

## Виртуальная машина

Гость думает, что работает на железе. Обычные инструкции выполняются напрямую, а привилегированные передают управление гипервизору (VM exit).

```python
class Hypervisor:
    def __init__(self):
        self.virtual_cr3 = {}                          # per-guest copy of privileged state
        self.exits = 0

    def run(self, guest, instructions):
        for op, arg in instructions:
            if op in ("load_cr3", "halt"):             # privileged: trap and emulate
                self.exits += 1
                if op == "load_cr3":
                    self.virtual_cr3[guest] = arg
            # everything else runs directly on the CPU
        return self.exits

h = Hypervisor()
program = [("add", 1), ("load_cr3", 100), ("add", 2), ("halt", None)]
print(h.run("vm1", program), h.virtual_cr3)
```

```text
2 {'vm1': 100}
```

## Контейнер: что видно

Пространство имён PID даёт процессу собственную нумерацию.

```python
class PidNamespace:
    def __init__(self):
        self.next, self.inside = 1, {}

    def spawn(self, host_pid):
        self.inside[self.next] = host_pid
        self.next += 1
        return self.next - 1

a, b = PidNamespace(), PidNamespace()
print(a.spawn(4021), a.spawn(4022), b.spawn(5100))
print(a.inside, b.inside)
```

```text
1 2 1
{1: 4021, 2: 4022} {1: 5100}
```

## Контейнер: сколько можно

```python
class CGroup:
    def __init__(self, memory_max, cpu_quota, period=100_000):
        self.memory_max, self.used = memory_max, 0
        self.cpus = cpu_quota / period

    def charge(self, size):
        if self.used + size > self.memory_max:
            return "OOM"
        self.used += size
        return "ok"

g = CGroup(memory_max=100, cpu_quota=50_000)
print(g.charge(60), g.charge(60), g.cpus)
```

```text
ok OOM 0.5
```

## Ошибки новичка

- ❌ Считать контейнер маленькой VM → ✅ у него общее с хостом ядро.
- ❌ Не задавать лимиты → ✅ один контейнер может занять всё.
- ❌ Хранить данные в верхнем слое → ✅ использовать тома.

## Сценарий: что на самом деле даёт контейнер

Четыре команды Docker на образе `python:3.13-slim` показывают пространство имён процессов, лимиты cgroup, убийство по нехватке памяти и общее ядро. Команды выполняются в терминале хоста (Git Bash: перед командой с абсолютными путями внутри контейнера ставят `MSYS_NO_PATHCONV=1`).

```text
$ docker run --rm python:3.13-slim sh -c 'echo "my pid: $$"; ls /proc | grep -c "^[0-9]"; cat /sys/fs/cgroup/memory.max'
my pid: 1
3
max

$ docker run --rm --memory=64m --cpus=0.5 python:3.13-slim sh -c 'cat /sys/fs/cgroup/memory.max /sys/fs/cgroup/cpu.max'
67108864
50000 100000

$ docker run --rm --memory=64m python:3.13-slim sh -c 'python -c "x = bytearray(200 * 1024 * 1024); x[::4096] = b\"1\" * len(x[::4096]); print(\"allocated\")"; echo "exit code: $?"'
exit code: 137
Killed

$ docker run --rm python:3.13-slim uname -r   # twice, compare the output
same kernel in both containers: yes
```

### Разбор

- Внутри контейнера оболочка получила PID 1, а в `/proc` видны всего три процесса — сама оболочка и две команды конвейера: пространство имён PID скрывает остальные процессы хоста. Это то, что моделирует класс `PidNamespace` выше.
- Без ограничений `memory.max` равен `max`: лимита нет. С флагами `--memory=64m --cpus=0.5` файлы cgroup содержат `67108864` (64 МиБ в байтах) и `50000 100000`: процессам разрешено 50 000 мкс из каждых 100 000, то есть полпроцессора. Docker только записал числа, а лимиты исполняет ядро — как в модели `CGroup`.
- Программа, пытающаяся занять и тронуть 200 МиБ при лимите 64 МиБ, получила `SIGKILL` от ядра (OOM killer): код возврата 137 = 128 + 9. Без касания страниц лимит не сработал бы, как показывал [модуль 06](../06-memory-management/basics.ru.md): считается резидентная память.
- Два контейнера работают на одном ядре (`uname -r` одинаков): контейнер — изолированные процессы, а не отдельная ОС. Виртуальная машина имела бы собственное ядро.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| запуск разных версий приложения на одном хосте | контейнеры | виртуальная машина на каждое |
| другая ОС или ядро, сильная изоляция | виртуальная машина | контейнер: общее ядро |
| недоверенный код | VM или песочница (gVisor, Firecracker) | обычный контейнер |
| быстрый запуск, малые накладные расходы | контейнер | VM |
| лимиты ресурсов | `--memory`, `--cpus` (cgroups) | отсутствие лимитов |

Сравнение с аналогами: Контейнер быстрее и легче, но делит ядро: уязвимость ядра затрагивает все контейнеры. Виртуальная машина тяжелее, зато изоляция сильнее. Практика контейнеров — в треках [Docker](../../../docker/overview.ru.md) и [Kubernetes](../../../kubernetes/overview.ru.md); интерфейс ядра — в треке [Linux](../../../linux/overview.ru.md). Вопросы безопасности контейнеров — в треке [безопасности инфраструктуры](../../../infrastructure-security/overview.ru.md).

> ⚠️ Проверить: перечисленные песочницы (gVisor, Firecracker) названы по общим сведениям и в этом модуле не запускались.

## Попробуйте сами

1. Какой PID получит первый процесс контейнера и почему?
2. Что произойдёт с программой, которая выходит за `--memory`?
3. Почему контейнер нельзя назвать «маленькой VM»?

<details>
<summary>Ответы</summary>

1. PID 1: у контейнера своё пространство имён процессов (сценарий).
2. Ядро завершит её сигналом `SIGKILL` (код 137), если резидентная память превысит лимит (сценарий).
3. У контейнера нет собственного ядра: он делит ядро хоста (сценарий).

</details>

## Итоги

- VM даёт гостю виртуальное оборудование и собственное ядро; гипервизор эмулирует привилегированные команды.
- Контейнер — обычные процессы хоста с пространствами имён и cgroups.
- Пространства имён определяют, что видит процесс; cgroups — сколько ресурсов он может использовать.
- Контейнеры делят ядро хоста: изоляция слабее, запуск быстрее.
- Лимиты памяти и процессора нужно задавать явно.

**Дальше:** как ОС защищает программы и данные друг от друга — права, аутентификация, привилегии — в [модуле 11](../11-security/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [Linux man-pages: namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [Docker: What is Docker?](https://docs.docker.com/get-started/docker-overview/)
