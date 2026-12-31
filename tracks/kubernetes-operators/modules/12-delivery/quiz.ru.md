---
title: "Квиз: 12 · Поставка и обновление"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Поставка и обновление

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что обновлять первым?

- A) оператор
- B) CRD
- C) объекты пользователей
- D) порядок не важен

<details>
<summary>Ответ</summary>


**B.** Новый CRD принимает старые объекты, а новый оператор со старой схемой теряет новые поля. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему сервер не даёт удалить `v1` из CRD?

<details>
<summary>Ответ</summary>


Она есть в `status.storedVersions`: в etcd могут лежать объекты этой версии. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что случится с магазинами, если удалить CRD?

<details>
<summary>Ответ</summary>


Они будут удалены вместе с ним. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чарт держит CRD в папке `crds/`. Обновит ли его `helm upgrade`?

<details>
<summary>Ответ</summary>


Нет: Helm устанавливает эту папку только один раз. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем `CGO_ENABLED=0` при сборке?

<details>
<summary>Ответ</summary>


Программа не зависит от системных библиотек и работает в образе, где их нет. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В схему добавили обязательное поле. Метка на старый объект ставится, а `spec` не меняется. Почему?

<details>
<summary>Ответ</summary>


Сервер прощает нарушения в неизменённых частях; изменение `spec` проверяется полностью. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 После обновления оператора перезапустились все приложения. Что произошло?

<details>
<summary>Ответ</summary>


Новая версия иначе заполняет шаблон Pod, и каждый Deployment начал обновление. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем отпечаток образа лучше тега?

<details>
<summary>Ответ</summary>


Тег можно переписать, отпечаток указывает на неизменное содержимое. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Версии CRD различаются полями, а `conversion.strategy` — `None`. Что будет при чтении в другой версии?

<details>
<summary>Ответ</summary>


Сменится только `apiVersion`, а поля, неизвестные схеме, будут отброшены. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 После удаления `v1` команда `kubectl get menus` отвечает `404`, хотя объект есть. Почему?

<details>
<summary>Ответ</summary>


`kubectl` использует сохранённый список типов со старой версией; помогает полное имя с версией. → [Экспертная теория](expert.ru.md)


</details>
