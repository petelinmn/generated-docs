---
title: "Обработка текста: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-28
---

# Обработка текста: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Данные — из подготовки в базовой теории.

## sed: править поток

```console
$ sed 's/GET/get/' access.log | head -2
10.0.0.1 get /index.html 200 512
10.0.0.2 get /api/users 200 2048
$ sed -n '2,3p' access.log
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
$ sed '/401/d' access.log | wc -l
5
$ echo 'a/b' | sed 's#/#-#'
a-b
$ cp users.csv u2.csv; sed -i.bak 's/dev/eng/' u2.csv; cat u2.csv; ls u2.csv*
name,dept,salary
ann,eng,100
bob,ops,80
cid,eng,120
dan,ops,90
u2.csv
u2.csv.bak
```

- `s/шаблон/замена/флаги` — подстановка; флаг `g` заменяет все вхождения в строке; в замене `&` — всё совпадение.
- `-n` с командой `p` печатает только выбранные строки, `d` удаляет.
- Разделителем может быть любой символ (`s#/#-#`) — удобно для путей.
- `-i.bak` правит файл на месте и оставляет резервную копию. `-i` без суффикса копии не оставляет.

## awk: поля и вычисления

```console
$ awk '{print $1, $4}' access.log | head -3
10.0.0.1 200
10.0.0.2 200
10.0.0.1 401
$ awk '$4 >= 400' access.log
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
$ awk '{s+=$5} END {print s}' access.log
3264
$ awk -F, 'NR>1 {sum[$2]+=$3} END {for (d in sum) print d, sum[d]}' users.csv | sort
dev 220
ops 170
```

- Программа — набор `шаблон { действие }`. Без шаблона действие применяется к каждой строке, без действия — печатается строка.
- `$0` — вся строка, `$1…$NF` — поля, `NR` — номер строки, `NF` — число полей.
- `BEGIN` выполняется до входа, `END` — после; в `END` удобно печатать итоги.
- `-F,` задаёт разделитель полей; `NR>1` пропускает заголовок CSV.
- Ассоциативные массивы позволяют группировать: `sum[$2]+=$3`. Порядок обхода `for (k in a)` не определён — сортируйте вывод.

## xargs: из входа в аргументы

```console
$ printf 'a\nb\nc\n' | xargs -n1 echo item
item a
item b
item c
$ printf 'x\ny\n' | xargs -I{} echo 'got {}'
got x
got y
$ touch 'my file.txt'; ls *.txt | xargs ls -l | wc -l
ls: cannot access 'my': No such file or directory
ls: cannot access 'file.txt': No such file or directory
0
$ find . -name '*.txt' -print0 | xargs -0 ls
./my file.txt
```

`xargs` делит вход по пробелам и переводам строк, поэтому имя с пробелом ломается. Надёжная связка — `find -print0 | xargs -0`.

## jq: JSON

Подготовка: `d.json` содержит `{"users":[{"name":"ann","age":30,"tags":["a","b"]},{"name":"bob","age":25,"tags":[]}]}`.

```console
$ jq -r '.users[].name' d.json
ann
bob
$ jq '.users | map(.age) | add' d.json
55
$ jq '.users[] | select(.age > 26) | .name' d.json
"ann"
$ jq -c '.users[]' d.json
{"name":"ann","age":30,"tags":["a","b"]}
{"name":"bob","age":25,"tags":[]}
$ jq '.missing' d.json
null
```

- `.поле`, `.[]`, `|` (конвейер внутри jq), `select(условие)`, `map(…)`, `length`, `add`.
- `-r` печатает строки без кавычек, `-c` — по одному объекту в строке.
- Отсутствующее поле даёт `null`, а не ошибку.

## Лучшие практики

- Сначала `grep`/`awk` на маленьком куске (`head`), потом на всём файле.
- Для разделителей используйте `-F`/`-d` явно, а не полагайтесь на пробелы.
- Для JSON — `jq`, а не `grep` и `sed`.
- Выводите `sort` перед `uniq -c` и после него — для рейтинга.
- В скриптах включайте `set -o pipefail` (см. [подвохи](expert.ru.md#подвохи)).

## Частые ошибки

- ❌ `sed -i` без резервной копии на единственном экземпляре данных → ✅ `-i.bak` или работа с копией.
- ❌ `ls | xargs` для имён с пробелами → ✅ `find -print0 | xargs -0`.
- ❌ Считать, что порядок `for (k in a)` в `awk` стабилен → ✅ `| sort`.
- ❌ Парсить JSON через `grep` → ✅ `jq`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [GNU sed manual](https://www.gnu.org/software/sed/manual/sed.html)
- [The GNU Awk User's Guide](https://www.gnu.org/software/gawk/manual/gawk.html) (mawk поддерживает его подмножество)
- [jq 1.8 manual](https://jqlang.org/manual/)
- [xargs — GNU findutils](https://www.gnu.org/software/findutils/manual/html_node/find_html/xargs-options.html)
