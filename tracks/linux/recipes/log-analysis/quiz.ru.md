---
title: "Квиз: Анализ логов"
lang: ru
track: linux
kind: recipe
doc: quiz
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Квиз: Анализ логов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `uniq -c`?

- A) Сжимает файл
- B) Считает подряд идущие одинаковые строки
- C) Считает все уникальные в любом порядке
- D) Удаляет пустые

<details><summary>Ответ</summary>

**B.** Поэтому перед ним `sort`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что печатает `awk '{print $1}'`?

- A) Первый символ
- B) Имя файла
- C) Первое поле каждой строки
- D) Первую строку

<details><summary>Ответ</summary>

**C.** Поля разделяются пробелами.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как отсортировать по убыванию числа?

- A) `sort -r`
- B) `sort -d`
- C) `uniq -r`
- D) `sort -rn`

<details><summary>Ответ</summary>

**D.** `-n` — числовое сравнение.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как посмотреть логи одного сервиса systemd?

- A) `journalctl -u имя`
- B) `dmesg -u`
- C) `cat /var/log/имя` всегда
- D) `systemctl logs`

<details><summary>Ответ</summary>

**A.** stdout сервисов идёт в журнал.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 p95 = 300 мс означает:

- A) Максимум 300 мс
- B) 95% запросов не дольше 300 мс
- C) Средняя 300 мс
- D) 95 запросов по 300 мс

<details><summary>Ответ</summary>

**B.** Остальные 5% медленнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Ошибки «user 1 not found» и «user 2 not found» считаются раздельно. Решение?

- A) `uniq -i`
- B) `grep -w`
- C) Заменить числа на метку перед группировкой
- D) `sort -n`

<details><summary>Ответ</summary>

**C.** `sed -E 's/[0-9]+/N/g'`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `tail -f app.log | grep X | tee out` не показывает строки вовремя. Причина?

- A) tail медленный
- B) tee теряет строки
- C) Диск полон
- D) grep буферизует вывод в конвейер

<details><summary>Ответ</summary>

**D.** `--line-buffered`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как прочитать вместе `app.log` и `app.log.1.gz`?

- A) `zcat -f app.log app.log.1.gz`
- B) `cat *`
- C) `gzip app.log`
- D) `head -z`

<details><summary>Ответ</summary>

**A.** `cat` выведет двоичные данные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Поля после User-Agent «съехали». Почему?

- A) Ротация
- B) Внутри значения есть пробелы
- C) awk ограничен 10 полями
- D) Кодировка

<details><summary>Ответ</summary>

**B.** Разбирайте по кавычкам или используйте JSON-логи.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `sort` выдал `100 25 9`?

- A) Ошибка локали всегда
- B) Нужен `uniq`
- C) Сравнение строковое
- D) Это обратная сортировка

<details><summary>Ответ</summary>

**C.** Используйте `-n`.
→ [Экспертная теория](expert.ru.md)

</details>
