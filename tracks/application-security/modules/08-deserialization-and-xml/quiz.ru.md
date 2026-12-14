---
title: "Квиз: десериализация и XML"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: десериализация и XML

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что из этого нельзя применять к чужим данным?

- A) `json.loads`
- B) `pickle.loads`
- C) `yaml.safe_load`
- D) разбор Protocol Buffers

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда выполнится функция из `__reduce__`?

<details><summary>Ответ</summary>

Во время `pickle.loads`, до того как программа увидит объект. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Кто должен выбирать тип восстанавливаемого объекта?

- A) входные данные
- B) программа
- C) клиент через заголовок
- D) DNS

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что такое XXE?

<details><summary>Ответ</summary>

Внешняя сущность в DTD, подставляющая файл или ответ адреса. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Найди опасную настройку

```csharp
var s = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = new XmlUrlResolver() };
```

<details><summary>Ответ</summary>

Обе части вместе: DTD разбирается, а внешние ресурсы загружаются. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что сделает `System.Text.Json` с неизвестным `$type`?

- A) создаст тип по имени
- B) проигнорирует
- C) бросит `JsonException`
- D) вернёт `null`

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какие лимиты нужны при разборе? Выбери все

- [ ] A) размер тела
- [ ] B) глубина вложенности
- [ ] C) расширение сущностей
- [ ] D) длина имени класса программы

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какое значение останется при `{"a":1,"a":2}` в `json.loads`?

<details><summary>Ответ</summary>

`2`, последнее. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что такое gadget chain?

<details><summary>Ответ</summary>

Цепочка уже имеющихся классов, выполняющая код при загрузке. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Делает ли HMAC `pickle` безопасным?

<details><summary>Ответ</summary>

Только пока ключ секретен и подписывает лишь доверенная сторона; утечка ключа даёт выполнение кода. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что выведет код?

```python
import json
try: json.loads("[" * 100000)
except RecursionError: print("RecursionError")
```

<details><summary>Ответ</summary>

```text
RecursionError
```

→ [Экспертная теория](expert.ru.md)

</details>
