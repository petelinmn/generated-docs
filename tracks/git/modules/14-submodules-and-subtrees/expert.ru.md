---
title: "Подмодули и subtree: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Подмодули и subtree: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Подмодуль состоит из трёх частей:

1. запись в дереве родителя с режимом `160000` и хешем коммита из другого репозитория (gitlink): Git не ищет такой объект в базе родителя;
2. секция в `.gitmodules` (`path`, `url`, при желании `branch`), которая коммитится;
3. локальная конфигурация `.git/config` (`submodule.<имя>.url`), создаваемая командой `init`, и репозиторий подмодуля в `.git/modules/<имя>`; в папке подмодуля лежит файл `.git` со ссылкой `gitdir: …`.

Поэтому `git submodule sync` нужен, если URL в `.gitmodules` изменился: он копирует его в `.git/config`.

Subtree не имеет специальных объектов: `subtree add` создаёт обычные коммиты (при `--squash` — один сжатый коммит и merge-коммит `Merge commit … as 'lib'`) и добавляет в сообщения служебные строки `git-subtree-dir` и `git-subtree-split`, по которым последующие команды находят точку синхронизации.

## Справочник

### Подмодули

| Команда | Действие |
|---|---|
| `submodule add [-b ветка] URL путь` | добавить |
| `submodule init` | скопировать URL из `.gitmodules` в `.git/config` |
| `submodule update [--init] [--recursive]` | привести к записанному коммиту |
| `submodule update --remote` | перейти на вершину отслеживаемой ветки |
| `submodule status` | состояние (`-` не инициализирован, `+` другой коммит, `U` конфликт) |
| `submodule foreach` | выполнить команду в каждом |
| `submodule sync` | обновить URL из `.gitmodules` |
| `submodule deinit` | снять регистрацию |
| `clone --recurse-submodules` | клонировать вместе с ними |

### Настройки

| Настройка | Значение |
|---|---|
| `submodule.recurse` | применять `checkout`, `pull` и др. и к подмодулям |
| `push.recurseSubmodules` | `check`, `on-demand`, `only`, `no` |
| `diff.submodule` | `log` или `diff` для вывода |
| `submodule.<имя>.branch` | отслеживаемая ветка для `--remote` |
| `protocol.file.allow` | разрешить транспорт `file` |

## Подвохи

### Транспорт `file` запрещён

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

С Git 2.38.1 локальные пути как URL подмодуля блокируются защитой от атаки через вредоносный репозиторий. Включайте разрешение только для доверенного источника.

### Пустая папка после клонирования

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

`-` в начале строки `status` означает «не инициализирован».

### Потеря коммитов в detached HEAD

```console
$ git -C vendor/lib branch --show-current           # prints an empty line: HEAD is detached
$ git -C vendor/lib rev-parse --short HEAD
5e84943
$ git -C vendor/lib checkout -q --detach && git -C vendor/lib commit -q --allow-empty -m "detached work"
$ git submodule update -f
Submodule path 'vendor/lib': checked out '630c0c0087cc1a6c8447deea19207a2f0a345a4d'
$ git -C vendor/lib reflog | head -3               # the work survives only in the reflog
630c0c0 HEAD@{0}: checkout: moving from fc15fefdf5b31b354610887f0ca792983a1703ba to 630c0c0087cc1a6c8447deea19207a2f0a345a4d
fc15fef HEAD@{1}: commit: detached work
ef61983 HEAD@{2}: checkout: moving from main to HEAD
```

Коммит «detached work» остался только в reflog и будет удалён сборкой мусора.

### Родитель ссылается на неопубликованный коммит

```console
$ git submodule foreach 'echo "$name $sha1 $(git log -1 --format=%s)"'
Entering 'vendor/lib'
vendor/lib 630c0c0087cc1a6c8447deea19207a2f0a345a4d lib v1
$ echo x >> vendor/lib/lib.txt && git status --short
 m vendor/lib
$ git -C vendor/lib commit -q --allow-empty -m "local"   # a commit inside the submodule
$ git status --short
 M vendor/lib
$ git submodule status
+ef6198378c657b3b2bcf7f3b9f39467603c248a9 vendor/lib (heads/main)
$ git config push.recurseSubmodules check          # refuse to push if the submodule commit is unpublished
$ git config push.recurseSubmodules
check
```

Если подмодуль имеет локальный коммит `ef61983`, а родитель закоммитил указатель на него, у коллег `submodule update` завершится ошибкой: такого коммита на сервере нет. Включите `push.recurseSubmodules=check`.

### Остатки после удаления

```console
$ git submodule deinit -f vendor/lib
Cleared directory 'vendor/lib'
Submodule 'vendor/lib' (/tmp/lib) unregistered for path 'vendor/lib'
$ git rm -q -f vendor/lib
$ ls .git/modules                                  # the module's repository is still here
vendor
$ rm -rf .git/modules/vendor/lib                   # remove it by hand for a clean state
```

