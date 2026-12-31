---
title: "Упражнения: 10 · Вебхуки и версии API"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Вебхуки и версии API

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Выбор средства

**Задача:** выберите средство: а) `replicas` нельзя уменьшать больше чем вдвое за раз; б) все Deployment компании имеют метку `team`; в) образ существует в реестре.

<details>
<summary>Решение</summary>


а) правило CEL в CRD с `oldSelf`; б) `ValidatingAdmissionPolicy`: тип чужой, хватает самого объекта; в) внешний запрос возможен только в вебхуке, но он замедлит запись и сделает её зависимой от реестра. Лучше проверить в `Reconcile` и сообщить условием.


</details>

## 2. Преобразование без потерь

**Задача:** измените `v2`, чтобы все три образа из [продвинутой теории](advanced.ru.md) проходили круг без изменений, а отпечаток `sha256` не попадал в `tag`.

<details>
<summary>Подсказка</summary>


Отдельное необязательное поле для отпечатка и необязательный тег.


</details>

<details>
<summary>Решение</summary>


Добавить `Digest string` (`json:"digest,omitempty"`) и сделать `Tag` необязательным. В `V1ToV2`: если в строке есть `@`, часть после неё — `Digest`, остальное разбирается как раньше, а пустой тег остаётся пустым. В `V2ToV1` собирать `repository[:tag][@digest]`. Закрепить это тестом круга.


</details>

## 3. Удаление с проверкой

**Задача:** запретите удалять магазин с аннотацией `shop.example.com/protected: "true"`.

<details>
<summary>Подсказка</summary>


Метод уже есть, но сервер его не вызывает.


</details>

<details>
<summary>Решение</summary>


В маркере проверяющего вебхука указать `verbs=create;delete`, а в `ValidateDelete` вернуть ошибку, если `shop.Annotations["shop.example.com/protected"] == "true"`. Без кода то же делает `ValidatingAdmissionPolicy` с операцией `DELETE` и выражением над `oldObject`: при удалении `object` пуст.


</details>
