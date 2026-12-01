---
title: "Квиз: файлы и потоки"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Квиз: файлы и потоки

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как читать лог на 5 ГБ?

<details><summary>Ответ</summary>

По строкам: `File.ReadLinesAsync`. `ReadAllText` потребовал бы всю память разом. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что значит `Read`, вернувший 0?

<details><summary>Ответ</summary>

Конец потока (при ненулевом буфере). Это сигнал конца, а не ошибка. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найдите ошибку: `stream.Read(buffer, 0, 100); Process(buffer);`

<details><summary>Ответ</summary>

Прочитано может быть меньше 100 байт. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему после записи в `MemoryStream` чтение пустое?

<details><summary>Ответ</summary>

Позиция в конце. Чтение начинается с текущей позиции. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `Path.Combine("uploads", "/tmp/x")` вернёт?

<details><summary>Ответ</summary>

`/tmp/x`: абсолютная часть отбрасывает предыдущие. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем временный файл рядом с целевым?

<details><summary>Ответ</summary>

Чтобы замена была переименованием в пределах тома. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Когда читать результат `GZipStream`?

<details><summary>Ответ</summary>

После его освобождения. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что делает `CreateNew` с существующим файлом?

<details><summary>Ответ</summary>

Бросает `IOException`. Он гарантирует, что файл новый. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Гарантирует ли `Flush()` сохранность при отключении питания?

<details><summary>Ответ</summary>

Нет. Данные могут оставаться в кэше ОС. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `File.Delete` несуществующего файла в существующей папке?

<details><summary>Ответ</summary>

Ничего не происходит. Отсутствие файла не считается ошибкой. → [Экспертная теория](expert.ru.md)

</details>
