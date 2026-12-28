---
title: "Загрузка и ядро: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Загрузка и ядро: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

У контейнера нет своего ядра, и он не проходит загрузку: команды ниже выполнялись в контейнере Ubuntu 26.04 под Docker Desktop и показывают ядро его виртуальной машины. Этапы GRUB и UEFI описаны по документации.

## О чём этот модуль

От нажатия кнопки питания до приглашения входа проходит цепочка из нескольких программ, и когда система не загружается или ведёт себя странно, нужно знать, на каком звене искать. Кроме того, ядро настраивается на лету: часть поведения системы зависит от параметров, которые можно прочитать и изменить без перезагрузки. Модуль опирается на [systemd](../11-systemd/basics.ru.md), последнее звено цепочки, и на [диски](../13-storage-and-disks/basics.ru.md): корневая файловая система находится именно там.

К концу модуля читатель умеет:

- назвать звенья загрузки: UEFI, загрузчик, ядро с initramfs, systemd;
- прочитать версию ядра и параметры, переданные загрузчиком;
- прочитать и изменить параметр ядра через `sysctl` и сделать изменение постоянным;
- посмотреть загруженные модули ядра.

## Цепочка загрузки

```mermaid
flowchart LR
    A[UEFI firmware] --> B[GRUB]
    B --> C[kernel + initramfs]
    C --> D[real root filesystem]
    D --> E[systemd, PID 1]
    E --> F[default.target]
```

1. **UEFI** проверяет оборудование и запускает загрузчик с системного раздела EFI.
2. **GRUB** показывает меню, загружает ядро и initramfs, передаёт параметры.
3. **Ядро** инициализирует железо и распаковывает initramfs в память.
4. **/init** из initramfs загружает драйверы, находит корень (LVM, RAID, шифрование) и переключается на него.
5. **systemd** запускает юниты до целевого `default.target`.

> ⚠️ Проверить: этапы 1–4 здесь не воспроизводились.

## Ядро и параметры

```console
$ uname -r
6.6.87.2-microsoft-standard-WSL2
$ uname -m
x86_64
$ cat /proc/cmdline
initrd=\initrd.img WSL_ROOT_INIT=1 panic=-1 nr_cpus=12 hv_utils.timesync_implicit=1 console=hvc0 debug pty.legacy_count=0 WSL_ENABLE_CRASH_DUMP=1
```

Первая команда — версия ядра, `/proc/cmdline` — строка параметров, переданных загрузчиком.

## sysctl

Параметры ядра доступны как файлы в `/proc/sys`; точки в имени соответствуют каталогам.

```console
$ cat /proc/sys/kernel/ostype
Linux
$ sysctl net.ipv4.ip_forward vm.swappiness
net.ipv4.ip_forward = 1
vm.swappiness = 60
$ cat /proc/sys/vm/swappiness
60
$ sysctl -a 2>/dev/null | wc -l
956
```

`sysctl -w имя=значение` меняет значение до перезагрузки. В непривилегированном контейнере `/proc/sys` смонтирован только для чтения. Обратите внимание на подвох: эта версия `sysctl` печатает ошибку и «новое» значение, а код возврата 0 — проверяйте результат чтением.

```console
$ sysctl -w vm.swappiness=10; echo "exit=$?"
sysctl: setting key "vm.swappiness", ignoring: Read-only file system
vm.swappiness = 10
exit=0
```

## Модули ядра

```console
$ wc -l < /proc/modules
40
$ lsmod | head -4
Module                  Size  Used by
intel_rapl_msr         16384  0
intel_rapl_common      32768  1 intel_rapl_msr
kvm_intel             356352  0
```

`modinfo <модуль>` — сведения и параметры, `modprobe <модуль>` — загрузить, `modprobe -r` — выгрузить. Файлы модулей лежат в `/lib/modules/$(uname -r)/`.

## Аналогия: запуск спектакля

Загрузка похожа на подготовку спектакля. Сторож отпирает здание (UEFI проверяет железо), администратор выбирает, какой спектакль играть, и приносит декорации (загрузчик выбирает ядро и передаёт параметры), монтировщики в служебном проходе собирают минимальную сцену, чтобы вообще добраться до зала (initramfs находит корневую файловую систему), а режиссёр распределяет актёров по ролям и ведёт спектакль до конца (systemd запускает службы). Параметры ядра — это записка режиссёра, которую можно править и в зале, не останавливая спектакль (`sysctl`).

Цепочка загрузки показана на диаграмме выше, а ниже разобрана на практике то звено, которое доступно из работающей системы, — параметры ядра.

