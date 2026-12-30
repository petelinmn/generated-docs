---
title: "Квиз: 03 · Свои ресурсы"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Свои ресурсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает CRD?

- A) запускает контроллер
- B) добавляет новый тип в API
- C) создаёт поды
- D) хранит секреты

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где выполняются проверки схемы?

<details>
<summary>Ответ</summary>


На API-сервере, до сохранения. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Поле не задано, в схеме есть `default`:

<details>
<summary>Ответ</summary>


Сервер подставит значение. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Изменение `status` обычным patch при включённом подресурсе:

- A) применится
- B) игнорируется
- C) удалит объект
- D) увеличит `generation`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как запретить менять поле?

<details>
<summary>Ответ</summary>


CEL: `self == oldSelf`. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Сколько версий CRD может быть storage?

<details>
<summary>Ответ</summary>


Ровно одна. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что меняет `strategy: None`?

<details>
<summary>Ответ</summary>


Только `apiVersion`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Неизвестное поле при `--validate=ignore`:

<details>
<summary>Ответ</summary>


Отсекается молча. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Удаление CRD:

<details>
<summary>Ответ</summary>


Удаляет все объекты типа. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем `maxItems` рядом с правилом CEL над списком?

<details>
<summary>Ответ</summary>


Ограничить оценку стоимости правила. → [Экспертная теория](expert.ru.md)


</details>
