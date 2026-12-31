---
title: "Квиз: 12 · Версионирование и эволюция"
lang: ru
track: rest
kind: module
doc: quiz
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Версионирование и эволюция

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого совместимо?

- A) переименовать поле
- B) добавить необязательное поле в ответ
- C) сменить тип поля
- D) сделать параметр обязательным

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает `Sunset`?

<details><summary>Ответ</summary>

После этой даты ресурс может перестать отвечать. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что напечатает `strict` из базовой теории на ответе с лишним полем?

<details><summary>Ответ</summary>

`strict failed: Product.__init__() got an unexpected keyword argument 'status'` → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что объявляет `Deprecation: @1798761600`?

- A) срок кэша
- B) момент, с которого ресурс устарел
- C) номер версии
- D) дату выпуска

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Выберите ломающие изменения запроса

- [ ] A) новое обязательное поле
- [ ] B) новое необязательное поле
- [ ] C) сузить `enum`
- [ ] D) расширить `enum`

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Три шага удаления поля без новой версии?

<details><summary>Ответ</summary>

Расширить, перевести клиентов, сжать. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой код отвечать после отключения ресурса?

<details><summary>Ответ</summary>

`410 Gone`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```text
v1.1: field "weight" now means grams (was: ounces)
```

<details><summary>Ответ</summary>

Смена смысла при том же имени ломает клиентов незаметно. Нужно новое поле. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Размер страницы по умолчанию изменён со 100 на 20. Это ломающее изменение?

<details><summary>Ответ</summary>

Да для клиентов, рассчитывающих получить всё сразу. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `Deprecation` и `Sunset` записаны по-разному?

<details><summary>Ответ</summary>

Первое — структурированное поле типа Date, второе — более раннее поле с HTTP-датой. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как вывести из эксплуатации версию, которой пользуются чужие старые приложения?

<details><summary>Ключевые пункты ответа</summary>

- Долгий срок и заголовки.
- Метрики по клиентам и прямые уведомления.
- Плановые короткие отключения.
- Механизм принудительного обновления приложений.

</details>
