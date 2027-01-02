---
title: "04 · Первый оператор"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 04-first-operator
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 04 · Первый оператор

🌐 **Русский** · [English](overview.en.md)

> **Оператор** — это CRD и контроллер, который приводит кластер к состоянию из ресурса. Kubebuilder создаёт заготовку проекта, разработчик описывает типы и пишет `Reconcile`.

## Коротко

Из ресурса `TeaShop` оператор делает Deployment, возвращает его в нужное состояние после чужих правок и переносит число готовых подов в `status`.

## Ключевые идеи

- Типы Go — источник CRD: схема порождается из полей и маркеров.
- `Reconcile` получает только имя объекта и сам читает состояние.
- `CreateOrUpdate` создаёт или приводит дочерний объект.
- `Owns` будит контроллер при изменении дочерних объектов.
- Права контроллера описывают маркерами.

## Минимальный пример

```bash
kubebuilder init --domain example.com --repo example.com/teashop
kubebuilder create api --group shop --version v1 --kind TeaShop --resource --controller
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| приложение с собственной логикой сопровождения | оператор |
| набор манифестов с параметрами | Helm или Kustomize |
| разовое действие | Job |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект Kubebuilder, типы, `Reconcile`, запуск |
| [2. Продвинутая теория](advanced.ru.md) | что делают менеджер и контроллер, `Owns`, права RBAC |
| [3. Экспертная теория](expert.ru.md) | маркеры, подвохи, вопросы, чек-лист |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 04-first-operator level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 04-first-operator level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Свои ресурсы](../03-custom-resources/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Go](../../../golang/overview.ru.md)
- [07 · Статус и события (Kubernetes operators)](../07-status-and-events/overview.ru.md)
- [09 · Тестирование операторов (Kubernetes operators)](../09-testing/overview.ru.md)
- [12 · Поставка и обновление (Kubernetes operators)](../12-delivery/overview.ru.md)
