---
title: "Словарь терминов: Linux"
lang: ru
track: linux
kind: track
doc: glossary
slug: linux
tags: [linux, glossary]
versions: "Ubuntu LTS (WSL2)"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Linux

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Ядро

<!-- match: ядро, ядра, ядру, ядром, ядре, kernel -->

Центральная часть системы: управляет процессами, памятью, устройствами и обслуживает системные вызовы. [Подробнее](modules/18-boot-and-kernel/basics.ru.md)

## Дистрибутив

<!-- match: дистрибутив, дистрибутива, дистрибутивы, дистрибутивов, дистрибутиве -->

Ядро Linux вместе с набором программ и менеджером пакетов: Ubuntu, Debian, Fedora. [Подробнее](modules/01-setup/basics.ru.md)

## WSL

<!-- match: WSL, WSL2 -->

Подсистема Windows для запуска Linux. [Подробнее](modules/01-setup/basics.ru.md)

## Shell

<!-- match: shell, оболочка, оболочки, оболочке, командная оболочка -->

Программа, читающая команды и запускающая другие программы: bash, zsh. [Подробнее](modules/03-shell-basics/basics.ru.md)

## Переменная окружения

<!-- match: переменная окружения, переменные окружения, переменных окружения, переменной окружения -->

Именованная строка, которую процесс получает от родителя. [Подробнее](modules/03-shell-basics/basics.ru.md)

## PATH

<!-- match: =PATH -->

Список каталогов, в которых shell ищет команды. [Подробнее](modules/03-shell-basics/basics.ru.md)

## Конвейер (pipe)

<!-- match: pipe, pipes, пайп, пайпа, пайпы, конвейер, конвейера -->

`a | b` — вывод первой команды становится вводом второй. [Подробнее](modules/03-shell-basics/basics.ru.md)

## stdin, stdout, stderr

<!-- match: stdin, stdout, stderr -->

Стандартные потоки процесса: ввод, вывод и вывод ошибок. [Подробнее](modules/03-shell-basics/basics.ru.md)

## Перенаправление

<!-- match: перенаправление, перенаправления, перенаправлений, redirect -->

Направление потока в файл или другой поток: `>`, `>>`, `<`, `2>&1`. [Подробнее](modules/03-shell-basics/basics.ru.md)

## Код выхода

<!-- match: код выхода, кода выхода, коды выхода, кодом выхода, код возврата, exit code, exit status -->

Число, с которым завершилась программа: 0 — успех, остальное — ошибка. [Подробнее](modules/09-bash-scripting/basics.ru.md)

## inode

<!-- match: inode, inodes, айнод -->

Запись файловой системы с метаданными файла; имя в каталоге лишь ссылается на неё. [Подробнее](modules/02-filesystem/basics.ru.md)

## Символическая и жёсткая ссылка

<!-- match: symlink, символическая ссылка, символические ссылки, символической ссылки, жёсткая ссылка, жёсткие ссылки -->

Жёсткая ссылка — ещё одно имя того же inode, символическая — файл с путём к цели. [Подробнее](modules/02-filesystem/basics.ru.md)

## Точка монтирования

<!-- match: точка монтирования, точки монтирования, точку монтирования, монтирование, монтирования -->

Каталог, в котором становится видна другая файловая система. [Подробнее](modules/13-storage-and-disks/basics.ru.md)

## Права доступа

<!-- match: права доступа, прав доступа, permissions -->

Чтение, запись и выполнение для владельца, группы и остальных. [Подробнее](modules/04-files-and-permissions/basics.ru.md)

## root

<!-- match: `root` -->

Суперпользователь с UID 0, которому разрешено почти всё. [Подробнее](modules/08-users-and-groups/basics.ru.md)

## sudo

<!-- match: sudo -->

Выполнение команды с правами другого пользователя, обычно root, по правилам `sudoers`. [Подробнее](modules/08-users-and-groups/basics.ru.md)

