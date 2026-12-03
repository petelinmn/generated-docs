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
updated: 2026-12-03
---

# Пакеты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [файловую систему](../02-filesystem/basics.ru.md). Вывод получен в контейнерах `ubuntu:26.04` (apt 3.2.1) и `fedora:latest` (Fedora 45, dnf5 5.4.6.0, rpm). Под root; `apt-get update` выполнен заранее.

> ⚠️ Установка и удаление пакетов меняют систему. Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash` (или `fedora:latest`).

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

## Типичные ошибки новичков

- ❌ `apt-get install` без предшествующего `update` → ✅ сначала `apt-get update`.
- ❌ Ставить пакеты с `sudo pip`/`curl | bash` вместо менеджера → ✅ менеджер, а для остального — виртуальные окружения и контейнеры.
- ❌ Смешивать репозитории разных релизов → ✅ держаться одного.
- ❌ Забыть `-y` в скрипте и зависнуть на вопросе → ✅ `-y`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Файловая система](../02-filesystem/basics.ru.md)

## Источники

- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [rpm(8) — man7](https://man7.org/linux/man-pages/man8/rpm.8.html)