## Сценарий: настроить параметр ядра так, чтобы он пережил перезагрузку

Параметр `vm.swappiness` определяет, как охотно ядро выгружает память процессов в своп (меньше значение — меньше выгрузки). Администратор снижает его с 60 до 10 для сервера базы данных. Сценарий выполнялся от root в WSL2 с Ubuntu 24.04 (ядро Linux 6.6.87.2), потому что в обычном контейнере `/proc/sys` доступен только для чтения. После прогона значение возвращено к 60, а файл удалён:

```bash
echo "kernel: $(uname -r)"
echo "=== read, change, verify"
sysctl vm.swappiness
sysctl -w vm.swappiness=10
cat /proc/sys/vm/swappiness
echo "=== the change is lost on reboot unless written to a file"
echo 'vm.swappiness = 10' > /etc/sysctl.d/99-shop.conf
sysctl -w vm.swappiness=60 >/dev/null
echo "before --system: $(cat /proc/sys/vm/swappiness)"
sysctl --system 2>&1 | grep -E '99-shop|swappiness'
echo "after --system:  $(cat /proc/sys/vm/swappiness)"
echo "=== a typo in a key"
sysctl -w vm.swapiness=10; echo "exit=$?"
echo "=== modules"
lsmod | head -3
echo "=== boot facts"
tr ' ' '\n' < /proc/cmdline | head -3
ls /sys/firmware/efi >/dev/null 2>&1 && echo "booted via UEFI" || echo "no /sys/firmware/efi (BIOS or a VM without UEFI)"
rm /etc/sysctl.d/99-shop.conf; sysctl -w vm.swappiness=60 >/dev/null
```

```text
sysctl: cannot stat /proc/sys/vm/swapiness: No such file or directory
wappiness = 60
vm.swappiness = 10
10
=== the change is lost on reboot unless written to a file
before --system: 60
* Applying /etc/sysctl.d/99-shop.conf ...
vm.swappiness = 10
after --system:  10
=== a typo in a key
exit=1
=== modules
Module                  Size  Used by
nfnetlink_queue        24576  1
nft_queue              12288  8
=== boot facts
initrd=\initrd.img
WSL_ROOT_INIT=1
panic=-1
no /sys/firmware/efi (BIOS or a VM without UEFI)
```

### Разбор

- `sysctl vm.swappiness` читает значение (60 по умолчанию), `sysctl -w` меняет, а `cat /proc/sys/vm/swappiness` подтверждает: `sysctl` лишь обёртка над файлами `/proc/sys`, точки в имени заменяют слеши.
- Изменение через `-w` действует только до перезагрузки: ядро при старте возвращает значения по умолчанию. Постоянная настройка — файл в `/etc/sysctl.d/` (`99-shop.conf`, номер задаёт порядок применения, более поздние файлы побеждают). После возврата к 60 команда `sysctl --system` перечитала все файлы, и значение снова стало 10. Так же настройки применяются при каждой загрузке.
- Опечатка в имени ключа (`vm.swapiness`) даёт `cannot stat /proc/sys/vm/swapiness` и код выхода 1, поэтому в скриптах код возврата проверяют, а итог подтверждают чтением. В контейнере с `/proc/sys` только для чтения та же команда выдала ошибку, но вернула код 0 (см. выше).
- `lsmod` показывает загруженные модули ядра: драйверы и подсистемы, которые подгружаются по требованию, а не вшиты в ядро. В WSL список короткий и устроен иначе, чем на обычной машине.
- Параметры, переданные загрузчиком, видны в `/proc/cmdline` (здесь `initrd`, `WSL_ROOT_INIT`, `panic`). Отсутствие каталога `/sys/firmware/efi` означает, что система загружена не через UEFI: для WSL2 это норма, а на обычной машине такая проверка отличает UEFI от BIOS.

## Зачем нужен initramfs

Ядру нужно смонтировать корневую файловую систему, но драйвер диска, RAID или шифрования может лежать как раз на ней. Поэтому загрузчик передаёт ядру ещё и небольшой образ initramfs, который распаковывается в память. В нём есть минимальный набор драйверов и скриптов: найти корневое устройство (по `UUID` из [модуля о дисках](../13-storage-and-disks/basics.ru.md)), собрать LVM или RAID, запросить пароль шифрования, смонтировать корень и передать управление `/sbin/init`, то есть systemd. Если на этом шаге чего-то не хватает, система останавливается с приглашением initramfs: корень не найден, а искать причину нужно в драйверах и в `root=` из `/proc/cmdline`.

