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
updated: 2026-12-15
---

# Изучение истории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши и даты у вас будут другими. Выводы `log` по умолчанию идут в пейджер; в примерах он отключён.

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

## Ошибки новичка

- ❌ Читать `git diff` после `git add` и удивляться, что он пуст → ✅ `git diff --staged`.
- ❌ Путать `..` и `...` в `diff` → ✅ для ревью ветки — три точки.
- ❌ Искать автора файла только по `log` → ✅ строки покажет `blame`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Viewing the Commit History](https://git-scm.com/book/en/v2/Git-Basics-Viewing-the-Commit-History)
- [git-log](https://git-scm.com/docs/git-log)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-show](https://git-scm.com/docs/git-show)
