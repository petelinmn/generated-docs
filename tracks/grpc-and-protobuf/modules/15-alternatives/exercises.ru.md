---
title: "Упражнения: альтернативы"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
status: draft
updated: 2026-12-16
---

# Упражнения: альтернативы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сжатие

Добавьте `gzip` к каждому размеру. Что изменится?

<details><summary>Подсказка</summary>

Повторы хорошо сжимаются.

</details>

<details><summary>Решение</summary>

```python
import gzip
len(gzip.compress(data))
```
Разрыв между форматами заметно сократится, особенно для JSON.

</details>

## 2. Выбор

Поток событий хранится годами и читается аналитикой. Что взять?

<details><summary>Подсказка</summary>

Эволюция схемы.

</details>

<details><summary>Решение</summary>

Avro (или protobuf) с реестром схем; для аналитики затем — колоночный формат.

</details>

## 3. Поле

Добавьте в `Reading` строку `unit` и оцените прирост protobuf.

<details><summary>Подсказка</summary>

Тег, длина, байты.

</details>

<details><summary>Решение</summary>

Для `"C"` — 3 байта на запись, то есть 3000 байт.

</details>
