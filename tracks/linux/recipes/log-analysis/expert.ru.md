---
title: "Анализ логов: экспертная теория"
lang: ru
track: linux
kind: recipe
doc: expert
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Анализ логов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник приёмов

| Задача | Команда |
|---|---|
| Контекст вокруг ошибки | `grep -B5 -A10 'ERROR'` |
| Первое появление | `grep -m1 -n 'ERROR'` |
| Следить за новыми строками | `tail -F app.log \| grep --line-buffered ERROR` |
| Диапазон по времени | `awk '/10:30/,/10:45/'` |
| Уникальные значения | `sort -u`, `awk '!seen[$0]++'` |
| Сумма поля | `awk '{s+=$N} END {print s}'` |
| Два файла: есть в A, нет в B | `comm -23 <(sort A) <(sort B)` |
| Параллельно по многим файлам | `find … -print0 \| xargs -0 -P4 zgrep` |
| Быстрее на больших файлах | `LC_ALL=C grep -F` |

`tail -F` продолжает следить после ротации файла, `-f` — нет.

> ⚠️ Проверить: приёмы со слежением, `comm`, `xargs -P` и `LC_ALL=C` приведены по документации и здесь не запускались.

## Многострочные записи

Стек вызовов занимает несколько строк; построчный `grep` теряет их. `awk` может запоминать, к какой записи относится строка:

```console
$ printf '%s\n' '10:00 ERROR boom' '  at A.run()' '  at B.call()' '10:01 INFO ok' > trace.log
$ grep -c ERROR trace.log
1
$ awk '/^[0-9]/ {p = /ERROR/} p' trace.log
10:00 ERROR boom
  at A.run()
  at B.call()
```

## Подвохи

- **`uniq` объединяет только соседние строки** — сначала `sort`.
- **`sort` без `-n`** сравнивает как строки:

```console
$ printf '%s\n' 100 9 25 > n.txt
$ sort n.txt | tr '\n' ' '; echo
100 25 9 
$ sort -n n.txt | tr '\n' ' '; echo
9 25 100 
```

- **`grep` в конвейере буферизует вывод** при слежении — `--line-buffered`.
- **Поля `awk` сдвигаются**, если в формате лога пробелы внутри значений (User-Agent).
- **Часовые пояса:** лог в UTC, а вы спрашиваете по местному времени.
- **Логи содержат персональные данные:** не копируйте их бездумно.

## Масштаб

Когда файлов и машин много, ручной разбор не масштабируется: нужны структурированные (JSON) логи с `trace_id`, централизованный сбор, индексы, дашборды и оповещения по метрикам. Ротацию настраивают `logrotate` или лимиты journald, чтобы логи не заполнили диск.

## Вопросы с собеседований

<details><summary>1. Как получить топ значений поля?</summary>

`sort | uniq -c | sort -rn | head`.

→ [основы](basics.ru.md#кто-чаще-всего)

</details>

<details><summary>2. Как отобрать ошибки сервера?</summary>

`awk '$9 >= 500'`.

→ [основы](basics.ru.md#коды-ответов)

</details>

<details><summary>3. Как найти, когда начался сбой?</summary>

Сгруппировать ошибки по интервалам времени.

→ [основы](basics.ru.md#когда-началось)

</details>

<details><summary>4. Признак подбора пароля?</summary>

Много 401 на вход с одного адреса.

→ [основы](basics.ru.md#подозрительный-клиент)

</details>

<details><summary>5. Почему перцентили лучше среднего?</summary>

Среднее скрывает редкие медленные запросы.

→ [продвинутая](advanced.ru.md#задержки)

</details>

<details><summary>6. Как искать в `.gz`?</summary>

`zgrep`, `zcat -f`.

→ [продвинутая](advanced.ru.md#сжатые-и-ротированные-логи)

</details>

<details><summary>7. Зачем нормализовать сообщения?</summary>

Чтобы одинаковые ошибки группировались вместе.

→ [продвинутая](advanced.ru.md#группировка-похожих-сообщений)

</details>

<details><summary>8. Как показать только ошибки из журнала?</summary>

`journalctl -p err`.

→ [продвинутая](advanced.ru.md#journalctl)

</details>

<details><summary>9. Почему `grep ERROR` теряет стек?</summary>

Он работает построчно.

→ [эксперт](expert.ru.md#многострочные-записи)

</details>

<details><summary>10. Зачем `sort` перед `uniq`?</summary>

`uniq` объединяет только соседние строки.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>11. Чем `tail -F` отличается от `-f`?</summary>

Переоткрывает файл после ротации.

→ [эксперт](expert.ru.md#справочник-приёмов)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [jq](../../tools/jq/overview.ru.md)
- [ripgrep](../../tools/ripgrep/overview.ru.md)
- [15 · Производительность и диагностика](../../modules/15-performance-troubleshooting/overview.ru.md)

## Источники

- [GNU awk manual](https://www.gnu.org/software/gawk/manual/gawk.html)
- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [sort invocation](https://www.gnu.org/software/coreutils/manual/html_node/sort-invocation.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
- [jq manual](https://jqlang.org/manual/)
