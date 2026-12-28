---
title: "Git для CI/CD: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git для CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/basics.ru.md). Вывод получен в контейнере Ubuntu 26.04 с Git 2.53.0. Чтобы хеши коммитов совпадали при повторе, автор и дата коммитов зафиксированы переменными `GIT_AUTHOR_*`/`GIT_COMMITTER_*` (дата `2026-12-01T10:00:00Z`).

## О чём этот модуль

Конвейер запускается событиями репозитория: коммитом, pull request, тегом. Если ветки и слияния устроены хаотично, конвейер проверяет не то, что попадёт в выпуск. Модуль объясняет ветки, слияние с коммитом слияния, конфликты, pull request как точку проверки и теги как отметки выпусков; сквозной сценарий выполняет эти операции настоящим Git во временном репозитории. Опирается на [модуль 01](../01-what-is-cicd/basics.ru.md) (конвейер и событие, которое его запускает); команды Git подробно описаны в [треке Git](../../../git/overview.ru.md).

К концу модуля читатель умеет:

- работать в отдельной ветке и сливать её в `main` с коммитом слияния;
- распознать конфликт слияния и отменить слияние;
- объяснить роль pull request для конвейера;
- поставить аннотированный тег выпуска.

## Ветки и коммиты

Ветка — подвижный указатель на коммит. Работу ведут в отдельной ветке, а `main` остаётся рабочей:

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  commit id: "fix typo"
  checkout main
  commit id: "hotfix"
  merge feature/login
```

## Слияние

Если `main` ушла вперёд, `git merge --no-ff` создаёт **коммит слияния** с двумя родителями:

```console
$ git switch -c feature/login
Switched to a new branch 'feature/login'
$ echo login > login.txt; git add .; git commit -qm "feat: add login"
$ echo "login v2" > login.txt; git commit -qam "fix: login typo"
$ git switch main
Switched to branch 'main'
$ echo hotfix > hotfix.txt; git add .; git commit -qm "fix: urgent hotfix"
$ git merge --no-ff -m "Merge feature/login" feature/login
Merge made by the 'ort' strategy.
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git log --oneline --graph
*   b242afb Merge feature/login
|\
| * aca6fa2 fix: login typo
| * ee46710 feat: add login
* | 3abe785 fix: urgent hotfix
|/
* c640514 feat: initial app
```

Если `main` не менялась, слияние — **fast-forward**: указатель просто сдвигается, новый коммит не нужен:

```console
$ git switch -c docs; echo readme > README.md; git add .; git commit -qm "docs: readme"; git switch -q main
Switched to a new branch 'docs'
$ git merge docs
Updating b242afb..1d182d1
Fast-forward
 README.md | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 README.md