## setuid

<!-- match: setuid, SUID -->

Бит файла: программа запускается с правами владельца, а не запустившего. [Подробнее](modules/16-security/basics.ru.md)

## umask

<!-- match: umask -->

Маска прав, отнимаемых у вновь создаваемых файлов. [Подробнее](modules/04-files-and-permissions/basics.ru.md)

## Регулярное выражение

<!-- match: регулярное выражение, регулярные выражения, регулярных выражений, регулярку, regex -->

Шаблон для поиска и разбора текста. [Подробнее](modules/05-text-processing/basics.ru.md)

## awk и sed

<!-- match: `awk`, `sed`, awk, sed -->

`sed` преобразует поток построчно, `awk` обрабатывает строки по полям. [Подробнее](modules/05-text-processing/basics.ru.md)

## Процесс

<!-- match: процесс, процесса, процессы, процессов, процессу, процессом -->

Запущенная программа со своим PID, памятью и открытыми файлами. [Подробнее](modules/06-processes/basics.ru.md)

## PID

<!-- match: =PID -->

Числовой идентификатор процесса. [Подробнее](modules/06-processes/basics.ru.md)

## Сигнал

<!-- match: сигнал, сигнала, сигналы, сигналов, сигналом -->

Уведомление процессу от ядра или другого процесса: `SIGTERM`, `SIGKILL`, `SIGHUP`. [Подробнее](modules/06-processes/basics.ru.md)

## Зомби

<!-- match: зомби, zombie -->

Завершившийся процесс, чей код выхода родитель ещё не забрал. [Подробнее](modules/06-processes/basics.ru.md)

## Демон

<!-- match: демон, демона, демоны, демонов, daemon -->

Фоновый процесс-служба без терминала. [Подробнее](modules/11-systemd/basics.ru.md)

## Файловый дескриптор

<!-- match: файловый дескриптор, файлового дескриптора, файловые дескрипторы, дескрипторов, file descriptor -->

Номер открытого процессом файла, сокета или канала. [Подробнее](modules/06-processes/basics.ru.md)

## Репозиторий пакетов

<!-- match: репозиторий пакетов, репозитория пакетов, репозитории, apt -->

Сервер с пакетами и их индексом, откуда ставит менеджер пакетов. [Подробнее](modules/07-packages/basics.ru.md)

## systemd

<!-- match: systemd -->

Система инициализации и управления службами в большинстве дистрибутивов. [Подробнее](modules/11-systemd/basics.ru.md)

## Unit

<!-- match: unit, units, юнит, юнита, юниты, unit-файл -->
<!-- in: modules/11-systemd, modules/14-scheduling-tasks, recipes/systemd-service-for-app -->

Описание объекта systemd: служба, таймер, сокет, точка монтирования. [Подробнее](modules/11-systemd/basics.ru.md)

## journald

<!-- match: journald, journalctl, journal -->

Журнал systemd; читают командой `journalctl`. [Подробнее](modules/11-systemd/basics.ru.md)

## cron

<!-- match: cron, crontab -->

Планировщик, запускающий команды по расписанию из crontab. [Подробнее](modules/14-scheduling-tasks/basics.ru.md)

## SSH-ключ

<!-- match: ssh-ключ, SSH-ключ, SSH-ключи, пара ключей, `authorized_keys`, authorized_keys -->

Пара ключей: открытый кладут на сервер, закрытый остаётся у вас. [Подробнее](modules/12-ssh/basics.ru.md)

## Порт

<!-- match: порт, порта, порты, портов, порту -->

Номер, по которому система выбирает программу-получателя сетевых данных. [Подробнее](modules/10-networking/basics.ru.md)

## DNS

<!-- match: DNS -->

Система, переводящая имена в IP-адреса. [Подробнее](modules/10-networking/basics.ru.md)

## Firewall