`deinit` и `rm` не удаляют `.git/modules/…`; повторное добавление с тем же путём может подхватить старое состояние.

### Subtree и история

```console
$ git subtree add --prefix=lib /tmp/lib main --squash | tail -1
Added dir 'lib'
$ ls lib
lib.txt
$ git log --oneline
482737f Merge commit 'b5e17a679c963ef491bdbd2709aa8c54e48c5d46' as 'lib'
762deff mono
b5e17a6 Squashed 'lib/' content from commit 5e84943
$ git subtree pull --prefix=lib /tmp/lib main --squash | tail -1   # after "lib v3" appeared upstream
 1 file changed, 1 insertion(+), 1 deletion(-)
$ cat lib/lib.txt
v3
```

С `--squash` в истории остаётся один коммит «Squashed … content» и merge-коммит. Вернуть правки в исходный репозиторий можно через `subtree push`, но при смешении `--squash` и без него история запутывается.

## Компромиссы и альтернативы

| Способ | Плюс | Минус |
|---|---|---|
| Подмодуль | точный коммит, чёткая граница | лишние команды, detached HEAD |
| Subtree | клонируется как обычный | смешивает историю, обратная отправка сложнее |
| Менеджер пакетов | версии, кэш, привычно | нужен реестр или пакет |
| Монорепозиторий | атомарные изменения | масштабирование (см. модуль 13) |
| Копия файлов (vendoring) | просто | нет связи с источником |

## Вопросы с собеседований

**1. Что хранит родительский репозиторий о подмодуле?**

<details><summary>Ответ</summary>

В дереве — запись с режимом `160000` и хешем коммита подмодуля, в `.gitmodules` — путь и URL.

</details>

**2. Почему после `git clone` папка подмодуля пуста?**

<details><summary>Ответ</summary>

Подмодуль не инициализирован. Нужны `git submodule update --init` или `clone --recurse-submodules`.

</details>

**3. Что значит `+` перед хешем в `submodule status`?**

<details><summary>Ответ</summary>

Подмодуль находится на другом коммите, чем записано в родителе.

</details>

**4. Почему коммиты в подмодуле можно потерять?**

<details><summary>Ответ</summary>

`submodule update` оставляет detached HEAD; коммиты без ветки удерживает только reflog.

</details>

**5. Как обновить подмодуль до вершины ветки?**

<details><summary>Ответ</summary>

`git submodule update --remote`, затем закоммитить новый указатель в родителе.

</details>

**6. Чем subtree отличается от подмодуля для пользователя репозитория?**

<details><summary>Ответ</summary>

Subtree клонируется как обычный репозиторий без дополнительных шагов; подмодуль требует инициализации.

</details>

**7. Для чего `--squash` в `subtree add`?**

<details><summary>Ответ</summary>

Сворачивает историю библиотеки в один коммит, чтобы не загрязнять свою.

</details>

**8. Зачем `git submodule sync`?**

<details><summary>Ответ</summary>

Когда URL в `.gitmodules` изменился, `sync` переносит его в `.git/config` и в конфигурацию подмодуля.

</details>

**9. Подвох: родитель закоммитил указатель на локальный коммит подмодуля. Что увидят коллеги?**

<details><summary>Ответ</summary>

Ошибку при `submodule update`: такого коммита на сервере нет. Предотвращает `push.recurseSubmodules=check`.

</details>

**10. Почему `git submodule add /локальный/путь` может завершиться ошибкой?**

<details><summary>Ответ</summary>

С Git 2.38.1 транспорт `file` запрещён по умолчанию (`protocol.file.allow`).

</details>

**11. Как полностью удалить подмодуль?**

<details><summary>Ответ</summary>

`git submodule deinit -f путь`, `git rm -f путь`, затем при необходимости удалить `.git/modules/путь`.

</details>

**12. Когда подмодуль — плохой выбор?**

<details><summary>Ответ</summary>

Когда зависимость часто меняется вместе с проектом (лучше монорепозиторий) или есть готовый пакет.

</details>

## Шпаргалка

```bash
git submodule add URL путь
git clone --recurse-submodules URL
git submodule update --init --recursive
git submodule update --remote
git submodule foreach 'git status -s'
git submodule status
git config push.recurseSubmodules check
git submodule deinit -f путь && git rm -f путь
git subtree add --prefix=lib URL main --squash
git subtree pull --prefix=lib URL main --squash
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Удалённые репозитории](../03-remotes/expert.ru.md)

## Источники

- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [git-config](https://git-scm.com/docs/git-config)
- [git-config: protocol.allow](https://git-scm.com/docs/git-config)
- [git-subtree](https://github.com/git/git/blob/master/contrib/subtree/git-subtree.adoc)
