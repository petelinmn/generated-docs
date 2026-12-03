---
title: "Bash-скрипты: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Bash-скрипты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: GNU bash 5.3.9, ShellCheck 0.11.0.

## Справочник

### Специальные параметры

| Параметр | Значение |
|---|---|
| `$0`, `$1…`, `$#` | имя скрипта, аргументы, их число |
| `"$@"`, `"$*"` | аргументы раздельно, одной строкой |
| `$?`, `$$`, `$!` | код последней команды, PID оболочки, PID последнего фонового |
| `$_`, `$-` | последний аргумент, флаги оболочки |
| `$LINENO`, `$FUNCNAME`, `$BASH_SOURCE` | отладка |
| `${PIPESTATUS[@]}` | коды всех команд конвейера |

### Подстановка параметров

| Форма | Результат |
|---|---|
| `${v:-d}`, `${v:=d}`, `${v:?msg}`, `${v:+x}` | по умолчанию; присвоить; ошибка; если задано |
| `${#v}`, `${v:off:len}` | длина, подстрока |
| `${v#pat}`, `${v##pat}`, `${v%pat}`, `${v%%pat}` | срезать префикс/суффикс (короткий/длинный) |
| `${v/a/b}`, `${v//a/b}` | заменить первое / все |
| `${v^^}`, `${v,,}` | регистр |
| `${arr[@]}`, `${#arr[@]}`, `${!arr[@]}` | элементы, число, ключи |

### Конструкции

| Конструкция | Пример |
|---|---|
| Условия | `if … then … elif … else … fi`, `case … esac`, `[[ ]]`, `(( ))` |
| Циклы | `for x in …`, `for ((i=0;i<n;i++))`, `while`, `until`, `break`, `continue` |
| Подстановки | `$(cmd)`, `<(cmd)`, `$((expr))` |
| Перенаправления | `>`, `>>`, `2>&1`, `<<EOF`, `<<<`, `&>` |
| Опции оболочки | `set -e -u -o pipefail -x`, `shopt -s nullglob globstar lastpipe` |
| Отладка | `bash -n`, `bash -x`, `set -x` |

## Внутреннее устройство

- **Порядок разбора:** раскрытие скобок, тильды, параметров, арифметики, подстановка команд, разбиение на слова, раскрытие шаблонов, удаление кавычек. Поэтому незакавыченное значение делится на слова и раскрывается как шаблон.
- **Код выхода:** 0 успех, 1–125 ошибки программ, 126 не исполняемый, 127 не найден, 128+N — сигнал N.
- **Подоболочка** — копия оболочки (`( … )`, `$( … )`, элементы конвейера): изменения переменных в ней не возвращаются.
- **`set -e`** срабатывает на непроверенную команду с ненулевым кодом, но не внутри проверяемых контекстов.
- **Загрузка скрипта:** ядро читает shebang и запускает указанный интерпретатор с путём к скрипту.

## Подвохи

### `[ -n $x ]` с пустым значением

```console
$ bash -c "[ -z \$unset ] && echo unquoted-ok; [ -n \$unset ] && echo UNQUOTED-N-TRUE"
unquoted-ok
UNQUOTED-N-TRUE
$ bash -c "[[ -n \$unset ]] || echo dbl-bracket-false"
dbl-bracket-false
```

Без кавычек `[ -n ]` — это проверка строки `-n`, она истинна. В `[[ ]]` такого нет.

### `<` в `[ ]` — перенаправление или сравнение строк

```console
$ bash -c "[ 10 -lt 9 ]; echo \$?; [ 10 \< 9 ]; echo \$?"
1
0
```

Числа сравнивают `-lt`; `\<` сравнивает строки по алфавиту, и `10` оказывается меньше `9`.

### Деление на слова при `set --`

```console
$ bash -c "var=\"a b\"; set -- \$var; echo \$#"
2
```

### Код после `||`

```console
$ bash -c "cd /nonexistent 2>/dev/null || echo cd-failed; echo \$?"
cd-failed
0
```

`$?` — код последней выполненной команды (`echo`), а не `cd`.

### `readonly`

```console
$ bash -c "readonly R=1; R=2" ; echo exit=$?
bash: line 1: R: readonly variable
exit=1
```

### Арифметика и форматирование

```console
$ bash -c "echo \$((10/3)) \$((10%3)) \$((2**10))"
3 1 1024
$ bash -c "printf \"%s-%03d-%5.1f\n\" a 7 3.14159"
a-007-  3.1
$ bash -c "read -r a b <<< \"1 2 3\"; echo \"\$a|\$b\""
1|2 3
```

Деление целочисленное; `read` кладёт остаток строки в последнюю переменную.

### `local` и глобальные переменные

