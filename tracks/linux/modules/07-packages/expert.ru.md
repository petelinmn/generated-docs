---
title: "Пакеты: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Пакеты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Ubuntu 26.04 (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0).

## Справочник

### apt и dpkg

| Команда | Что делает |
|---|---|
| `apt-get update` | обновить индексы |
| `apt-get install [-y] [--no-install-recommends] пакет[=версия]` | установить |
| `apt-get install --reinstall` | переустановить |
| `apt-get remove`, `purge`, `autoremove` | удалить; удалить с конфигурацией; убрать ненужные зависимости |
| `apt-get upgrade`, `dist-upgrade`/`full-upgrade` | обновить; обновить с изменением набора пакетов |
| `apt-get -s …` | смоделировать |
| `apt-get download`, `apt-get clean` | скачать `.deb`; очистить кэш |
| `apt-cache policy`, `show`, `search`, `depends`, `rdepends` | запросы к индексу |
| `apt-mark hold`, `unhold`, `showhold`, `showmanual`, `auto` | пометки |
| `apt-file search` | поиск файла по пакетам |
| `dpkg -i`, `-r`, `-P` | установить `.deb`, удалить, удалить с конфигурацией (без зависимостей) |
| `dpkg -l`, `-s`, `-L`, `-S` | список, статус, файлы, владелец |
| `dpkg-deb -I`, `-c` | метаданные и содержимое `.deb` |

### dnf и rpm

| Команда | Что делает |
|---|---|
| `dnf install`, `remove`, `upgrade` | установка, удаление, обновление |
| `dnf info`, `search`, `repoquery` | запросы |
| `dnf history` | журнал транзакций |
| `dnf repolist` | список репозиториев |
| `rpm -q`, `-ql`, `-qf`, `-qi` | версия, файлы, владелец, сведения |
| `rpm -ivh`, `-e` | установить `.rpm`, удалить (без зависимостей) |

### Файлы и каталоги

| Путь | Назначение |
|---|---|
| `/etc/apt/sources.list.d/*.sources` | источники в формате deb822 |
| `/etc/apt/apt.conf.d/` | настройки apt |
| `/var/lib/dpkg/info/` | списки файлов и скрипты установленных пакетов |
| `/var/log/dpkg.log` | журнал установок |
| `/var/cache/apt/archives/` | кэш `.deb` |
| `/etc/yum.repos.d/` | репозитории Red Hat-семейства |

## Внутреннее устройство

- **`.deb`** — архив `ar` с `control` (метаданные) и `data` (файлы); скрипты `preinst`, `postinst`, `prerm`, `postrm` выполняются при установке и удалении.
- **База dpkg** — `/var/lib/dpkg/`: статус каждого пакета и списки файлов (`info/*.list`).
- **Разрешение зависимостей** — задача apt/dnf: они читают метаданные индекса, строят план и вызывают `dpkg`/`rpm` для установки.
- **Подпись:** индексы репозитория подписаны ключом; клиент проверяет подпись до загрузки.
- **Состояния пакета в dpkg:** желаемое + фактическое (`ii` установлен, `rc` удалён с конфигурацией, `un` не установлен).

## Подвохи

### `update` и `install` в разных слоях Dockerfile

Слой с `RUN apt-get update` кэшируется; позже `RUN apt-get install …` берёт устаревший индекс и может не найти пакет. Пишите `RUN apt-get update && apt-get install -y …` одной командой (см. [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md)).

### `apt` в скриптах

```console
$ apt install -y tree 2>&1 | head -2

WARNING: apt does not have a stable CLI interface. Use with caution in scripts.
```

### Предупреждение про `_apt`

```console
W: Download is performed unsandboxed as root as file '//tree_2.3.1-1_amd64.deb' couldn't be accessed by user '_apt'. - pkgAcquire::Run (13: Permission denied)
```

Безвредно: apt скачивает без песочницы, потому что пользователь `_apt` не может писать в текущий каталог. Скачивайте в `/tmp` или каталог с нужными правами.

### Число зависимостей зависит от системы

`--no-install-recommends` дал 24 новых пакета для `curl` в этом образе. В другой системе цифры будут другими: считается только то, чего ещё нет.

### `dpkg -i` не решает зависимости

`dpkg -i пакет.deb` ставит файл как есть; если зависимостей нет, установка остановится на полпути. Используйте `apt-get install ./пакет.deb`, чтобы apt подтянул зависимости.

