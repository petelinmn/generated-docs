---
title: "Диски и файловые системы: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-28
---

# Диски и файловые системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [файловую систему](../02-filesystem/basics.ru.md). Вывод получен в одноразовом контейнере Ubuntu 26.04 (e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31). «Диски» — обычные файлы, подключённые как loop-устройства:

```bash
docker run --rm -it --privileged --name learn-disk -w /lab ubuntu:26.04 bash
apt-get update && apt-get install -y fdisk e2fsprogs lvm2
```

> ⚠️ `--privileged` даёт контейнеру доступ ко всем устройствам ядра (у Docker Desktop — ядра его виртуальной машины). Работайте только с файлами-образами, никогда с реальными дисками (`/dev/sda`, `/dev/nvme0n1`), и отключайте loop-устройства (`losetup -d`) перед выходом. Номер loop-устройства в выводе заменён на `loopN`.

## О чём этот модуль

Данные живут на дисках, и любой сервис рано или поздно упирается в «No space left on device». Модуль объясняет путь от блочного устройства до каталога: раздел, файловая система, монтирование, и учит находить, что заняло место. Он опирается на [файловую систему](../02-filesystem/basics.ru.md): единое дерево каталогов собирается из нескольких файловых систем, подключённых в точки монтирования.

К концу модуля читатель умеет:

- смотреть свободное место (`df`) и находить, что его занимает (`du`);
- создать файловую систему на устройстве и смонтировать её;
- объяснить, почему `df` и `du` показывают разные цифры;
- безопасно отмонтировать и очистить за собой.

## Свободное место: df и du

```console
$ df -h / | sed "s/  */ /g"
Filesystem Size Used Avail Use% Mounted on
overlay 1007G 41G 915G 5% /
$ mkdir -p data; dd if=/dev/zero of=data/big bs=1M count=30 status=none; echo x > data/small
$ du -sh data
31M	data
$ du -ah data | sort -h
4.0K	data/small
30M	data/big
31M	data
```

- `df -h` — размер, занято и свободно на каждой файловой системе (в контейнере корень — `overlay`).
- `du -sh` — итог по каталогу, `du -ah | sort -h` — что именно занимает место. Даже файл из 2 байт занимает блок 4 КБ.

## Разделы

Разделы описывает таблица разделов (сейчас обычно GPT). `sfdisk` принимает разметку из сценария, `fdisk` — интерактивный:

```console
$ truncate -s 200M disk.img
$ printf "label: gpt\n,100M,L\n,,L\n" | sfdisk -q disk.img
$ sfdisk -l disk.img | grep -E "^(Disklabel|disk.img)"
Disklabel type: gpt
disk.img1    2048 206847  204800  100M Linux filesystem
disk.img2  206848 407551  200704   98M Linux filesystem
```

На реальной системе разделы видны в `lsblk` как `sda1`, `nvme0n1p1` и т. п.

## Файловая система на loop-устройстве

**Loop-устройство** превращает файл в блочное устройство — удобно для учёбы:

```console
$ truncate -s 100M fs.img; L=$(losetup -f --show fs.img)
$ mkfs.ext4 -q -L learndata $L
$ blkid $L
/dev/loopN: LABEL="learndata" UUID="..." BLOCK_SIZE="4096" TYPE="ext4"
```

`mkfs.ext4` создаёт файловую систему (всё, что было на устройстве, теряется). `blkid` показывает метку, тип и `UUID` — по нему устройство находят в `fstab`.

## Монтирование

```console
$ mkdir -p /mnt/data; mount $L /mnt/data
$ findmnt -n -o SOURCE,TARGET,FSTYPE /mnt/data
/dev/loopN /mnt/data ext4
$ df -h /mnt/data | tail -1 | awk '{print $2, $3, $4, $5, $6}'
90M 152K 83M 1% /mnt/data
$ echo hello > /mnt/data/f.txt; ls /mnt/data
f.txt
lost+found
$ cd /mnt/data && umount /mnt/data; cd /lab
umount: /mnt/data: target is busy.
$ umount /mnt/data; ls /mnt/data; echo exit=$?
exit=0
```