```

## Конфликты

Если обе ветки изменили одни и те же строки, Git не выберет сам:

```console
$ git merge c1
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.txt
$ cat app.txt
<<<<<<< HEAD
v2 from main
=======
v2 from c1
>>>>>>> c1
```

Нужно отредактировать файл, оставить правильный вариант, затем `git add app.txt` и `git commit`. Передумали — `git merge --abort` вернёт всё как было.

## Pull request

Pull request — предложение слить ветку, вокруг которого строится CI:

1. `git push -u origin feature/login` — ветка на GitHub.
2. Открывается PR в `main`; запускаются workflow с событием `pull_request`.
3. Ревьюер смотрит изменения, CI показывает статус проверок.
4. Если проверки зелёные и есть одобрение — PR сливается выбранным способом.

Проверки PR запускаются на **тестовом коммите слияния** PR с целевой веткой, а не на голой ветке (подробнее — в [экспертной теории](expert.ru.md#внутреннее-устройство)).

## Теги

Тег — неподвижная метка на коммите, обычно версия выпуска:

```console
$ git tag v0.9.0 HEAD~3
$ git describe
fatal: No annotated tags can describe '055e575a48078f11b17293bc76fa4c1b32e5c4d7'.
However, there were unannotated tags: try --tags.
$ git describe --tags
v0.9.0-3-g055e575
$ git tag -a v1.0.0 -m "Release 1.0.0" HEAD~1
$ git describe
v1.0.0-1-g055e575
$ git cat-file -t v1.0.0; git cat-file -t v0.9.0
tag
commit
```

- **Лёгкий** тег (`git tag v0.9.0`) — просто имя для коммита.
- **Аннотированный** (`git tag -a`) — отдельный объект с автором, датой и сообщением. `git describe` без `--tags` видит только такие.
- `v1.0.0-1-g055e575` — ближайший тег, число коммитов после него и сокращённый хеш.
- Теги отправляются отдельно: `git push origin v1.0.0`.

## Типичные ошибки новичков

- ❌ Работать прямо в `main` → ✅ ветка и PR, даже для мелочей.
- ❌ Ветка живёт неделями → ✅ сливать маленькими частями.
- ❌ Решать конфликт, не глядя на обе версии → ✅ понять, зачем менялась каждая.
- ❌ Лёгкие теги для выпусков → ✅ `git tag -a`.

## Аналогия: черновик и чистовик

Статью пишут в черновике, а в журнал отправляют чистовик (`main`). Правки редактора идут в копию, и в чистовик попадают только после проверки (pull request). Если два автора правили одну строку, редактор выбирает вариант вручную (конфликт). Номер выпуска журнала — тег: по нему всегда можно найти, что именно напечатано.

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  checkout main
  commit id: "hotfix"
  merge feature/login
  commit id: "v1.0.0" tag: "v1.0.0"
```

## Сценарий: ветка, слияние, конфликт и тег

Скрипт создаёт временный репозиторий и вызывает `git` как внешнюю команду. Сначала ветка `feature/login` и слияние с `main` флагом `--no-ff`. Затем две ветки меняют одну и ту же строку файла, что вызывает конфликт. В конце ставится аннотированный тег. Скрипт `flow.py` использует только стандартную библиотеку Python 3.13 и установленный Git (проверено с Git 2.53 на Windows):

```python
import os
import subprocess
import tempfile
from pathlib import Path

def git(cwd, *args, check=True):
    env = dict(os.environ, GIT_AUTHOR_NAME="dev", GIT_AUTHOR_EMAIL="dev@example.com",
               GIT_COMMITTER_NAME="dev", GIT_COMMITTER_EMAIL="dev@example.com")
    r = subprocess.run(["git", *args], cwd=cwd, env=env, capture_output=True, text=True)
    if check and r.returncode != 0:
        raise RuntimeError(r.stderr)
    return r

def commit(d, name, text, msg):
    Path(d, name).write_text(text)
    git(d, "add", name)
    git(d, "commit", "-q", "-m", msg)

with tempfile.TemporaryDirectory() as d:
    git(d, "init", "-q", "-b", "main")
    commit(d, "app.txt", "v1\n", "init")
    git(d, "switch", "-q", "-c", "feature/login")
    commit(d, "login.txt", "login\n", "add login")
    git(d, "switch", "-q", "main")
    commit(d, "app.txt", "v1\nhotfix\n", "hotfix")
    git(d, "merge", "-q", "--no-ff", "-m", "merge login", "feature/login")
    log = git(d, "log", "--graph", "--format=%s").stdout
    print(log.rstrip())
    parents = git(d, "log", "-1", "--format=%p").stdout.split()
    print("merge commit parents:", len(parents))

    # a conflict: two branches change the same line
    git(d, "switch", "-q", "-c", "fix-a"); commit(d, "app.txt", "A\n", "change a")
    git(d, "switch", "-q", "main"); git(d, "switch", "-q", "-c", "fix-b"); commit(d, "app.txt", "B\n", "change b")
    git(d, "switch", "-q", "fix-a")
    r = git(d, "merge", "fix-b", check=False)
    print("merge exit code:", r.returncode, "|", "CONFLICT" in r.stdout)
    print("file during conflict:", Path(d, "app.txt").read_text().splitlines())
    git(d, "merge", "--abort")
    print("after abort:", Path(d, "app.txt").read_text().strip())

    # tags mark releases
    git(d, "switch", "-q", "main")
    git(d, "tag", "-a", "v1.0.0", "-m", "release 1.0.0")
    print("describe:", git(d, "describe", "--tags").stdout.strip())
    print("tags:", git(d, "tag").stdout.split())
```

