---
title: "Квиз: 02 · client-go"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · client-go

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как распознать «объект не найден»?

- A) сравнить строку
- B) `apierrors.IsNotFound`
- C) `errors.Is(err, io.EOF)`
- D) проверить `nil` объект

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что кладут в очередь контроллера?

<details>
<summary>Ответ</summary>


Ключ объекта. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `Lister` читает из:

- A) API-сервера
- B) локального кэша
- C) etcd
- D) файла

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Один ключ добавлен трижды до обработки. Сколько задач?

<details>
<summary>Ответ</summary>


Одна. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Где читать объект при `RetryOnConflict`?

<details>
<summary>Ответ</summary>


Внутри повторяемой функции. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Для чего `DeletedFinalStateUnknown`?

<details>
<summary>Ответ</summary>


Удаление замечено после разрыва, точное последнее состояние неизвестно. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что не проверит fake-клиент?

<details>
<summary>Ответ</summary>


Схему и admission. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Период resync:

- A) заново выполняет list на сервере
- B) повторно доставляет объекты из кэша
- C) очищает очередь
- D) перезапускает watch

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Изменение объекта, полученного из `Lister`:

<details>
<summary>Ответ</summary>


Портит общий кэш; нужна копия. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Могут ли два воркера одновременно обрабатывать один ключ?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
