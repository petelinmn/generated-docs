---
title: "Квиз: System.Text.Json"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Квиз: System.Text.Json

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выведет `JsonSerializer.Serialize(Status.Paid)` для перечисления без настроек?

<details><summary>Ответ</summary>

Число. Строки нужны только с конвертером. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Без настроек прочитается ли `{"id":5}` в свойство `Id`?

<details><summary>Ответ</summary>

Нет: регистр учитывается. Свойство останется равным 0. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сериализуются ли поля?

<details><summary>Ответ</summary>

Только с `IncludeFields` или `[JsonInclude]`. По умолчанию участвуют только свойства. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Найдите проблему: `new JsonSerializerOptions()` внутри цикла.

<details><summary>Ответ</summary>

Кэш метаданных строится заново. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как отклонить лишние поля?

<details><summary>Ответ</summary>

`UnmappedMemberHandling = Disallow`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как сохранить неизвестные поля?

<details><summary>Ответ</summary>

`[JsonExtensionData]`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что будет при неизвестном дискриминаторе?

<details><summary>Ответ</summary>

`JsonException`. Создавать неописанный тип нельзя. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Зачем `Clone()` у `JsonElement`?

<details><summary>Ответ</summary>

Чтобы пользоваться им после освобождения документа. Элемент ссылается на буфер документа. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что нужно для Native AOT?

<details><summary>Ответ</summary>

Генерация метаданных через `JsonSerializerContext`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Можно ли изменить настройки после первой сериализации?

<details><summary>Ответ</summary>

Нет, будет `InvalidOperationException`. Настройки замораживаются. → [Экспертная теория](expert.ru.md)

</details>
