---
title: "Изучение истории: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Изучение истории: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Коммиты образуют направленный ациклический граф: у каждого один или несколько родителей. `git log` обходит граф от указанных вершин, отсекая достижимые из «исключённых» (`^X` или `A..B` ≡ `B ^A`). Это обход по датам коммитов, поэтому порядок в `log` не всегда совпадает с топологическим; `--topo-order` гарантирует, что потомок выводится раньше родителей, `--date-order` и `--author-date-order` меняют критерий.

`git diff` сравнивает деревья. Переименования **не хранятся**: Git определяет их по сходству содержимого при сравнении (порог по умолчанию 50 %, поэтому `R100` — точное совпадение). То же относится к `--follow` и `blame`: они вычисляют переименования, а не читают их.

`blame` идёт от последней версии файла назад по родителям и «передаёт вину» строке, пока она не найдётся в родителе неизменной.

## Справочник

### Ревизии

| Запись | Смысл |
|---|---|
| `HEAD`, `@` | текущий коммит |
| `X^`, `X^1` | первый родитель; `X^2` — второй (у слияния) |
| `X~3` | три шага по первым родителям (`X^^^`) |
| `имя@{n}` | где ссылка была n изменений назад (reflog) |
| `@{upstream}`, `@{u}` | отслеживаемая ветка |
| `:/текст` | новейший коммит, чьё сообщение совпало с regex |
| `X:путь` | файл в коммите (blob) |
| `A..B` | достижимо из B, не из A |
| `A...B` | достижимо из одного, не из обоих (симметрическая разность) |
| `^A B` | то же, что `A..B` |
| `--all` | все ссылки; `--branches`, `--tags`, `--remotes` |

### Фильтры log

| Ключ | Действие |
|---|---|
| `--author`, `--committer`, `--grep` | поиск по метаданным (regex) |
| `--since`, `--until` (`--after`, `--before`) | по дате; понимает «2 weeks ago» |
| `--merges`, `--no-merges` | только или без слияний |
| `--first-parent` | только основная линия |
| `--diff-filter=ACDMRT` | по типу изменения файла |
| `-S`, `-G`, `-L` | кирка и история фрагмента |
| `--follow` | следовать за переименованием (один файл) |
| `--reverse` | от старых к новым |
| `--left-right` | пометить сторону при `A...B` |

### Форматирование

| Код | Значение |
|---|---|
| `%H`, `%h` | хеш, короткий хеш |
| `%an`, `%ae` | автор, почта |
| `%ad`, `%ar`, `%ai` | дата автора: формат, относительная, ISO |
| `%cn`, `%cd` | коммиттер, дата коммита |
| `%s`, `%b` | тема, тело |
| `%P` | хеши родителей |
| `%d` | декорация (ветки, теги) |

`--date=short|iso|relative|format:…`; `--pretty=oneline|short|medium|full|fuller|format:…`.

### diff

| Ключ | Действие |
|---|---|
| `--stat`, `--numstat`, `--shortstat` | сводка |
| `--name-only`, `--name-status` | только имена |
| `-w`, `--ignore-space-change` | игнорировать пробелы |
| `--word-diff`, `--color-moved` | по словам; выделить перенос |
| `--diff-algorithm=myers|minimal|patience|histogram` | алгоритм поиска различий |
| `-M`, `-C` | определять переименования и копии |
| `--check` | ошибки пробелов |

## Подвохи

### Без --follow история обрывается на переименовании

```console
$ git log --oneline -- math_ops.py          # stops at the rename
536a68b Rename calc
$ git log --follow --oneline -- math_ops.py # follows it
536a68b Rename calc
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
```

### Две точки против трёх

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

`diff main..f` показывает ещё и **обратное** изменение из `main` (`m | 1 -`): это разница между двумя вершинами. Для «что принесёт ветка» нужно `...`. Но в `log` те же `..` и `...` значат другое: `..` — односторонний фильтр, `...` — обе стороны.

### -S и -G отвечают на разные вопросы

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

`-S` не покажет коммит, который лишь заменил строку другой с таким же числом вхождений; `-G` покажет.

### blame называет последнего, а не автора идеи

