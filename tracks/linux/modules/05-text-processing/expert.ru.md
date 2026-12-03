---
title: "Обработка текста: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Обработка текста: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1.

## Справочник

### grep

| Флаг | Что делает |
|---|---|
| `-E`, `-F`, `-P` | расширенные регулярные выражения, фиксированная строка, Perl-совместимые (если собраны) |
| `-i`, `-w`, `-x` | без регистра, слово целиком, строка целиком |
| `-v`, `-c`, `-o`, `-q` | инверсия, счёт строк, только совпадения, молча |
| `-n`, `-H`, `-h` | номера строк, имя файла, без имени файла |
| `-l`, `-L` | только имена файлов с совпадением и без |
| `-A N`, `-B N`, `-C N` | строки после, до, вокруг |
| `-r` | рекурсивно |

### sed

| Команда | Что делает |
|---|---|
| `s/re/repl/[g][N][p][i]` | подстановка (флаги: все вхождения, N-е, печать, без регистра) |
| `d`, `p`, `q` | удалить, напечатать, выйти |
| `i\текст`, `a\текст`, `c\текст` | вставить до, добавить после, заменить строку |
| `y/abc/xyz/` | транслитерация |
| адреса `N`, `N,M`, `/re/`, `$` | выбор строк |
| `-n`, `-E`, `-i[СУФФИКС]`, `-s`, `-z` | без автовывода, ERE, на месте, по файлам, нулевой байт как разделитель |

### awk (mawk 1.3.4)

| Что | Пример |
|---|---|
| Поля и записи | `$0`, `$1…$NF`, `NF`, `NR`, `FNR`, `FILENAME` |
| Разделители | `FS`/`-F`, `OFS`, `RS`, `ORS` |
| Блоки | `BEGIN`, `END`, `шаблон {действие}`, `/re/`, `начало,конец` |
| Функции | `length`, `substr`, `index`, `split`, `sub`, `gsub`, `match`, `sprintf`, `tolower`, `toupper` |
| Вывод | `print`, `printf "%5.2f|%-4s|%03d\n"` |
| Переменные из shell | `-v имя=значение` |

### Остальные утилиты

| Утилита | Назначение |
|---|---|
| `cut -d -f / -c` | поля и символы |
| `sort -n -r -u -t -k -o` | сортировка |
| `uniq -c -d -u` | счёт, только повторы, только уникальные |
| `tr`, `wc -l -w -c`, `head`, `tail -n +N`, `paste -sd`, `tee`, `diff` | мелочи конвейера |
| `jq -r -c -e -n --arg` | JSON: без кавычек, компактно, код выхода по результату, без входа, переменная |

## Внутреннее устройство

- **Потоки:** все утилиты читают stdin (дескриптор 0) и пишут stdout (1); пайп — буфер ядра между двумя процессами, которые работают параллельно.
- **Регулярные выражения:** BRE (по умолчанию в `grep` и `sed`) и ERE (`-E`) — разные диалекты; `+`, `?`, `|`, `()` в BRE нужно экранировать (GNU-расширение).
- **`awk`:** значения-строки, похожие на число, считаются числами при сравнении (`$4 >= 400`), поэтому сравнение работает без преобразования.
- **mawk и gawk:** в Ubuntu 26.04 `awk` — это mawk; функций `gensub` и `asort` в нём нет.
- **Код выхода пайпа:** по умолчанию берётся последний; `pipefail` меняет это.

## Подвохи

### `grep a+` без `-E`

```console
$ echo aab | grep 'a+'; echo exit=$?
exit=1
$ echo aab | grep -E 'a+'
aab
$ echo aab | grep 'a+'
aab
```

В BRE `+` — литерал. Расширение GNU `+` работает, но непереносимо.

### `cut -d' '` и несколько пробелов

```console
$ printf 'a  b\nc  d\n' > sp.txt
$ cut -d' ' -f2 sp.txt | od -c | head -2
0000000  \n  \n
$ tr -s ' ' < sp.txt | cut -d' ' -f2
b
d
$ awk '{print $2}' sp.txt
b
d
```

Два пробела — это пустое поле между ними. `awk` по умолчанию сжимает пробелы.

### `sort f > f`

```console
$ printf '3\n1\n2\n' > nums; sort nums > nums; wc -c < nums
0
```

Перенаправление выполняется до запуска команды и усекает файл. Используйте `sort -o nums nums`.

### `xargs` без `-r` на пустом входе

```console
$ true | xargs echo run
run
$ true | xargs -r echo run
```

GNU `xargs` по умолчанию запускает команду один раз даже при пустом входе.

### `-c` считает строки, а не вхождения

```console
$ printf 'xx\nx\n' | grep -c x
2
$ printf 'xx\nx\n' | grep -o x | wc -l
3
```

### `pipefail` и `grep` без совпадений

```console
$ set -o pipefail; grep nomatch access.log | wc -l; echo "exit=$?"
0
exit=1
```

Счётчик вывелся, но конвейер вернул 1, потому что `grep` не нашёл совпадений. Под `set -e` это завершит скрипт.

### `gensub` и `asort` в mawk

