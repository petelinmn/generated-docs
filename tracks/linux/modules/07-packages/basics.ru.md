---
title: "Пакеты: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-28
---

# Пакеты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [файловую систему](../02-filesystem/basics.ru.md). Вывод получен в контейнерах `ubuntu:26.04` (apt 3.2.1) и `fedora:latest` (Fedora 45, dnf5 5.4.6.0, rpm). Под root; `apt-get update` выполнен заранее.

> ⚠️ Установка и удаление пакетов меняют систему. Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash` (или `fedora:latest`).

## О чём этот модуль

После [модуля 06](../06-processes/basics.ru.md) понятно, как работают программы; теперь нужно получить программу на машину. В Linux почти всё ставится пакетами из репозиториев: менеджер пакетов скачивает программу, подтягивает нужные ей библиотеки и следит за файлами. Модуль объясняет, как это устроено на Ubuntu и Debian (`apt`, `dpkg`) и чем отличается семейство Red Hat (`dnf`, `rpm`).

К концу модуля читатель умеет:

- обновлять индексы, искать пакеты и смотреть их зависимости;
- устанавливать и удалять пакеты и отличать `remove` от `purge`;
- выяснять, какому пакету принадлежит файл и какие файлы есть у пакета;
- заранее проверять установку симуляцией.

## Индекс и поиск

```console
$ apt-get update 2>&1 | tail -2
Fetched 27.7 MB in 28s (989 kB/s)
Reading package lists...
$ apt-cache policy tree | head -5
tree:
  Installed: (none)
  Candidate: 2.3.1-1
  Version table:
     2.3.1-1 500
$ apt-cache search --names-only "^tree$"
tree - displays an indented directory tree, in color
$ apt-cache show tree | grep -E "^(Package|Version|Depends|Section|Installed-Size)"
Package: tree
Section: universe/utils
Installed-Size: 122
Version: 2.3.1-1
Depends: libc6 (>= 2.38)
```

- `update` скачивает индексы пакетов из репозиториев.
- `policy` показывает установленную версию (`Installed`) и ту, что будет установлена (`Candidate`).
- `show` — метаданные: зависимости (`Depends`), раздел, размер.

## Установка и удаление

```console
$ which tree; echo "exit=$?"
exit=1
$ apt-get install -y tree 2>&1 | grep -E "^(The following|Setting up|Unpacking)|newly installed"
The following NEW packages will be installed:
0 upgraded, 1 newly installed, 0 to remove and 14 not upgraded.
Unpacking tree (2.3.1-1) ...
Setting up tree (2.3.1-1) ...
$ which tree; dpkg -s tree | grep -E "^(Status|Version)"
/usr/bin/tree
Status: install ok installed
Version: 2.3.1-1
$ apt-get remove -y tree 2>&1 | grep -E "^(The following|Removing)"
The following packages will be REMOVED:
Removing tree (2.3.1-1) ...
$ apt-get install -y nosuchpkg 2>&1 | tail -2; echo "exit=${PIPESTATUS[0]}"
Reading state information...
E: Unable to locate package nosuchpkg
exit=100
```

`-y` отвечает «да» на вопросы, что важно в скриптах. Неизвестный пакет — ошибка с кодом 100.

## Чьи это файлы

```console
$ dpkg -L tree | head -6
/.
/usr
/usr/bin
/usr/bin/tree
/usr/share
/usr/share/doc
$ dpkg -S /usr/bin/tree
tree: /usr/bin/tree
$ dpkg -l tree | tail -1 | cut -c1-40
ii  tree           2.3.1-1      amd64
```

- `dpkg -L пакет` — файлы пакета, `dpkg -S путь` — какому пакету принадлежит файл.
- В `dpkg -l` первая колонка `ii` означает «желаемое и фактическое состояние — установлен».

## Семейство Red Hat: dnf и rpm

```console
$ dnf -q info tree | grep -E "^(Name|Version|Repository)"
Name           : tree
Version        : 2.3.1
Repository     : fedora
$ dnf -q install -y tree
$ rpm -q tree
tree-2.3.1-2.fc45.x86_64
$ rpm -ql tree | head -3
/usr/bin/tree
/usr/lib/.build-id
/usr/lib/.build-id/ee
$ rpm -qf /usr/bin/tree
tree-2.3.1-2.fc45.x86_64
$ dnf -q remove -y tree; rpm -q tree
package tree is not installed
```

| Задача | apt / dpkg | dnf / rpm |
|---|---|---|
| Обновить индекс | `apt-get update` | делается автоматически |
| Установить | `apt-get install` | `dnf install` |
| Удалить | `apt-get remove`, `purge` | `dnf remove` |
| Файлы пакета | `dpkg -L` | `rpm -ql` |
| Владелец файла | `dpkg -S` | `rpm -qf` |
| Версия установленного | `dpkg -s`, `dpkg -l` | `rpm -q` |

## Аналогия: магазин с каталогом и накладной

Репозиторий — склад с каталогом: в каталоге написано, какие пакеты есть, их версии и что каждому нужно для работы (зависимости). `apt update` скачивает свежий каталог, но ничего не привозит. `apt install` оформляет заказ: менеджер сам добавляет в него всё необходимое и записывает в журнал `dpkg`, какие файлы кому принадлежат. Благодаря журналу пакет можно удалить целиком, а любой файл на диске — отследить до пакета.

```mermaid
flowchart LR
    R["Репозиторий (сеть)"] -->|"apt update"| I["Локальный индекс пакетов"]
    I -->|"apt install nginx"| D["Решение зависимостей"]
    D --> P["dpkg: распаковка и настройка"]
    P --> F["Файлы в системе и запись о владельце"]
