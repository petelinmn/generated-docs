---
title: "Подмодули и subtree: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Подмодули и subtree: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Проекты редко пишутся с нуля: внутри лежат чужие библиотеки, общие компоненты, шаблоны. Копировать их вручную нельзя — теряются история и возможность обновляться. В [модуле 13](../13-large-repositories/basics.ru.md) репозиторий был большим; здесь — составным. К концу модуля читатель умеет:

- подключать репозиторий как подмодуль и клонировать проект с подмодулями;
- обновлять подмодуль и фиксировать новую версию в родителе;
- подключать код через `git subtree`;
- выбирать между подмодулем и subtree.

## Модель: ссылка или копия

Есть два способа включить чужой код в свой репозиторий. **Подмодуль (submodule)** — **ссылка**: родительский репозиторий хранит адрес чужого репозитория (файл `.gitmodules`) и **хеш коммита** (особая запись типа gitlink, режим `160000`). Сами файлы живут в отдельном репозитории внутри папки. **Subtree** — **копия**: файлы библиотеки становятся обычными файлами вашего репозитория; Git помнит, откуда они взяты, и умеет подтягивать обновления. Аналогия: подмодуль — закладка «см. том 3, страница 40», subtree — ксерокопия страниц в вашей папке.

```mermaid
flowchart LR
  P["parent repo"] -->|"gitlink: URL + commit hash"| S["submodule (separate repo)"]
  P2["parent repo"] -->|"files copied under vendor/lib"| T["subtree (part of the parent's history)"]
```

## Добавить подмодуль

```console
$ git submodule add /tmp/lib vendor/lib
Cloning into '/tmp/app/vendor/lib'...
fatal: transport 'file' not allowed
fatal: clone of '/tmp/lib' into submodule path '/tmp/app/vendor/lib' failed
$ git -c protocol.file.allow=always submodule add -q /tmp/lib vendor/lib   # a local path needs an explicit allow
$ git commit -qm "add lib"
$ cat .gitmodules
[submodule "vendor/lib"]
	path = vendor/lib
	url = /tmp/lib
$ git submodule status
 630c0c0087cc1a6c8447deea19207a2f0a345a4d vendor/lib (heads/main)
$ git ls-tree HEAD
100644 blob 3ad7f743a14c15e949e06d79495ec884d985dfe4	.gitmodules
100644 blob b80f0bd60822d4fa4893de455958ef32f6c521bf	app.txt
040000 tree 6eaa26b4e4f0407e189d675818b5999955deba3d	vendor
```

- `submodule add URL путь` клонирует репозиторий в `vendor/lib`, создаёт `.gitmodules` и записывает в индекс указатель на коммит.
- Начиная с Git 2.38.1 транспорт `file` для подмодулей запрещён по умолчанию из соображений безопасности; для локального пути в тестах его включают явно (`-c protocol.file.allow=always`). Для обычных адресов (`https://`, `ssh`) это не нужно.
- В дереве коммита `vendor/lib` — это не tree, а gitlink (режим `160000`, подробнее в [11 · Внутреннее устройство](../11-internals/expert.ru.md)).
- Результат нужно закоммитить: `.gitmodules` и указатель — часть вашего коммита.

## Клонировать проект с подмодулями

```console
$ git clone -q app clone && cd clone
$ ls vendor/lib | wc -l                            # an ordinary clone leaves the folder empty
0
$ git submodule status
-5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib
$ git submodule update --init -q
$ ls vendor/lib
lib.txt
$ git clone -q --recurse-submodules app clone2     # or immediately in one command
$ ls clone2/vendor/lib
lib.txt
```

- Обычный `git clone` создаёт пустую папку `vendor/lib`.
- `git submodule update --init` скачивает подмодуль на тот коммит, который записан в родителе.
- `git clone --recurse-submodules` делает всё сразу.

## Обновить подмодуль

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

- После `pull` в подмодуле родитель видит изменение (`M vendor/lib`).
- `git diff --submodule` показывает коммиты, которые появились.
- Новый указатель попадает в репозиторий только после `add` и `commit` в родителе: коллеги получат его вместе с `git pull` и `git submodule update`.

Подтянуть последнюю версию отслеживаемой ветки без захода в папку:

```console
$ git submodule update --remote -q                 # move to the tip of the tracked branch
$ git submodule status
 5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib (heads/main)
```

## Сценарий: тот же `vendor/lib` через subtree

Подмодуль хранит ссылку на чужой репозиторий, а `git subtree` копирует файлы библиотеки в ваш репозиторий (с историей или одним сжатым коммитом). Разница видна сразу: свежий клон работает без дополнительных команд и файла `.gitmodules`. Команда `subtree` входит в поставку Git (в составе contrib; в Git для Windows и в большинстве дистрибутивов она доступна).