```console
$ git blame -s a.txt | head -2       # the "Reindent" commit owns every line
919b9d8d 1)     one
919b9d8d 2)     two
$ git blame -ws a.txt | head -2      # -w ignores whitespace changes
^2970de7 1)     one
^2970de7 2)     two
$ git blame -s --ignore-rev 919b9d8 a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
$ echo 919b9d8… > .git-blame-ignore-revs
$ git -c blame.ignoreRevsFile=.git-blame-ignore-revs blame -s a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
```

### shortlog без тty ждёт стандартного ввода

```console
$ git shortlog -sn HEAD
     5	Ann
     2	Bob
     1	Cid
$ git shortlog -sn                    # no tty and no revision: it waits on stdin
```

В скриптах и CI указывайте ревизию (`HEAD`), иначе команда читает stdin и «зависает» или выводит пустоту.

### Порядок log и даты

`log` сортирует по дате коммита, а даты можно подделать или они бывают неверны (перенос между часовыми поясами, `rebase`). Для надёжного порядка предков — `--topo-order`.

## Компромиссы и альтернативы

| Задача | Вариант | Замечание |
|---|---|---|
| Поиск по истории | `log -S/-G` | медленно на больших репозиториях |
| Поиск по тексту | `git grep` | только отслеживаемое |
| Источник строки | `blame` | перекрывается форматированием |
| Регрессия | `git bisect` | нужен тест «хорошо/плохо» |
| Визуализация | `gitk`, `git log --graph` | графика без установки |

## Вопросы с собеседований

**1. Чем `A..B` отличается от `A...B`?**

<details><summary>Ответ</summary>

`A..B` — коммиты в `B`, которых нет в `A`; `A...B` — коммиты, достижимые из одного из двух, но не из обоих. В `diff` `A...B` — сравнение с общим предком.

</details>

**2. Как увидеть историю файла после переименования?**

<details><summary>Ответ</summary>

`git log --follow -- файл`. Без `--follow` история обрывается на переименовании.

</details>

**3. Чем `-S` отличается от `-G`?**

<details><summary>Ответ</summary>

`-S` — число вхождений строки изменилось; `-G` — изменилась строка, подходящая под regex.

</details>

**4. Как найти, когда исчезла функция?**

<details><summary>Ответ</summary>

`git log -S"имя_функции" --oneline` или `git log -L:функция:файл`.

</details>

**5. Что покажет `git diff` без аргументов?**

<details><summary>Ответ</summary>

Рабочий каталог против индекса: уже добавленные изменения не видны, их показывает `--staged`.

</details>

**6. Как посмотреть файл в прошлом коммите, не переключаясь?**

<details><summary>Ответ</summary>

`git show коммит:путь`.

</details>

**7. Как пропустить коммит форматирования в blame?**

<details><summary>Ответ</summary>

`git blame --ignore-rev <хеш>` или файл `.git-blame-ignore-revs` с `blame.ignoreRevsFile`.

</details>

**8. Что значит `HEAD^2`?**

<details><summary>Ответ</summary>

Второй родитель коммита слияния, то есть вершина влитой ветки.

</details>

**9. Откуда Git знает о переименовании, если оно не хранится?**

<details><summary>Ответ</summary>

Вычисляет по сходству содержимого двух деревьев (порог 50 % по умолчанию).

</details>

**10. Подвох: `git shortlog -sn` в скрипте ничего не вывел. Почему?**

<details><summary>Ответ</summary>

Без tty и без ревизии он читает стандартный ввод. Добавьте `HEAD`.

</details>

**11. Как показать только коммиты основной линии?**

<details><summary>Ответ</summary>

`git log --first-parent`.

</details>

**12. Как найти коммит по тексту сообщения без `--grep`?**

<details><summary>Ответ</summary>

`git show :/текст` — новейший коммит, чьё сообщение совпало.

</details>

## Шпаргалка

```bash
git log --oneline --graph --decorate --all
git log main..feature            # что принесёт ветка
git diff main...feature          # её изменения
git log -S"строка" --oneline     # когда появилась или исчезла
git log --follow -- файл
git log -L:функция:файл
git blame -w -C файл
git show коммит:путь
git shortlog -sn HEAD
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы Git](../01-basics/expert.ru.md)

## Источники

- [gitrevisions](https://git-scm.com/docs/gitrevisions)
- [git-log: pretty formats](https://git-scm.com/docs/git-log#_pretty_formats)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-blame](https://git-scm.com/docs/git-blame)