```

## Сценарий: поставить веб-сервер и разобраться, что он принёс

Нужно установить nginx для магазина. Сначала симуляция показывает план: `nginx` тянет за собой пакет `nginx-common`. После установки выясняется, какому пакету принадлежат бинарный файл и конфигурация, затем сравнивается `remove` с `purge` (контейнер Ubuntu 26.04 под root):

```bash
apt-get update -qq >/dev/null 2>&1
echo "--- dry run: what would nginx pull in?"
apt-get install -s nginx | grep '^Inst' | cut -d' ' -f1-3
echo "--- dependencies of nginx"
apt-cache depends nginx | head -7
echo "--- install and inspect"
apt-get install -y -qq nginx >/dev/null 2>&1; echo "install exit=$?"
nginx -v 2>&1
dpkg -S /usr/sbin/nginx
dpkg -S /etc/nginx/nginx.conf
dpkg -l nginx nginx-common | tail -2 | cut -c1-40
echo "--- remove keeps the configuration"
apt-get remove -y -qq nginx nginx-common >/dev/null 2>&1
dpkg -l nginx nginx-common | tail -2 | cut -c1-40
ls /etc/nginx/nginx.conf
echo "--- purge deletes it"
apt-get purge -y -qq nginx nginx-common >/dev/null 2>&1
dpkg -l nginx nginx-common 2>&1 | tail -2 | cut -c1-40
ls /etc/nginx/nginx.conf 2>&1
```

```text
--- dry run: what would nginx pull in?
Inst nginx-common (1.28.3-2ubuntu1.16
Inst nginx (1.28.3-2ubuntu1.16
--- dependencies of nginx
nginx
  Depends: libc6
  Depends: libcrypt1
  Depends: libpcre2-8-0
  Depends: libssl3t64
  Depends: zlib1g
  Depends: nginx-common
--- install and inspect
install exit=0
nginx version: nginx/1.28.3 (Ubuntu)
nginx: /usr/sbin/nginx
nginx-common: /etc/nginx/nginx.conf
ii  nginx          1.28.3-2ubuntu1.16 am
ii  nginx-common   1.28.3-2ubuntu1.16 al
--- remove keeps the configuration
un  nginx          <none>             <n
rc  nginx-common   1.28.3-2ubuntu1.16 al
/etc/nginx/nginx.conf
--- purge deletes it
dpkg-query: no packages found matching n
dpkg-query: no packages found matching n
ls: cannot access '/etc/nginx/nginx.conf': No such file or directory
```

### Разбор

- Опция `-s` не устанавливает ничего: строки `Inst` — план. Менеджер заранее знает, что для `nginx` нужен `nginx-common`, и ставит сначала его. Остальные зависимости (`libc6`, `libssl3t64` и другие) в этом контейнере уже есть, поэтому в план не попали.
- `apt-cache depends` показывает прямые зависимости: библиотеки и `nginx-common`. Пакет не работает без них, и менеджер не позволит их удалить, пока нужен `nginx`.
- `dpkg -S` отвечает на вопрос «чей это файл»: бинарный файл принадлежит пакету `nginx`, а `/etc/nginx/nginx.conf` — пакету `nginx-common`. Поэтому при поломке конфигурации искать нужно в пакете с общими файлами.
- Статус `ii` значит «установлен как задумано». После `remove` у `nginx-common` статус `rc`: пакет удалён, а конфигурация осталась (`ls` находит `nginx.conf`), потому что правки администратора не стирают без разрешения. У `nginx` статус `un` (не установлен): конфигурационных файлов у него нет.
- `purge` удаляет вместе с конфигурацией: файла больше нет, а `dpkg` не знает пакетов. Для чистого повторного эксперимента нужен `purge`, а для обновления без потери настроек — обычный `remove`.
- Замечание: в `dpkg -S /bin/ls` ничего не найдётся, потому что `/bin` — ссылка на `/usr/bin`, а в базе записан реальный путь ([файловая система](../02-filesystem/basics.ru.md)).

## Откуда берутся пакеты

Список источников задаётся в каталоге `/etc/apt/sources.list.d/`. В Ubuntu 26.04 это файл `ubuntu.sources`, в котором каждый блок описывает один репозиторий:

```text
Types: deb
URIs: http://archive.ubuntu.com/ubuntu/
Suites: resolute resolute-updates resolute-backports
Components: main universe restricted multiverse
```

Поле `URIs` указывает сервер, `Suites` — выпуск дистрибутива (`resolute` — кодовое имя 26.04) и его потоки обновлений (`-updates`, `-security`), `Components` — разделы: `main` содержит пакеты, поддерживаемые разработчиками дистрибутива, `universe` — поддерживаемые сообществом. Команда `apt update` читает эти блоки и сохраняет индексы в `/var/lib/apt/lists`. Пакет, которого нет в индексе, `apt` не найдёт: отсюда частая ошибка `Unable to locate package` на свежей системе, где `apt update` ещё не выполнялся. Подписи репозиториев проверяются ключами, поэтому сторонний репозиторий подключают вместе с его ключом, а не отключают проверку.

## Обновление системы

Обновление выполняется в два шага: `apt update` обновляет индекс, `apt upgrade` ставит более новые версии уже установленных пакетов. Команда `upgrade` не удаляет пакеты и не ставит новые зависимости, а `full-upgrade` может это делать, если новая версия требует изменения набора пакетов. Обновления безопасности выходят постоянно, поэтому на сервере регулярно запускают `update` и `upgrade` либо включают автоматические обновления. Перед обновлением рабочего сервера полезно выполнить симуляцию `apt-get upgrade -s`: она покажет, какие пакеты и службы будут затронуты, а после обновления службы, использующие обновлённые библиотеки, нужно перезапустить.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| установить типичную программу | пакет из репозитория (`apt`, `dnf`) | зависимости и обновления безопасности |
| проверить, что произойдёт | `apt-get install -s` | симуляция без изменений |
| узнать владельца файла | `dpkg -S`, `rpm -qf` | журнал пакетной базы |
| убрать программу и настройки | `apt purge` | `remove` оставляет конфигурацию |
| нужна свежая версия, которой нет в репозитории | репозиторий разработчика или снимок (snap) | пакет дистрибутива устарел |
| одна программа для одного проекта | менеджер пакетов языка (`pip`, `npm`) или контейнер | не засоряет систему |
| воспроизводимая среда | образ контейнера | пакеты зафиксированы в образе |

Сравнение: на Windows программы ставят установщиками, и каждый приносит свои копии библиотек, а обновлять приходится по отдельности (`winget` и `choco` приближают эту схему к Linux). В Linux общие библиотеки разделяются, и менеджер пакетов обновляет всю систему одной командой. Цена — привязка к версиям дистрибутива: свежую версию программы приходится брать не из репозитория. В контейнерах пакеты фиксируются на этапе сборки образа ([Docker](../../../docker/overview.ru.md)).

## Попробуйте сами

1. Выполните `apt-get install -s nginx` на чистой системе. Изменится ли что-нибудь в системе?
2. Выполните `dpkg -S /etc/hostname` и `dpkg -S /bin/ls`. Почему обе команды ничего не находят?
3. Какой код завершения у `apt-get install nosuchpkg`?

<details>
<summary>Ответы</summary>

1. Нет: `-s` («симуляция») печатает строки `Inst`, то есть план установки, и ничего не меняет. Так проверяют, что потянет за собой пакет, до самой установки.
2. `dpkg-query: no path found matching pattern /etc/hostname`: файл создан не пакетом. То же для `/bin/ls`: `/bin` — ссылка на `/usr/bin`, и принадлежность ищут по реальному пути `/usr/bin/ls`.
3. `100`: `apt-get` завершается этим кодом при ошибке `E: Unable to locate package`; в скриптах его проверяют, как любой код возврата.

</details>

## Типичные ошибки новичков

- ❌ `apt-get install` без предшествующего `update` → ✅ сначала `apt-get update`.
- ❌ Ставить пакеты с `sudo pip`/`curl | bash` вместо менеджера → ✅ менеджер, а для остального — виртуальные окружения и контейнеры.
- ❌ Смешивать репозитории разных релизов → ✅ держаться одного.
- ❌ Забыть `-y` в скрипте и зависнуть на вопросе → ✅ `-y`.

## Итоги

- Пакетный менеджер ставит программу вместе с зависимостями из репозиториев и ведёт учёт файлов: `apt update` обновляет индекс, `apt install` ставит, `dpkg -S` и `dpkg -L` отвечают, чьи файлы и какие.
- Симуляция `-s` показывает план без изменений.
- `remove` оставляет конфигурацию (статус `rc`), `purge` её удаляет.
- Семейство Red Hat (`dnf`, `rpm`) делает то же с другими командами.
- Для проектных зависимостей лучше менеджеры пакетов языков и контейнеры, чем системные пакеты.

**Дальше:** пакеты создают в системе файлы, службы и пользователей. [Модуль 08](../08-users-and-groups/basics.ru.md) объясняет учётные записи, группы и `sudo`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Файловая система](../02-filesystem/basics.ru.md)

## Источники

- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [rpm(8) — man7](https://man7.org/linux/man-pages/man8/rpm.8.html)