```text
*   merge login
|\  
| * add login
* | hotfix
|/  
* init
merge commit parents: 2
merge exit code: 1 | True
file during conflict: ['<<<<<<< HEAD', 'A', '=======', 'B', '>>>>>>> fix-b']
after abort: A
describe: v1.0.0
tags: ['v1.0.0']
```

### Разбор

- Граф показывает ветку `feature/login` и коммит слияния `merge login` с двумя родителями (`merge commit parents: 2`). Так в истории видно, какие изменения пришли одной веткой, и конвейер запускается на результате слияния.
- Конфликт: `git merge` вернул код `1`, а в файле появились маркеры `<<<<<<<`, `=======`, `>>>>>>>` с обоими вариантами. Git не угадывает: он останавливается и просит человека. Команда `git merge --abort` вернула файл к состоянию до слияния (`after abort: A`).
- Тег: `git describe` выдал `v1.0.0`, потому что `HEAD` совпадает с тегом. Тег неподвижно указывает на коммит, поэтому по нему конвейер выпуска собирает ровно то, что было отмечено.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| слияние с `--no-ff` | нужна история веток и единица отката | линейная история важнее: `--squash` или `rebase` |
| короткие ветки и частые слияния | быстрый CI, мало конфликтов | долгие ветки: конфликты копятся |
| pull request с обязательными проверками | команда, ревью, защита `main` | личный репозиторий без ревью |
| аннотированный тег | отметка выпуска, версия | промежуточные пометки: достаточно сообщений коммитов |

Сравнение: стратегии ветвления — trunk-based (короткие ветки и частые слияния в `main`), Git Flow (долгоживущие `develop` и релизные ветки), GitHub Flow (`main` и короткие функциональные ветки). Для CI/CD чаще подходят короткие ветки: конвейер видит маленькие изменения. Детали — в [продвинутой теории модуля](advanced.ru.md).

## Попробуйте сами

1. Попробуйте `git merge --ff-only feature` при разошедшихся ветках. Что произойдёт?
2. Поставьте тег `v1`, сделайте ещё один коммит и вызовите `git describe --tags`. Что увидите?
3. Как разрешить конфликт вместо отмены слияния?

<details>
<summary>Ответы</summary>

1. Команда завершится с ошибкой `fatal: Not possible to fast-forward, aborting.` (код `128`): перемотка невозможна, а `--ff-only` запрещает создавать коммит слияния.
2. Вывод вида `v1-1-g<хэш>`: один коммит после тега и сокращённый хэш текущего коммита. Так видно, что сборка не равна выпуску.
3. Открыть файл, оставить нужный вариант и удалить маркеры, затем выполнить `git add` и `git commit`; Git завершит слияние.

</details>

## Итоги

- Конвейер запускается событиями репозитория, поэтому порядок веток определяет, что проверяется.
- Слияние с `--no-ff` сохраняет единицу изменений и облегчает откат.
- Конфликт решает человек; слияние можно отменить `git merge --abort`.
- Аннотированный тег фиксирует выпуск и запускает конвейер выпуска.

**Дальше:** события репозитория описаны; как записать реакцию на них в файле конвейера — в модуле [«GitHub Actions: основы»](../03-github-actions-basics/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Что такое CI/CD](../01-what-is-cicd/overview.ru.md)

## Источники

- [Pro Git: Git Branching](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-merge](https://git-scm.com/docs/git-merge)
- [git-tag](https://git-scm.com/docs/git-tag), [git-describe](https://git-scm.com/docs/git-describe)
- [GitHub Docs: About pull requests](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests)