### `remove` не чистит конфигурацию

См. состояние `rc` в [продвинутой теории](advanced.ru.md#remove-и-purge): конфигурация остаётся, пока не выполнен `purge`.

## Компромиссы и альтернативы

- **Пакетный менеджер или контейнер:** контейнер изолирует и фиксирует версии, менеджер проще для хоста.
- **Репозиторий дистрибутива или сторонний:** дистрибутив стабильнее и безопаснее, сторонний — новее.
- **`apt` или Nix/Homebrew/snap/flatpak:** альтернативные системы дают свежие версии и изоляцию ценой сложности.
- **`upgrade` или `dist-upgrade`:** второй может добавлять и удалять пакеты — читайте план.

## Вопросы с собеседований

<details><summary>1. Зачем `apt-get update` перед `install`?</summary>

`update` обновляет локальный индекс пакетов; без него можно получить «Unable to locate package» или устаревшую версию.

→ [Основы](basics.ru.md#индекс-и-поиск)

</details>

<details><summary>2. Чем `apt` отличается от `apt-get`?</summary>

`apt` — удобный интерфейс для людей (прогресс, цвет), у него нет стабильного формата; для скриптов — `apt-get`, о чём `apt` предупреждает.

→ [Основы](basics.ru.md#установка-и-удаление)

</details>

<details><summary>3. Как узнать, какому пакету принадлежит файл?</summary>

`dpkg -S путь` (Debian) или `rpm -qf путь` (Red Hat); для неустановленных — `apt-file search`.

→ [Основы](basics.ru.md#чьи-это-файлы)

</details>

<details><summary>4. Что означает `ii` в `dpkg -l`?</summary>

Желаемое состояние — установлен, фактическое — установлен.

→ [Основы](basics.ru.md#чьи-это-файлы)

</details>

<details><summary>5. Чем `remove` отличается от `purge`?</summary>

`remove` оставляет конфигурацию (состояние `rc`), `purge` удаляет и её.

→ [Продвинутый](advanced.ru.md#remove-и-purge)

</details>

<details><summary>6. Что делает `apt-get -s install`?</summary>

Моделирует установку и печатает строки `Inst`, ничего не меняя.

→ [Продвинутый](advanced.ru.md#моделирование-и-зависимости)

</details>

<details><summary>7. Зачем `--no-install-recommends`?</summary>

Не ставит рекомендуемые пакеты — образ или система меньше.

→ [Продвинутый](advanced.ru.md#моделирование-и-зависимости)

</details>

<details><summary>8. Как запретить обновление пакета?</summary>

`apt-mark hold пакет`; снять — `apt-mark unhold`.

→ [Продвинутый](advanced.ru.md#фиксация-переустановка-версии)

</details>

<details><summary>9. Как поставить конкретную версию?</summary>

`apt-get install пакет=версия`; версии видны в `apt-cache policy`.

→ [Продвинутый](advanced.ru.md#фиксация-переустановка-версии)

</details>

<details><summary>10. Что вернёт `apt-get install` для несуществующего пакета?</summary>

`E: Unable to locate package`, код выхода 100.

→ [Основы](basics.ru.md#установка-и-удаление)

</details>

<details><summary>11. Как найти, какой пакет содержит `/usr/bin/jq`, если он не установлен?</summary>

`apt-file search bin/jq` после `apt-file update`.

→ [Продвинутый](advanced.ru.md#репозитории-и-скачивание)

</details>

<details><summary>12. Как откатить транзакцию в dnf?</summary>

`dnf history` показывает транзакции; в dnf5 есть `dnf history undo`.

→ [Продвинутый](advanced.ru.md#история-в-dnf)

</details>

<details><summary>13. Почему в Dockerfile `update` и `install` пишут одной командой?</summary>

Иначе слой с `update` кэшируется, а `install` берёт устаревший индекс.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Что такое зависимость и конфликт пакетов?</summary>

Зависимость — что нужно для работы (`Depends`), конфликт — что нельзя ставить одновременно; `apt` их разрешает, `dpkg -i` — нет.

→ [Экспертный](expert.ru.md#справочник)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Контейнеры: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/expert.ru.md), [Docker: безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md)

## Источники

- [Debian Policy Manual: binary packages](https://www.debian.org/doc/debian-policy/ch-binary.html)
- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [RPM documentation](https://rpm.org/documentation.html)