В функции без `local` присваивание меняет глобальную переменную: `inc() { count=$((count+1)); }` увеличивает `count` вызывающего кода (так и задумано), а `local a=$1` защищает от случайного затирания.

### Нулевые аргументы под `set -u`

```console
$ bash -c "set -u; echo \${1:-none}"
none
```

Форма `${1:-none}` безопасна под `set -u`, голый `$1` — нет.

## Компромиссы и альтернативы

- **Bash или POSIX `sh`:** Bash удобнее (массивы, `[[ ]]`), `sh` переносимее (Alpine/BusyBox, Debian `dash`).
- **Bash или Python:** Bash лучше для склейки команд, Python — для логики, данных и тестов.
- **`set -e` или явные проверки:** `set -e` — страховка, явные `|| exit` понятнее.
- **`getopts` или `getopt`/своя разборка:** `getopts` встроен, но не умеет длинные флаги.

## Вопросы с собеседований

<details><summary>1. Что делает `set -euo pipefail`?</summary>

`-e` выход при ошибке, `-u` ошибка на необъявленной переменной, `pipefail` — код конвейера по первой упавшей команде.

→ [Продвинутый](advanced.ru.md#set--euo-pipefail)

</details>

<details><summary>2. Когда `set -e` не срабатывает?</summary>

В условиях `if`/`while`, после `||` и `&&`, внутри функций, вызванных из условия: `false` в такой функции не остановит скрипт.

→ [Продвинутый](advanced.ru.md#где-set--e-не-срабатывает)

</details>

<details><summary>3. Зачем кавычки вокруг `$var`?</summary>

Без них значение делится на слова и раскрывает шаблоны (`my file.txt` → два аргумента).

→ [Продвинутый](advanced.ru.md#подвохи-кавычек-и-подоболочек)

</details>

<details><summary>4. Чем `[[ ]]` лучше `[ ]`?</summary>

Не делит слова и не раскрывает шаблоны внутри, поддерживает `==` с шаблоном, `=~` и `&&`/`||`; это расширение Bash, не POSIX.

→ [Основы](basics.ru.md#условия-и-циклы)

</details>

<details><summary>5. Чем `$@` отличается от `$*`?</summary>

`"$@"` — каждый аргумент отдельным словом, `"$*"` — одна строка из всех.

→ [Основы](basics.ru.md#функции-и-аргументы)

</details>

<details><summary>6. Как вернуть значение из функции?</summary>

Вывести в stdout и забрать `$(f)`; `return` задаёт только код 0–255.

→ [Основы](basics.ru.md#функции-и-аргументы)

</details>

<details><summary>7. Почему `echo | while read` не меняет переменные?</summary>

Цикл в конвейере идёт в подоболочке; используйте `< <(cmd)` или `shopt -s lastpipe`.

→ [Продвинутый](advanced.ru.md#подвохи-кавычек-и-подоболочек)

</details>

<details><summary>8. Для чего `trap … EXIT`?</summary>

Выполняется при любом выходе: удаляет временные файлы, снимает блокировки.

→ [Продвинутый](advanced.ru.md#trap-прибираться-и-сообщать)

</details>

<details><summary>9. Что такое `getopts` и `OPTIND`?</summary>

Встроенный разбор флагов; `OPTIND` — индекс первого неразобранного аргумента, после `shift $((OPTIND-1))` остаются позиционные.

→ [Продвинутый](advanced.ru.md#аргументы-getopts)

</details>

<details><summary>10. Что такое `shellcheck` и зачем?</summary>

Статический анализатор скриптов; находит пропущенные кавычки, небезопасные `cd`, ошибки в `[ ]`. Возвращает ненулевой код при замечаниях.

→ [Продвинутый](advanced.ru.md#shellcheck)

</details>

<details><summary>11. Чем `[ -n $x ]` с пустым `x` опасен?</summary>

Без кавычек превращается в `[ -n ]`, а это истина: непустая строка `-n`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>12. Что делает `bash -n`?</summary>

Проверяет синтаксис, не выполняя скрипт.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>13. Что такое `local` и что будет без него?</summary>

`local` ограничивает переменную функцией; без него переменная глобальна и может затереть чужую.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Зачем `#!/usr/bin/env bash`, а не `#!/bin/bash`?</summary>

`env` находит bash в `PATH`, это переносимее; но фиксирует зависимость от окружения.

→ [Экспертный](expert.ru.md#справочник)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Контейнеры: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/expert.ru.md)

## Источники

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Expansions](https://www.gnu.org/software/bash/manual/html_node/Shell-Expansions.html)
- [Bash: Exit Status](https://www.gnu.org/software/bash/manual/html_node/Exit-Status.html)
- [ShellCheck wiki](https://www.shellcheck.net/wiki/)
- [Greg's Wiki: Bash Pitfalls](https://mywiki.wooledge.org/BashPitfalls)