## Если система не загружается

Диагностика идёт по звеньям. Нет меню загрузчика — проблема в UEFI или в GRUB. Меню есть, но ядро не стартует — смотрят параметры в `/proc/cmdline` и пробуют предыдущее ядро из подменю GRUB. Остановка в initramfs указывает на корневое устройство. Если загрузка дошла до systemd, но служба не стартует, причину ищут в журнале предыдущей загрузки (`journalctl -b -1`, [systemd](../11-systemd/basics.ru.md)). Для восстановления используют режим rescue или загрузку с установочного носителя и `chroot` в корень установленной системы. Перед правкой загрузчика и `fstab` копию настроек делают заранее: ошибка в них может сделать систему недоступной.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| узнать версию ядра | `uname -r` | быстро |
| посмотреть параметры загрузки | `/proc/cmdline` | то, что передал загрузчик |
| временно изменить параметр ядра | `sysctl -w` | до перезагрузки |
| изменить навсегда | файл в `/etc/sysctl.d/` и `sysctl --system` | применяется при загрузке |
| загрузить драйвер | `modprobe` | зависимости подтянутся сами |
| не грузить модуль | `blacklist` в `/etc/modprobe.d/` | ([продвинутая теория](advanced.ru.md)) |
| система не загружается | меню GRUB, rescue-режим, журнал `journalctl -b -1` | смотреть звено, на котором остановка |

Сравнение: правка `/proc/sys` вручную и `sysctl -w` равнозначны, а `sysctl.d` добавляет постоянство. Для параметров конкретной службы лучше её собственная настройка, а не общесистемный `sysctl`. В Kubernetes некоторые `sysctl` задают на уровне пода (безопасный набор) или узла, в Docker — флагом `--sysctl` для безопасных параметров ([Docker](../../../docker/modules/01-containers-and-docker/basics.ru.md)). В Windows аналогом служит реестр, а загрузчиком — Windows Boot Manager.

## Попробуйте сами

1. Почему после перезагрузки значение, заданное через `sysctl -w`, пропадёт?
2. Что покажет `sysctl vm.swapiness=10` с опечаткой и как это отличается от записи в контейнере с read-only `/proc/sys`?
3. Какой файл содержит параметры, переданные загрузчиком?

<details>
<summary>Ответы</summary>

1. `sysctl -w` меняет значение только в работающем ядре. При старте ядро берёт значения по умолчанию, а постоянные настройки применяются из файлов `/etc/sysctl.d/` (через `sysctl --system` или при загрузке).
2. С опечаткой: `cannot stat /proc/sys/vm/swapiness: No such file or directory` и код выхода 1. В контейнере с read-only `/proc/sys` ключ существует, поэтому команда пишет ошибку записи, но (в той версии) возвращает код 0, поэтому результат проверяют чтением.
3. `/proc/cmdline`.

</details>

## Итоги

- Загрузка идёт цепочкой: UEFI, загрузчик (GRUB), ядро с initramfs, systemd; на каком звене остановка, там и ищут причину.
- `uname -r` показывает версию ядра, `/proc/cmdline` — параметры загрузчика.
- Параметры ядра лежат в `/proc/sys` и меняются через `sysctl`; `sysctl -w` действует до перезагрузки, постоянные настройки хранятся в `/etc/sysctl.d/`.
- Результат изменения подтверждают чтением, а не кодом возврата.
- Драйверы подгружаются модулями (`lsmod`, `modprobe`).

**Дальше:** базовый курс по Linux пройден. [Продвинутая теория](advanced.ru.md) этого модуля разбирает GRUB, initramfs и параметры ядра подробнее, а на практике навыки закрепляют проекты и задачи [код-ревью](../../code-review/overview.ru.md) трека.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [17 · Namespaces и cgroups](../../modules/17-namespaces-and-cgroups/overview.ru.md)

## Источники

- [bootup(7)](https://www.freedesktop.org/software/systemd/man/latest/bootup.html)
- [GRUB manual: configuration](https://www.gnu.org/software/grub/manual/grub/html_node/Simple-configuration.html)
- [Kernel command-line parameters](https://docs.kernel.org/admin-guide/kernel-parameters.html)
- [sysctl(8)](https://man7.org/linux/man-pages/man8/sysctl.8.html)
- [modprobe(8)](https://man7.org/linux/man-pages/man8/modprobe.8.html)
- [initramfs](https://docs.kernel.org/filesystems/ramfs-rootfs-initramfs.html)
