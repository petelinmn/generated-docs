---
title: "Квиз: 09 · Тестирование операторов"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Тестирование операторов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем проверить, что CRD отклоняет 99 реплик?

- A) тестом функции `readyCondition`
- B) подставным клиентом
- C) envtest
- D) перехватчиком

<details>
<summary>Ответ</summary>


**C.** Схему проверяет API-сервер; подставной клиент её не читает. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему в envtest Deployment никогда не станет готовым сам?

<details>
<summary>Ответ</summary>


Там нет контроллера Deployment и узлов; статус записывает тест. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как изобразить отказ сервера при создании Deployment?

<details>
<summary>Ответ</summary>


`WithInterceptorFuncs` с функцией `Create`, возвращающей ошибку. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем плох `time.Sleep` в тесте оператора?

<details>
<summary>Ответ</summary>


Слишком короткая пауза даёт случайные падения, длинная замедляет каждый запуск. Нужен опрос с тайм-аутом. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Тест с подставным клиентом получает `not found` при записи статуса. Почему?

<details>
<summary>Ответ</summary>


Не вызван `WithStatusSubresource` для этого типа. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Второй тест в пакете падает с `controller with name teashop already exists`. Что делать?

<details>
<summary>Ответ</summary>


Включить `SkipNameValidation` или использовать один менеджер на пакет. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему забытый маркер RBAC не ломает envtest?

<details>
<summary>Ответ</summary>


Клиент по умолчанию — администратор; нужен отдельный пользователь с ролью оператора. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему не стоит удалять пространство имён после теста в envtest?

<details>
<summary>Ответ</summary>


Оно застрянет в `Terminating`: контроллера, который его очищает, нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Функция опроса вернула `false, NotFound`. Что сделает опрос?

<details>
<summary>Ответ</summary>


Прекратится с этой ошибкой; чтобы ждать дальше, верните `false, nil`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен `UseExistingCluster`?

<details>
<summary>Ответ</summary>


Тесты создают и меняют объекты в текущем кластере, который может быть рабочим. → [Экспертная теория](expert.ru.md)


</details>
