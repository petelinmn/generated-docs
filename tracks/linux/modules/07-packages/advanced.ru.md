---
title: "Пакеты: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-28
---

# Пакеты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## remove и purge

```console
$ apt-get install -y nano 2>&1 | grep -E "newly installed"; ls /etc/nanorc
0 upgraded, 1 newly installed, 0 to remove and 14 not upgraded.
/etc/nanorc
$ apt-get remove -y nano 2>&1 | grep -E "^Removing"; dpkg -l nano | tail -1 | cut -c1-40; ls /etc/nanorc
Removing nano (8.7.1-1ubuntu0.1) ...
rc  nano           8.7.1-1ubuntu0.1 amd6
/etc/nanorc
$ apt-get purge -y nano 2>&1 | grep -E "^(Removing|Purging)"; dpkg -l nano 2>&1 | tail -1; ls /etc/nanorc 2>&1
Purging configuration files for nano (8.7.1-1ubuntu0.1) ...
dpkg-query: no packages found matching nano
ls: cannot access '/etc/nanorc': No such file or directory
```

После `remove` остаётся конфигурация (`/etc/nanorc`) и состояние `rc` (удалён, конфигурация на месте). `purge` удаляет и её. У пакета без конфигурационных файлов (как `tree`) разницы нет.

## Моделирование и зависимости

```console
$ apt-get -s install jq | grep -E "^Inst" | head -3
Inst libonig5 (6.9.10-1build1 Ubuntu:26.04/resolute [amd64])
Inst libjq1 (1.8.1-4ubuntu2.1 Ubuntu:26.04/resolute-updates, Ubuntu:26.04/resolute-security [amd64])
Inst jq (1.8.1-4ubuntu2.1 Ubuntu:26.04/resolute-updates, Ubuntu:26.04/resolute-security [amd64])
$ apt-cache depends tree | head -4
tree
  Depends: libc6
$ apt-cache rdepends --installed libc6 | head -3
libc6
Reverse Depends:
  util-linux
$ apt-get install -y --no-install-recommends curl 2>&1 | grep -E "newly installed"
0 upgraded, 24 newly installed, 0 to remove and 14 not upgraded.
```

- `-s` (или `--dry-run`) показывает, что будет установлено, ничего не меняя: `jq` тянет `libjq1` и `libonig5`.
- `depends` и `rdepends` — прямые и обратные зависимости.
- `--no-install-recommends` пропускает рекомендуемые пакеты — так делают образы поменьше. Числа в выводе зависят от того, что уже установлено.

## Фиксация, переустановка, версии

```console
$ apt-mark hold tree; apt-mark showhold; apt-mark unhold tree
tree set on hold.
tree
Canceled hold on tree.
$ apt-get install -y --reinstall tree 2>&1 | grep -E "reinstalled|Unpacking"
0 upgraded, 0 newly installed, 1 reinstalled, 0 to remove and 14 not upgraded.
Unpacking tree (2.3.1-1) over (2.3.1-1) ...
$ apt-get install -y tree=0.0 2>&1 | tail -1
E: Version '0.0' for 'tree' was not found
```

- `apt-mark hold` запрещает обновлять пакет.
- `install пакет=версия` ставит конкретную версию; список — в `apt-cache policy`.
- `--reinstall` ставит ту же версию заново — чинит повреждённые файлы.

## Репозитории и скачивание

```console
$ ls /etc/apt/sources.list.d/
ubuntu.sources
$ apt-get download tree 2>&1 | tail -1; ls tree*.deb; dpkg-deb -I tree*.deb | grep -E "Package|Version|Depends"
W: Download is performed unsandboxed as root as file '//tree_2.3.1-1_amd64.deb' couldn't be accessed by user '_apt'. - pkgAcquire::Run (13: Permission denied)
tree_2.3.1-1_amd64.deb
 Package: tree
 Version: 2.3.1-1
 Depends: libc6 (>= 2.38)
$ apt-get install -y apt-file >/dev/null 2>&1; apt-file update >/dev/null 2>&1; apt-file search bin/jq | head -2
jq: /usr/bin/jq
jqp: /usr/bin/jqp
```

- Источники лежат в `/etc/apt/sources.list.d/` (в Ubuntu 26.04 — файл `ubuntu.sources` в формате deb822).
- `apt-get download` скачивает `.deb`, не устанавливая. Предупреждение про `_apt` появляется, когда скачиваешь в каталог, недоступный пользователю `_apt`.
- `apt-file search` ищет, какой пакет содержит файл, даже не установленный (`dpkg -S` ищет только среди установленных).

## История в dnf

```console
$ dnf -q history list | head -4
ID Command line                            Date and time       Action(s) Altered
 3 dnf -q install -y tree                  2026-12-03 17:03:38                 1
 2 dnf5 --config /kiwi_dnf5.config -y --di 2026-11-01 06:47:42                 1
 1 dnf5 --config /builddir/result/image/bu 2026-11-01 06:47:33               149
$ dnf -q install -y nosuchpkg 2>&1 | tail -2; echo "exit=${PIPESTATUS[0]}"
You can try to add to command line:
  --skip-unavailable to skip unavailable packages
exit=1
```

`dnf history` — журнал транзакций; в dnf5 есть и откат транзакций (`dnf history undo`).

## Лучшие практики

- В скриптах и Dockerfile — `apt-get`, `-y`, `--no-install-recommends`, `update` и `install` в одной команде.
- Перед установкой смотрите `apt-cache policy` и `apt-get -s install`.
- Для безопасности: только подписанные репозитории, обновления безопасности ставьте регулярно.
- Чистите кэш в образах (`apt-get clean`, удаление `/var/lib/apt/lists`) — см. [Docker: оптимизацию образов](../../../docker/modules/08-image-optimization-and-security/overview.ru.md).

## Частые ошибки

- ❌ `remove` и ожидание, что конфигурация исчезла → ✅ `purge`.
- ❌ Устанавливать из PPA и сторонних репозиториев без проверки → ✅ понимать, кому доверяете.
- ❌ Обновлять «всё» на проде без окна → ✅ `apt-get -s upgrade`, затем план.
- ❌ Править файлы пакета вручную → ✅ конфигурация в `/etc`, остальное — через пакет.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [apt-mark(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-mark.8.html)
- [sources.list(5) / deb822 — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man5/sources.list.5.html)
- [apt-file(1) — Debian manpages](https://manpages.debian.org/apt-file)
- [DNF5: history command](https://dnf5.readthedocs.io/en/latest/dnf5.8.html)
