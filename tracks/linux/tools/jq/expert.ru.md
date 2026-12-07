---
title: "jq: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# jq: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Группа | Функции |
|---|---|
| Типы | `type`, `tostring`, `tonumber`, `arrays`, `objects`, `strings`, `numbers` |
| Объекты | `keys`, `has`, `to_entries`, `from_entries`, `with_entries`, `paths`, `getpath` |
| Массивы | `length`, `add`, `sort_by`, `group_by`, `unique_by`, `min_by`, `max_by`, `flatten`, `reverse`, `first`, `last`, `limit`, `index` |
| Строки | `split`, `join`, `test`, `match`, `capture`, `sub`, `gsub`, `ascii_downcase`, `ltrimstr`, `startswith` |
| Поток | `..`, `recurse`, `walk`, `reduce`, `foreach`, `inputs` |
| Управление | `if-then-elif-else-end`, `and`, `or`, `not`, `try-catch`, `?`, `def`, `as $x` |
| Даты | `now`, `todate`, `fromdate`, `strftime` |
| Опции | `-r`, `-j`, `-c`, `-S`, `-n`, `-s`, `-R`, `-e`, `-f`, `--arg`, `--argjson`, `--slurpfile`, `--rawfile`, `--stream`, `--indent`, `--tab` |

> ⚠️ Проверить: таблица — по руководству jq; запуском проверены конструкции из примеров.

## Свёртка и свои функции

```console
$ jq -c 'reduce .orders[] as $o ({}; .[$o.user] += 1)' orders.json
{"ann":2,"bob":1}
$ jq -c '[paths(numbers)] | length' orders.json
11
$ jq -c 'def total: map(.qty * .price) | add; .orders[] | [.id, (.items | total)]' orders.json
[1,20]
[2,25]
[3,55]
```

## Логи и большие входы

`-R` читает строки как текст; `fromjson?` пропускает испорченные; `-s` собирает все значения в массив.

```console
$ printf '%s\n' '{"level":"info","ms":12}' '{"level":"error","ms":350}' 'oops' '{"level":"error","ms":90}' > app.log
$ jq -R -r 'fromjson? | select(.level == "error") | .ms' app.log
350
90
$ jq -R 'fromjson? | .ms' app.log | jq -s '{count: length, max: max}'
{
  "count": 3,
  "max": 350
}
```

`-s` держит всё в памяти. Для больших файлов используйте `inputs` с `reduce` или `--stream`.

## Внутреннее устройство

jq компилирует программу в байт-код и выполняет её для каждого входного значения. Всё в нём — генераторы: выражение может вернуть несколько результатов, и операции вокруг применяются к каждому (поэтому `{a: .[]}` создаёт несколько объектов). Значения неизменяемы: `.a = 1` строит новый документ.

## Подвохи

**Большие числа:** исходная запись сохраняется, пока с числом не делают арифметику.

```console
$ echo '{"id": 12345678901234567890}' | jq .
{
  "id": 12345678901234567890
}
$ echo '{"id": 12345678901234567890}' | jq '.id + 0'
12345678901234567000
$ jq -n '0.1 + 0.2'
0.30000000000000004
```

- **`> файл` на вход же** обнулит файл раньше чтения.
- **`select` без `[ ]`** даёт поток, а не массив.
- **`.[]` по `null`** — ошибка; пишите `.items[]?`.
- **Двойные кавычки программы в оболочке** раскрывают `$`; используйте одинарные.
- **`group_by` и `unique` сортируют**, исходный порядок теряется.

## Альтернативы

- **yq** — то же для YAML.
- **gojq, jaq** — реализации на Go и Rust с небольшими отличиями.
- **JMESPath** (`aws --query`) — встроен в некоторые CLI.
- **Python** `json` — когда логика перестаёт читаться.

## Вопросы с собеседований

<details><summary>1. Что делает `-r`?</summary>

Печатает строки без кавычек.

→ [основы](basics.ru.md#пути)

</details>

<details><summary>2. Что значит `.[]`?</summary>

Выдать каждый элемент по отдельности.

→ [основы](basics.ru.md#массивы)

</details>

<details><summary>3. Как отфильтровать элементы?</summary>

`select(условие)`.

→ [основы](basics.ru.md#фильтрация)

</details>

<details><summary>4. Чем `map(f)` отличается от `.[] | f`?</summary>

`map` возвращает массив.

→ [основы](basics.ru.md#преобразование-и-суммы)

</details>

<details><summary>5. Как безопасно передать переменную оболочки?</summary>

`--arg` или `--argjson`.

→ [продвинутая](advanced.ru.md#параметры-из-оболочки)

</details>

<details><summary>6. Чем `=` отличается от `|=`?</summary>

`|=` вычисляет новое значение из старого.

→ [продвинутая](advanced.ru.md#изменение-документа)

</details>

<details><summary>7. Когда срабатывает `//`?</summary>

При `null`, `false` и отсутствии значения.

→ [продвинутая](advanced.ru.md#отсутствующие-значения-и-ошибки)

</details>

<details><summary>8. Как читать лог с испорченными строками?</summary>

`-R` и `fromjson?`.

→ [эксперт](expert.ru.md#логи-и-большие-входы)

</details>

<details><summary>9. Почему `{a: .[]}` даёт несколько объектов?</summary>

`.[]` — генератор, конструкция применяется к каждому результату.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Чем опасно `jq . f > f`?</summary>

Файл обнуляется до чтения.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)

## Источники

- [jq manual](https://jqlang.org/manual/)
- [jq FAQ](https://github.com/jqlang/jq/wiki/FAQ)
- [jq cookbook](https://github.com/jqlang/jq/wiki/Cookbook)
