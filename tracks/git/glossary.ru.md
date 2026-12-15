---
title: "Словарь терминов: Git"
lang: ru
track: git
kind: track
doc: glossary
slug: git
tags: [git, glossary]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Словарь терминов: Git

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Репозиторий

<!-- match: репозиторий, репозитория, репозитории, репозиториев, репозиторию -->

Каталог проекта вместе с историей всех его версий. [Подробнее](modules/01-basics/basics.ru.md)

## Коммит

<!-- match: коммит, коммита, коммиты, коммитов, коммите, коммитом, commit -->

Снимок всех отслеживаемых файлов с автором, сообщением и ссылкой на родителя. [Подробнее](modules/01-basics/basics.ru.md)

## Индекс

<!-- match: индекс, индекса, индексе, staging area -->

Область, где собирается содержимое будущего коммита. [Подробнее](modules/01-basics/basics.ru.md)

## HEAD

<!-- match: =HEAD -->

Ссылка на то, где вы сейчас: обычно на текущую ветку. [Подробнее](modules/01-basics/expert.ru.md)

## Reflog

<!-- match: reflog -->

Локальный журнал перемещений HEAD и веток; помогает найти «потерянные» коммиты. [Подробнее](modules/01-basics/advanced.ru.md)

## Fast-forward

<!-- match: fast-forward, перемотка, перемотки -->

Передвижение ветки вперёд без коммита слияния. [Подробнее](modules/02-branching-and-merging/basics.ru.md)

## Конфликт слияния

<!-- match: конфликт, конфликта, конфликты, конфликтов, конфликтом -->

Обе стороны изменили одно место, и Git не может выбрать сам. [Подробнее](modules/02-branching-and-merging/advanced.ru.md)

## Remote

<!-- match: ~remote, ~remotes -->

Именованный адрес другой копии репозитория, обычно `origin`. [Подробнее](modules/03-remotes/basics.ru.md)

## Refspec

<!-- match: refspec -->

Правило, какие ссылки откуда и куда копировать при обмене. [Подробнее](modules/03-remotes/expert.ru.md)

## Reset

<!-- match: reset, git reset -->

Команда, которая двигает ветку на другой коммит и, в зависимости от режима (`--soft`, `--mixed`, `--hard`), сбрасывает индекс и рабочий каталог. [Подробнее](modules/04-undoing-changes/basics.ru.md)

## Revert

<!-- match: revert, git revert -->

Команда, которая создаёт новый коммит с обратным изменением, не переписывая историю. [Подробнее](modules/04-undoing-changes/basics.ru.md)

## Blame

<!-- match: blame, git blame -->

Команда, которая для каждой строки файла показывает последний коммит и автора, менявшего её. [Подробнее](modules/05-exploring-history/advanced.ru.md)

## Pickaxe

<!-- match: pickaxe, кирка -->

Поиск коммитов по изменению содержимого: `git log -S` (число вхождений строки) и `-G` (regex по изменённым строкам). [Подробнее](modules/05-exploring-history/advanced.ru.md)

## Rebase

<!-- match: rebase, git rebase -->

Перенос коммитов ветки поверх другой основы: создаются копии с новыми хешами и линейной историей. [Подробнее](modules/06-rebase/basics.ru.md)

## Stash

<!-- match: stash, git stash -->

Стек временно спрятанных незакоммиченных изменений: `git stash` убирает их, `git stash pop` возвращает. [Подробнее](modules/07-stash-and-worktrees/basics.ru.md)

## Worktree

<!-- match: worktree, рабочее дерево -->

Дополнительный рабочий каталог того же репозитория с собственной веткой, `HEAD` и индексом (`git worktree add`). [Подробнее](modules/07-stash-and-worktrees/basics.ru.md)

## Cherry-pick

<!-- match: cherry-pick, git cherry-pick -->

Копирование одного коммита на другую ветку как нового коммита с тем же изменением. [Подробнее](modules/08-workflows/advanced.ru.md)

## Squash

<!-- match: squash, squash-слияние -->

Объединение нескольких коммитов в один: `merge --squash` или `squash` в `rebase -i`. [Подробнее](modules/08-workflows/basics.ru.md)

## Bisect

<!-- match: bisect, git bisect -->

Бинарный поиск по истории: Git делит интервал «хорошо–плохо» пополам и находит первый коммит, внёсший ошибку. [Подробнее](modules/09-recovery-and-bisect/basics.ru.md)

## Dangling object

<!-- match: dangling, недостижимый объект -->

Объект в базе Git, на который не указывает ни одна ссылка; его находит `git fsck --lost-found`. [Подробнее](modules/09-recovery-and-bisect/advanced.ru.md)

## Hook

<!-- match: hook, hooks, хук, хуки -->

Исполняемый скрипт, который Git запускает в определённый момент (`pre-commit`, `commit-msg`, `pre-push`). [Подробнее](modules/10-hooks-and-attributes/basics.ru.md)

## gitattributes

<!-- match: `.gitattributes`, gitattributes -->

Файл правил, задающих, как Git обращается с путями: концы строк, сравнение, слияние, фильтры, архивы. [Подробнее](modules/10-hooks-and-attributes/advanced.ru.md)

## Blob

<!-- match: blob, blobs -->

Объект Git, хранящий содержимое файла без имени. [Подробнее](modules/11-internals/basics.ru.md)

## Packfile

<!-- match: packfile, pack-файл, pack -->

Файл, в котором много объектов упакованы вместе с дельта-сжатием. [Подробнее](modules/11-internals/advanced.ru.md)

## filter-branch

<!-- match: filter-branch -->

Встроенная команда переписывания истории: применяет фильтры ко всем коммитам. Медленная, Git рекомендует filter-repo. [Подробнее](modules/12-rewriting-history/basics.ru.md)

## force-with-lease

<!-- match: force-with-lease -->

Безопасная принудительная отправка: перезаписывает ветку, только если на сервере то, что вы видели в последний раз. [Подробнее](modules/12-rewriting-history/advanced.ru.md)

## Частичный клон

<!-- match: partial clone, частичный клон, promisor -->

Клон без части объектов (например, содержимого файлов); недостающее докачивается по требованию. [Подробнее](modules/13-large-repositories/basics.ru.md)

## sparse-checkout

<!-- match: sparse-checkout -->

Режим, в котором в рабочем каталоге остаются только выбранные папки. [Подробнее](modules/13-large-repositories/basics.ru.md)

## Submodule

<!-- match: submodule, submodules, подмодуль, подмодули, gitlink -->

Репозиторий внутри другого репозитория: родитель хранит только путь, URL и точный коммит. [Подробнее](modules/14-submodules-and-subtrees/basics.ru.md)

## Subtree

<!-- match: subtree, git subtree -->

Способ включить чужой репозиторий в каталог своего как обычные файлы и коммиты, без отдельной ссылки. [Подробнее](modules/14-submodules-and-subtrees/advanced.ru.md)

## Подпись коммита

<!-- match: подпись коммита, подписанный коммит, gpgsig, allowed_signers -->

Криптографическая подпись коммита или тега ключом автора: подтверждает владельца ключа, а не безопасность кода. [Подробнее](modules/15-signing-and-security/basics.ru.md)