```bash
git init -q lib && cd lib
echo "lib v1" > lib.txt && git add . && git commit -qm "lib v1"
cd ..
git init -q app && cd app
echo app > app.txt && git add . && git commit -qm "app"
echo "--- subtree: the library's files are copied into the project (squashed into one commit)"
git subtree add --prefix=vendor/lib ../lib main --squash 2>&1 | tail -1
ls vendor/lib
git log --oneline
echo "--- a fresh clone just works: no extra steps, no .gitmodules"
cd .. && git clone -q app app-clone && ls app-clone/vendor/lib && ls -a app-clone | grep -c gitmodules
echo "--- the library moves on; pull the new version into the subtree"
cd lib && echo "lib v2" > lib.txt && git commit -qam "lib v2" && cd ../app
git subtree pull --prefix=vendor/lib ../lib main --squash -m "Update lib to v2" 2>&1 | tail -1
cat vendor/lib/lib.txt
git log --oneline | head -4
```

```text
--- subtree: the library's files are copied into the project (squashed into one commit)
Added dir 'vendor/lib'
lib.txt
8906505 Merge commit '294c8a01b26dce107431b667e1dabf6c4fe51f59' as 'vendor/lib'
294c8a0 Squashed 'vendor/lib/' content from commit 42831ad
464c0b1 app
--- a fresh clone just works: no extra steps, no .gitmodules
lib.txt
0
--- the library moves on; pull the new version into the subtree
 1 file changed, 1 insertion(+), 1 deletion(-)
lib v2
a6a9f78 Update lib to v2
bb1f884 Squashed 'vendor/lib/' changes from 42831ad..b869f44
8906505 Merge commit '294c8a01b26dce107431b667e1dabf6c4fe51f59' as 'vendor/lib'
294c8a0 Squashed 'vendor/lib/' content from commit 42831ad
```

### Разбор

- `git subtree add --prefix=vendor/lib ../lib main --squash` берёт состояние библиотеки и сжимает её историю в один коммит (`Squashed 'vendor/lib/' content`), затем добавляет коммит слияния. Файлы `vendor/lib` теперь обычные файлы репозитория.
- Свежий клон сразу содержит `vendor/lib/lib.txt`, а `.gitmodules` нет (`0`): у коллег нет шага `submodule update --init`.
- `git subtree pull` приносит новую версию библиотеки: в логе видны сжатый коммит `Squashed 'vendor/lib/' changes from …` и коммит слияния с заданным сообщением.
- Цена: история библиотеки не разделена с исходным репозиторием, а отправить правки обратно сложнее (`git subtree push`); подмодуль, напротив, точно фиксирует версию и остаётся отдельным репозиторием.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| точно зафиксированная версия внешнего репозитория, которую разрабатывают отдельно | подмодуль | копирование файлов |
| обновлять библиотеку редко, а клон должен «просто работать» | subtree | подмодуль (лишние шаги для всех) |
| вы часто правите библиотеку и отправляете правки в её репозиторий | подмодуль | subtree (отправка сложнее) |
| внешняя зависимость пакетного менеджера (npm, NuGet, pip) | пакетный менеджер | подмодуль или subtree |
| один большой репозиторий, из которого часть публикуют отдельно | `git subtree split` | подмодуль |

Сравнение с аналогами: Пакетные менеджеры (npm, pip, NuGet, Cargo) решают ту же задачу лучше для обычных библиотек: версия указывается в манифесте, сборка воспроизводима. Подмодули и subtree нужны, когда пакета нет, нужны исходники в репозитории или код общий для нескольких ваших проектов. Подмодуль требует дисциплины (отдельные `push`, `update --init`), subtree проще для коллег, но раздувает историю. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему после обычного `git clone` папка подмодуля пуста?
2. Что нужно сделать в родителе после `git pull` внутри подмодуля, чтобы коллеги получили новую версию?
3. В каком случае лучше subtree, а не подмодуль?

<details>
<summary>Ответы</summary>

1. Родитель хранит только ссылку (URL и хеш коммита); содержимое подмодуля скачивает `git submodule update --init` или `git clone --recurse-submodules`.
2. `git add vendor/lib` и коммит: новый хеш подмодуля записывается в родителе; коллеги получают его через `git pull` и `git submodule update`.
3. Когда нужно, чтобы клон работал без дополнительных команд, а библиотеку редко меняют: файлы лежат в обычной истории.

</details>

## Ошибки новичка

- ❌ Склонировать проект и удивляться пустой папке → ✅ `--recurse-submodules` или `submodule update --init`.
- ❌ Закоммитить в родителе новый указатель, но не отправить коммит самого подмодуля → ✅ сначала `push` в подмодуле (поможет `push.recurseSubmodules=check`).
- ❌ Редактировать файлы подмодуля как обычные → ✅ это отдельный репозиторий: у него свои `status`, `commit`, `push`.

## Итоги

- Подмодуль — ссылка на чужой репозиторий и хеш коммита (`.gitmodules` + gitlink); файлы лежат в отдельном репозитории.
- Обычный клон оставляет папку подмодуля пустой: нужен `--recurse-submodules` или `submodule update --init`.
- Обновление подмодуля фиксируется коммитом в родителе: `git add vendor/lib && git commit`.
- `git subtree` копирует файлы в репозиторий; клон работает без дополнительных шагов.
- Для обычных библиотек лучше пакетный менеджер.

**Дальше:** как защитить историю и доказать авторство — подписи коммитов и работа с секретами — в [модуле 15](../15-signing-and-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [git-submodule](https://git-scm.com/docs/git-submodule)
- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [gitmodules](https://git-scm.com/docs/gitmodules)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
