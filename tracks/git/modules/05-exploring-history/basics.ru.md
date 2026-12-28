---
title: "Изучение истории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Изучение истории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Репозиторий из [модуля 01](../01-basics/basics.ru.md) быстро накапливает сотни коммитов. История полезна, только если в ней можно быстро найти ответ: когда изменилась строка, чем отличаются две версии, что вошло в ветку. К концу модуля читатель умеет:

- фильтровать и форматировать `git log` (автор, текст, путь);
- читать граф ветвления;
- сравнивать версии через `git diff` и понимать разницу `..` и `...`;
- находить автора и момент появления строки: `blame`, `log -S`, `log --follow`.

## Модель: история как граф и четыре вопроса к ней

История — граф коммитов: у каждого есть родитель (у слияния — два). По нему задают четыре типовых вопроса. **Что было?** — `git log` (список коммитов). **Что изменилось?** — `git diff` (разница между двумя состояниями) и `git show` (один коммит). **Кто и когда?** — `git blame` (автор каждой строки) и `git log -S` (когда текст появился). **Что только в этой ветке?** — диапазоны `A..B` и `A...B`. Аналогия: следственные вопросы к архиву.

```mermaid
flowchart TD
  Q["question"] --> A["what happened? log"]
  Q --> B["what changed? diff / show"]
  Q --> C["who and when? blame / log -S"]
  Q --> D["what is only on a branch? A..B / A...B"]
```

## log: список коммитов

```console
$ git log --oneline
536a68b Rename calc
d0307ba Fix sub order
caa5c1f Add readme
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
$ git log --author=Bob --oneline
17b143d Refactor sub
c3ddf89 Add sub
$ git log --grep=sub -i --oneline
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
$ git log --format="%h %an %ad %s" --date=short -3
536a68b Ann 2026-12-11 Rename calc
d0307ba Ann 2026-12-11 Fix sub order
caa5c1f Ann 2026-12-11 Add readme
$ git log --stat -1
    Rename calc

 calc.py => math_ops.py | 0
 1 file changed, 0 insertions(+), 0 deletions(-)
```

| Ключ | Что делает |
|---|---|
| `--oneline` | хеш и тема в одну строку |
| `-n 3` или `-3` | только три коммита |
| `--author=Bob`, `--grep=текст` | фильтр по автору и по сообщению (`-i` — без учёта регистра) |
| `--stat` | сколько строк изменено в каких файлах |
| `--format=…` | свой формат: `%h` хеш, `%an` автор, `%ad` дата, `%s` тема |
| `-- путь` | только коммиты, трогавшие путь |

## Граф

```console
$ git log --oneline --decorate --graph
*   94eda24 (HEAD -> main) Merge branch 'topic'
|\
| * 0d2fadf (topic) T
* | 4635ff0 MM
|/
* 9c0491a Move to dst
$ git log --no-merges --oneline | head -3
4635ff0 MM
0d2fadf T
9c0491a Move to dst
$ git log --oneline --first-parent | head -3
94eda24 Merge branch 'topic'
4635ff0 MM
9c0491a Move to dst
```

`--graph` рисует ветвление, `--decorate` показывает ветки и теги, `--first-parent` идёт только по основной линии, `--no-merges` скрывает коммиты слияния.

## diff: сравнить

```console
$ git diff HEAD~2 HEAD --stat
 calc.py => math_ops.py | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
$ git diff --name-status HEAD~1
R100	calc.py	math_ops.py
$ git diff --numstat
1	0	a.txt
$ git diff --staged --stat
 b.txt | 1 +
 1 file changed, 1 insertion(+)
$ git diff --word-diff
@@ -1 +1 @@
x [-y-]{+Y+} z
$ git diff --check
a.txt:5: trailing whitespace.
+trailing
```

- Без аргументов — рабочий каталог против индекса.
- `--staged` (`--cached`) — индекс против последнего коммита.
- `A B` или `A..B` — два коммита; `--stat`, `--name-status`, `--numstat` сокращают вывод.
- `--check` ищет лишние пробелы, `--word-diff` показывает изменения по словам.

## show: один коммит

```console
$ git show HEAD~1 --stat --format=%s
Fix sub order

 calc.py | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
$ git show HEAD:README.md          # a file as it was in a commit
readme
```

`коммит:путь` выводит файл так, как он был в этом коммите.

## Диапазоны

```console
$ git log --oneline main..f          # in f, not in main
94599d2 F
$ git log --oneline --left-right main...f   # in either, not in both
< d9724f4 M
> 94599d2 F
$ git diff main...f --stat           # changes of f since the common ancestor
 f | 1 +
 1 file changed, 1 insertion(+)
$ git diff main..f --stat            # the difference between the two tips
 f | 1 +
 m | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
```

Для просмотра Pull Request нужен `diff main...feature`: он показывает только изменения ветки, а не «обратные» изменения, появившиеся в `main` после ответвления.

## Сценарий: кто и когда добавил НДС

В расчёте появился множитель `1.2`, и нужно выяснить, кто, когда и зачем его добавил. Для этого сочетают `blame` (автор каждой строки), `log -S` (когда текст появился или исчез) и `log --follow` (история файла через переименование).