<!-- match: firewall, брандмауэр, файрвол, ufw, nftables, iptables -->

Фильтр сетевого трафика по правилам. [Подробнее](modules/16-security/basics.ru.md)

## Раздел диска

<!-- match: раздел диска, разделы диска, разделов диска -->

Выделенная часть диска под файловую систему или swap. [Подробнее](modules/13-storage-and-disks/basics.ru.md)

## LVM

<!-- match: LVM -->

Менеджер логических томов: объединяет диски и позволяет менять размеры томов. [Подробнее](modules/13-storage-and-disks/basics.ru.md)

## Swap

<!-- match: swap, своп, свопа -->

Место на диске, куда ядро вытесняет редко используемые страницы памяти. [Подробнее](modules/15-performance-troubleshooting/basics.ru.md)

## Load average

<!-- match: load average, средняя нагрузка, средней нагрузки -->

Среднее число процессов, выполняющихся или ждущих (в Linux — включая непрерываемое ожидание), за 1, 5 и 15 минут. [Подробнее](modules/15-performance-troubleshooting/basics.ru.md)

## OOM killer

<!-- match: OOM killer, OOM -->

Механизм ядра, убивающий процесс при нехватке памяти. [Подробнее](modules/15-performance-troubleshooting/basics.ru.md)

## Системный вызов

<!-- match: системный вызов, системные вызовы, системных вызовов, syscall, strace -->

Обращение программы к ядру за услугой: открыть файл, создать процесс. [Подробнее](modules/15-performance-troubleshooting/basics.ru.md)

## Namespaces

<!-- match: namespaces, namespace, пространства имён, пространств имён -->

Изоляция того, что видит процесс: PID, сеть, файловые системы, пользователи. Основа контейнеров. [Подробнее](modules/17-namespaces-and-cgroups/basics.ru.md)

## cgroups

<!-- match: cgroups, cgroup -->

Ограничение и учёт ресурсов группы процессов. [Подробнее](modules/17-namespaces-and-cgroups/basics.ru.md)

## Загрузчик

<!-- match: загрузчик, загрузчика, GRUB, bootloader -->

Программа, загружающая ядро при включении компьютера. [Подробнее](modules/18-boot-and-kernel/basics.ru.md)

## initramfs

<!-- match: initramfs, initrd -->

Временная файловая система в памяти с драйверами, нужными до монтирования корня. [Подробнее](modules/18-boot-and-kernel/basics.ru.md)

## Модуль ядра

<!-- match: модуль ядра, модули ядра, модулей ядра, kernel module -->

Код, подгружаемый в ядро на ходу, например драйвер. [Подробнее](modules/18-boot-and-kernel/basics.ru.md)

## Reverse proxy

<!-- match: reverse proxy, обратный прокси, обратного прокси -->

Сервер, принимающий запросы клиентов и передающий их приложениям за собой. [Подробнее](recipes/nginx-reverse-proxy/basics.ru.md)

## Upstream

<!-- match: upstream -->
<!-- in: tools/nginx, recipes/nginx-reverse-proxy -->

Группа серверов приложения, которым nginx передаёт запросы. [Подробнее](tools/nginx/advanced.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентности, идемпотентностью, идемпотентен, идемпотентна, идемпотентные, идемпотентны -->

Свойство операции: повторное выполнение не меняет результат. [Подробнее](tools/ansible/basics.ru.md)

## Playbook

<!-- match: playbook -->

YAML-файл Ansible со списком задач для групп хостов. [Подробнее](tools/ansible/basics.ru.md)

## Inventory

<!-- match: inventory -->
<!-- in: tools/ansible -->

Список управляемых хостов и их групп. [Подробнее](tools/ansible/basics.ru.md)

## Handler

<!-- match: handler, handlers -->
<!-- in: tools/ansible -->

Задача Ansible, которая выполняется в конце play и только после изменения. [Подробнее](tools/ansible/basics.ru.md)
