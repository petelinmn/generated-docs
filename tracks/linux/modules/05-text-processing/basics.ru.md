---
title: "Обработка текста: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Обработка текста: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы shell](../03-shell-basics/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04`: GNU grep 3.12, GNU sed 4.9, **mawk** 1.3.4 (это `awk` по умолчанию), `sort`/`cut`/`uniq` из uutils coreutils 0.10, jq 1.8.1 (`apt-get install -y jq`).

> ⚠️ Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`.

Подготовка (используется во всех примерах):

```bash
mkdir -p /lab && cd /lab
cat > access.log <<'EOF'
10.0.0.1 GET /index.html 200 512
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
10.0.0.3 GET /index.html 200 512
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
EOF
cat > users.csv <<'EOF'
name,dept,salary
ann,dev,100
bob,ops,80
cid,dev,120
dan,ops,90
EOF
```

## grep: найти строки

```console
$ grep -c GET access.log
5
$ grep -n 404 access.log
6:10.0.0.1 GET /missing 404 0
$ grep -v GET access.log
10.0.0.1 POST /api/login 401 128
$ grep -E " (401|404|500) " access.log
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
$ grep -o "^[0-9.]*" access.log | head -2
10.0.0.1
10.0.0.2
```

| Флаг | Смысл |
|---|---|
| `-c` | число подходящих строк |
| `-n` | номера строк |
| `-v` | инвертировать |
| `-i` | без учёта регистра |
| `-E` | расширенные регулярные выражения (`+`, `?`, `|`, `()`) |
| `-o` | печатать только совпадения |
| `-r` | рекурсивно по каталогу |
| `-q` | молча, только код выхода |

Код выхода: `0` — нашёл, `1` — не нашёл, `2` — ошибка (например, нет файла). Поэтому `if grep -q GET access.log; then …` работает без вывода.

## cut, sort, uniq: нарезать и посчитать

```console
$ cut -d, -f1,3 users.csv
name,salary
ann,100
bob,80
cid,120
dan,90
$ cut -d' ' -f1 access.log | sort | uniq -c
      3 10.0.0.1
      2 10.0.0.2
      1 10.0.0.3
$ cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
      3 10.0.0.1
$ sort -t, -k3 -n -r users.csv | head -2
cid,dev,120
ann,dev,100
```

- `cut -d РАЗДЕЛИТЕЛЬ -f ПОЛЯ` берёт поля, `-c` — символы.
- `uniq` схлопывает **только соседние** одинаковые строки, поэтому перед ним нужен `sort`.
- `sort -n` — числовая сортировка, `-r` — обратный порядок, `-t` — разделитель, `-k` — ключ.

## Пайпы и цепочки

Выход одной команды становится входом следующей. Цепочка `cut | sort | uniq -c | sort -rn | head` отвечает на вопрос «кто чаще всех» для любого столбца.

## Типичные ошибки новичков

- ❌ `sort` без `-n` для чисел: `100` встанет перед `9` → ✅ `sort -n`.
- ❌ `uniq` без `sort` → ✅ `sort | uniq`.
- ❌ `grep a+` без `-E` → ✅ `grep -E 'a+'`.
- ❌ Читать код выхода `grep` как «ошибка»: `1` значит «нет совпадений» → ✅ различайте 1 и 2.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Основы shell](../03-shell-basics/basics.ru.md)

## Источники

- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [GNU coreutils: cut, sort, uniq](https://www.gnu.org/software/coreutils/manual/html_node/index.html)
- [uutils coreutils](https://uutils.github.io/coreutils/docs/)