- Из 100 МБ доступно 90M: часть места занимают метаданные (таблицы inode, журнал), а `Avail` меньше ещё и из-за резерва для root (см. [продвинутую теорию](advanced.ru.md#проверка-и-параметры-ext4)).
- `umount` не отключит файловую систему, пока она используется — хотя бы текущим каталогом оболочки.
- После `umount` каталог пуст: файлы остались на устройстве, а не в `/mnt/data`.

## Только чтение

```console
$ mount -o ro $L /mnt/data; touch /mnt/data/x
touch: cannot touch '/mnt/data/x': Read-only file system
$ mount -o remount,rw /mnt/data; touch /mnt/data/x && echo writable
writable
```

`-o remount,…` меняет параметры без отмонтирования.

## Уборка

```bash
umount /mnt/data; losetup -d $L
```

## Аналогия: склад, стеллаж и ярлык на двери

Диск — пустое помещение. Раздел — отгороженная секция. Файловая система — стеллажи с картотекой: в картотеке записано, какая вещь на какой полке. Монтирование — табличка на двери в общем коридоре: пока таблички нет, секция существует, но попасть в неё из дерева каталогов нельзя. `df` спрашивает у картотеки секции, сколько полок занято, а `du` обходит стеллажи и считает вещи, до которых можно дотянуться. Разница между ними появляется, когда вещь убрана из картотеки, но ещё лежит на полке, потому что кто-то её держит в руках.

```mermaid
flowchart LR
    D["диск или файл-образ"] --> P["раздел"]
    P --> F["файловая система (mkfs)"]
    F -->|mount| M["каталог в дереве"]
    M --> A["df: сколько занято"]
    M --> B["du: кто занял"]
```

## Сценарий: диск с логами заполнился

Каталог `/var/shoplogs` — отдельная небольшая файловая система (20 МБ на loop-устройстве) с логами магазина. Журнал `trace.log` вышел из-под контроля и занял всё место. Сценарий проходит весь путь: создание и монтирование, переполнение, поиск виновника, освобождение места, а потом два случая, в которых цифры расходятся с ожиданием. Он запускается в контейнере из подготовки модуля:

```bash
truncate -s 20M logs.img; L=$(losetup -f --show logs.img)
mkfs.ext4 -q -L logs $L
mkdir -p /var/shoplogs; mount $L /var/shoplogs
mkdir -p /var/shoplogs/app /var/shoplogs/audit
dd if=/dev/zero of=/var/shoplogs/app/debug.log bs=1M count=6 status=none
dd if=/dev/zero of=/var/shoplogs/audit/audit.log bs=1M count=2 status=none
echo "=== fill"
dd if=/dev/zero of=/var/shoplogs/app/trace.log bs=1M count=100 status=none 2>&1 | sed 's/^dd: //'; echo "exit=${PIPESTATUS[0]}"
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "x" > /var/shoplogs/new.txt; echo "write exit=$?"
echo "=== who"
du -ah /var/shoplogs | sort -h | tail -4
echo "=== delete"
rm /var/shoplogs/app/trace.log
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "=== deleted but open"
dd if=/dev/zero of=/var/shoplogs/app/held.log bs=1M count=4 status=none
sleep 300 < /var/shoplogs/app/held.log & P=$!
rm /var/shoplogs/app/held.log
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
du -sh /var/shoplogs
ls -l /proc/$P/fd | grep held | sed 's/.* -> /fd -> /'
kill $P; wait $P 2>/dev/null
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "=== hidden by mount"
mkdir -p /var/shoplogs/old; umount /var/shoplogs
mkdir -p /mnt/t; echo hi > /mnt/t/under.txt; mount $L /mnt/t; ls /mnt/t; umount /mnt/t; ls /mnt/t
losetup -d $L
```

```text
=== fill
IO error: No space left on device
exit=1
15M 15M 0 100%
/s.sh: line 13: echo: write error: No space left on device
write exit=1
=== who
6.0M	/var/shoplogs/app/debug.log
6.2M	/var/shoplogs/app/trace.log
13M	/var/shoplogs/app
15M	/var/shoplogs
=== delete
15M 8.2M 5.2M 62%
=== deleted but open
15M 13M 1.2M 92%
8.1M	/var/shoplogs
fd -> /var/shoplogs/app/held.log (deleted)
15M 8.2M 5.2M 62%
=== hidden by mount
app
audit
lost+found
new.txt
old
under.txt
```

### Разбор

- Файловая система размером 20 МБ даёт только 15M: остальное занимают метаданные и журнал. Заполняющий `dd` завершился ошибкой `No space left on device`, `df` показывает `100%`, и даже запись одной строки в `new.txt` не проходит (`write exit=1`). Ошибка относится к файловой системе целиком, а не к конкретному файлу.
- `du -ah | sort -h` ставит самые большие каталоги в конец и сразу показывает, что в `app` лежат `debug.log` и разросшийся `trace.log`. `df` отвечает на вопрос «сколько», `du` — на вопрос «кто».
- После `rm trace.log` занято снова 8.2M и свободно 5.2M: удаление освободило место сразу.
- Во втором случае файл `held.log` удалён, но процесс `sleep` держит его открытым (`/proc/<pid>/fd` показывает `(deleted)`). `du` видит только оставшиеся имена и насчитывает 8.1M, а `df` — реально занятые блоки, 13M. Место освобождается, когда последний процесс закрывает файл: после `kill` занято снова 8.2M. Такой разрыв в `df` и `du` — классический признак удалённого, но открытого файла, например лога, который всё ещё пишет сервис. Лекарство — перезапуск или переоткрытие лога сервисом ([процессы и сигналы](../06-processes/basics.ru.md)).
- В третьем случае файл `under.txt` лежал в каталоге `/mnt/t` до монтирования. Пока сверху смонтирована файловая система, виден её корень, а `under.txt` скрыт; после `umount` он снова виден. Файлы не пропадают, а перекрываются точкой монтирования.

## Постоянное монтирование и inode

Команда `mount` действует до перезагрузки. Чтобы файловая система подключалась при каждой загрузке, её описывают в `/etc/fstab`: одна строка с устройством, точкой монтирования, типом, параметрами и порядком проверки. Устройство лучше указывать по `UUID` из `blkid`, а не по имени `/dev/sdb1`: имена зависят от порядка обнаружения дисков и могут смениться ([продвинутая теория](advanced.ru.md#fstab)). Ошибка в `fstab` может помешать загрузке, поэтому сначала проверяют запись командой `mount -a` на работающей системе.

Свободное место измеряется не только байтами. Каждый файл занимает inode, запись метаданных, и их число задаётся при создании файловой системы. Миллионы крошечных файлов исчерпают inode при свободных гигабайтах: запись тогда тоже завершается ошибкой `No space left on device`, а `df -i` показывает `100%` в колонке `IUse%`. Поэтому при загадочном «нет места» с `df -h`, на котором всё в порядке, стоит выполнить `df -i`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| сколько места свободно | `df -h` | по файловым системам |
| что заняло место | `du -ah \| sort -h` | по файлам и каталогам |
| посмотреть устройства и разделы | `lsblk`, `blkid` | имена, типы, `UUID` |
| подключить на время | `mount` | без правки конфигурации |
| подключать при загрузке | запись в `/etc/fstab` по `UUID` | имя устройства может меняться |
| учебный диск без железа | файл и `losetup` | безопасно |
| `df` показывает больше, чем `du` | открытые удалённые файлы | `lsof` или `/proc/<pid>/fd` |

Сравнение: для гибкого изменения размеров вместо обычных разделов берут LVM (логические тома, [продвинутая теория](advanced.ru.md)); для отказоустойчивости — RAID; для облаков и контейнеров — тома, которые платформа подключает сама ([тома Docker](../../../docker/modules/04-volumes-and-data/basics.ru.md), [PersistentVolume в Kubernetes](../../../kubernetes/modules/08-storage/basics.ru.md)). В Windows ту же роль играют буквы дисков и NTFS, а точек монтирования в дереве нет.

## Попробуйте сами

1. Почему в файловой системе на 20 МБ доступно только 15M?
2. `df` показывает 92%, а `du` насчитывает 8.1M. Что это значит и как исправить?
3. Что увидит читатель в каталоге, если смонтировать файловую систему поверх каталога с файлами?

<details>
<summary>Ответы</summary>

1. Часть места занимают метаданные: таблицы inode и журнал ext4; ещё часть резервируется для root ([продвинутая теория](advanced.ru.md#проверка-и-параметры-ext4)). Поэтому `df` показывает меньше, чем размер образа.
2. Удалённый файл открыт процессом: `du` его не видит, а блоки заняты. Найти процесс можно по `/proc/<pid>/fd` (ссылка помечена `(deleted)`); место вернётся после закрытия файла или перезапуска процесса.
3. Только содержимое смонтированной файловой системы. Прежние файлы не пропали и вернутся после `umount`.

</details>

## Типичные ошибки новичков

- ❌ `mkfs` не на то устройство → ✅ сначала `lsblk`/`blkid`, проверить имя дважды.
- ❌ Искать большие файлы через `df` → ✅ `df` — по файловым системам, `du` — по файлам.
- ❌ `umount` из каталога внутри точки монтирования → ✅ выйти из неё.
- ❌ Положить файлы в каталог, а потом смонтировать поверх → ✅ они не пропали, а скрыты до `umount`.

## Итоги

- Устройство превращается в каталог цепочкой: раздел, файловая система (`mkfs`), монтирование (`mount`).
- `df` показывает занятость файловых систем, `du` — что занимает место внутри каталога.
- Переполнение файловой системы блокирует запись всем, даже мелким файлам; удаление большого файла освобождает место сразу.
- Если `df` показывает больше, чем `du`, место держит удалённый, но открытый файл.
- Монтирование поверх непустого каталога скрывает файлы, а не удаляет; перед выходом отмонтируйте и отключите loop-устройство.

**Дальше:** диск готов, и на нём запускаются периодические задания: резервные копии, ротация логов, очистка. [Модуль 14](../14-scheduling-tasks/basics.ru.md) показывает cron и таймеры systemd.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Файловая система](../02-filesystem/basics.ru.md)

## Источники

- [mount(8) — util-linux](https://man7.org/linux/man-pages/man8/mount.8.html)
- [df(1)](https://man7.org/linux/man-pages/man1/df.1.html), [du(1)](https://man7.org/linux/man-pages/man1/du.1.html)
- [sfdisk(8)](https://man7.org/linux/man-pages/man8/sfdisk.8.html)
- [losetup(8)](https://man7.org/linux/man-pages/man8/losetup.8.html)
- [mkfs.ext4 / mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