```console
$ echo 'x y' | awk '{print gensub(/x/,"z","g")}'
awk: line 2: function gensub never defined
$ echo 3 1 2 | awk '{n=split($0,a," "); asort(a); print a[1]}'
awk: line 2: function asort never defined
```

Это расширения gawk. Для переносимости используйте `sub`/`gsub` и `sort`, либо установите `gawk`.

### Сортировка зависит от локали

```console
$ printf 'b\nA\na\nB\n' | LC_ALL=C sort
A
B
a
b
$ printf 'b\nA\na\nB\n' | LC_ALL=en_US.UTF-8 sort
a
A
b
B
```

В скриптах, где важна воспроизводимость, задавайте `LC_ALL=C`.

## Компромиссы и альтернативы

- **Пайпы или скрипт на Python:** пайпы быстрее писать, скрипт проще тестировать и расширять.
- **`awk` или `jq`/`mlr`:** для JSON и структурированных данных `jq` надёжнее, для CSV с кавычками — специализированные парсеры.
- **`grep` или ripgrep (`rg`):** `rg` быстрее по деревьям кода и учитывает `.gitignore`.
- **mawk или gawk:** mawk быстр и мал, gawk богаче функциями.

## Вопросы с собеседований

<details><summary>1. Что делает `grep -q` и зачем он нужен?</summary>

Не печатает ничего, только возвращает код выхода (0 — есть совпадение). Используется в `if`.

→ [Основы](basics.ru.md#grep-найти-строки)

</details>

<details><summary>2. Чем коды выхода `grep` 1 и 2 отличаются?</summary>

1 — совпадений нет, 2 — ошибка (например, нет файла). Совпадений нет — это не сбой.

→ [Основы](basics.ru.md#grep-найти-строки)

</details>

<details><summary>3. Почему `sort | uniq`, а не просто `uniq`?</summary>

`uniq` схлопывает только соседние строки; на несортированном входе одинаковые строки остаются.

→ [Основы](basics.ru.md#cut-sort-uniq-нарезать-и-посчитать)

</details>

<details><summary>4. Почему `sort` ставит `100` перед `9`?</summary>

По умолчанию сортировка лексикографическая; для чисел нужен `sort -n`.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>5. Как найти топ IP-адресов в логе?</summary>

`cut -d' ' -f1 log | sort | uniq -c | sort -rn | head`.

→ [Основы](basics.ru.md#пайпы-и-цепочки)

</details>

<details><summary>6. Что делает `sed -n '2,3p'`?</summary>

Печатает только строки 2–3: `-n` отключает автовывод, `p` печатает выбранное.

→ [Продвинутый](advanced.ru.md#sed-править-поток)

</details>

<details><summary>7. Как заменить в файле на месте и сохранить копию?</summary>

`sed -i.bak 's/a/b/' файл` — копия `файл.bak`.

→ [Продвинутый](advanced.ru.md#sed-править-поток)

</details>

<details><summary>8. Что значит `NR>1` в `awk`?</summary>

Номер строки больше 1, то есть пропуск заголовка.

→ [Продвинутый](advanced.ru.md#awk-поля-и-вычисления)

</details>

<details><summary>9. Зачем `find -print0 | xargs -0`?</summary>

Нулевой байт — единственный символ, который не встречается в имени файла; пробелы и переводы строк не ломают аргументы.

→ [Продвинутый](advanced.ru.md#xargs-из-входа-в-аргументы)

</details>

<details><summary>10. Что вернёт `jq '.missing'`, если поля нет?</summary>

`null`; код выхода 0. Для проверки используйте `jq -e`.

→ [Продвинутый](advanced.ru.md#jq-json)

</details>

<details><summary>11. Почему `grep a+` ничего не находит в `aab`?</summary>

В базовом синтаксисе (BRE) `+` — обычный символ; нужен `-E` или `\+` (расширение GNU).

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>12. Что произойдёт при `sort f > f`?</summary>

Оболочка усекает `f` до запуска `sort`, файл станет пустым. Используйте `sort -o f f` или временный файл.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>13. Что делает `true | xargs echo run` без `-r`?</summary>

GNU `xargs` запускает команду один раз без аргументов и печатает `run`; `-r` отключает это.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Почему сценарий не падает на `false | true`?</summary>

Код конвейера — код последней команды; `set -o pipefail` возвращает код первой упавшей.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>15. Почему результат `sort` отличается на разных машинах?</summary>

Порядок зависит от локали: в `C` заглавные раньше строчных, в `en_US.UTF-8` — нет. Для воспроизводимости `LC_ALL=C`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>16. Чем `grep -c` отличается от `grep -o | wc -l`?</summary>

`-c` считает строки, `-o | wc -l` — вхождения.

→ [Экспертный](expert.ru.md#подвохи)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)

## Источники

- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [GNU sed manual](https://www.gnu.org/software/sed/manual/sed.html)
- [mawk(1) — Debian manpage](https://manpages.debian.org/mawk)
- [jq 1.8 manual](https://jqlang.org/manual/)
- [POSIX: Shell Command Language — Pipelines](https://pubs.opengroup.org/onlinepubs/9799919799/utilities/V3_chap02.html#tag_19_09_02)