```bash
git init -q shop && cd shop
cat > price.py <<'EOF'
def total(items):
    return sum(items)
EOF
git add . && GIT_AUTHOR_DATE="2026-12-01T10:00:00" GIT_COMMITTER_DATE="2026-12-01T10:00:00" git commit -qm "Add total"
cat > price.py <<'EOF'
def total(items):
    return sum(items) * 1.2
EOF
git commit -qam "Add VAT 20%" --author="Bob Dev <bob@example.com>" --date="2026-12-05T10:00:00"
git mv price.py pricing.py && git commit -qm "Rename price.py to pricing.py"
echo "--- who wrote each line (blame)"
git blame --date=short pricing.py
echo "--- when did the text '1.2' appear? (pickaxe)"
git log -S"1.2" --oneline --format="%h %an %s"
echo "--- history of a file across the rename"
git log --follow --oneline -- pricing.py
echo "--- what exactly changed in that commit"
git show --format="%h %an: %s" -s HEAD~1
git show HEAD~1 --format= | tail -4
```

```text
--- who wrote each line (blame)
^af861c0 price.py (Ann Dev 2026-12-01 1) def total(items):
b56f22fc price.py (Bob Dev 2026-12-05 2)     return sum(items) * 1.2
--- when did the text '1.2' appear? (pickaxe)
b56f22f Bob Dev Add VAT 20%
--- history of a file across the rename
9cf05c6 Rename price.py to pricing.py
b56f22f Add VAT 20%
af861c0 Add total
--- what exactly changed in that commit
b56f22f Bob Dev: Add VAT 20%
@@ -1,2 +1,2 @@
 def total(items):
-    return sum(items)
+    return sum(items) * 1.2
```

### Разбор

- `git blame` для каждой строки показывает коммит, автора и дату: строку `return sum(items) * 1.2` написал Bob коммитом «Add VAT 20%», а не последним коммитом с переименованием. `blame` прослеживает строки через переименование: в колонке указан прежний путь `price.py`, а `^` отмечает строку из самого первого коммита.
- `git log -S"1.2"` («pickaxe») находит коммиты, где число вхождений строки изменилось. Здесь это единственный коммит с НДС: так ищут момент появления или удаления кода.
- Без `--follow` история файла обрывается на переименовании; с `--follow` видны все три коммита.
- `git show` по найденному коммиту показывает сам патч, а сообщение коммита объясняет «зачем»; поэтому в [модуле 01](../01-basics/basics.ru.md) сообщение должно говорить, что и почему изменилось.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| найти коммиты по автору, тексту, пути | `git log --author`, `--grep`, `-- path` | листать вручную |
| понять, что изменилось в рабочей копии | `git diff`, `git diff --staged` | `git status` (покажет только файлы) |
| кто написал строку и зачем | `git blame`, затем `git show` коммита | угадывать по последнему коммиту |
| когда появился или пропал фрагмент кода | `git log -S"text"` | `blame` (покажет только текущую строку) |
| ревью ветки | `git diff main...feature` | `main..feature` (покажет и чужие изменения) |
| история файла после переименования | `git log --follow -- path` | `git log -- path` (оборвётся) |

Сравнение с аналогами: Те же вопросы в SVN решают `svn log`, `svn diff` и `svn blame`, но историю нужно запрашивать у сервера. В Git вся история локальна, поэтому поиск мгновенный и работает без сети. Инструменты хостингов (GitHub, GitLab) дают веб-версию тех же операций, но возможности командной строки шире (`-S`, `-L`, `--first-parent`). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Чем `git diff main..feature` отличается от `git diff main...feature`?
2. Почему `git log -- file` не показывает коммиты до переименования и что делать?
3. Как найти коммит, в котором строка `timeout=30` была удалена?

<details>
<summary>Ответы</summary>

1. Две точки сравнивают вершины двух веток (покажут и то, что изменилось в `main` после ответвления); три точки сравнивают `feature` с общим предком, то есть только изменения ветки.
2. Без `--follow` Git смотрит на путь буквально; `git log --follow -- file` продолжает историю через переименование.
3. `git log -S"timeout=30"` покажет коммиты, где число вхождений строки изменилось; среди них будет и удаляющий.

</details>

## Ошибки новичка

- ❌ Читать `git diff` после `git add` и удивляться, что он пуст → ✅ `git diff --staged`.
- ❌ Путать `..` и `...` в `diff` → ✅ для ревью ветки — три точки.
- ❌ Искать автора файла только по `log` → ✅ строки покажет `blame`.

## Итоги

- `git log` фильтруют по автору, тексту и пути; `--graph --decorate` рисует ветвление.
- `git diff` без аргументов — рабочее дерево против индекса; `--staged` — индекс против коммита.
- `A..B` — коммиты в `B`, но не в `A`; для ревью ветки `diff main...feature`.
- `blame` показывает автора строки, `log -S` — коммит, где текст появился или исчез, `log --follow` — историю через переименование.
- Хорошее сообщение коммита — главный источник ответа на вопрос «зачем».

**Дальше:** как сделать историю линейной и чистой — `rebase` — в [модуле 06](../06-rebase/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Viewing the Commit History](https://git-scm.com/book/en/v2/Git-Basics-Viewing-the-Commit-History)
- [git-log](https://git-scm.com/docs/git-log)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-show](https://git-scm.com/docs/git-show)
