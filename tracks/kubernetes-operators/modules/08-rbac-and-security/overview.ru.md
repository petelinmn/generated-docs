---
title: "08 · Права и безопасность"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 08-rbac-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 08 · Права и безопасность

🌐 **Русский** · [English](overview.en.md)

> Оператор работает от имени служебной учётной записи и делает только то, что ей разрешено. Чем меньше прав, тем меньше вреда от ошибки или взлома.

## Коротко

Модуль разбирает права RBAC для оператора, маркеры, из которых они генерируются, проверку прав и запуск контейнера без root.

## Ключевые идеи

- Права перечисляют ровно те глаголы, которые вызывает код.
- Роль генерируется из маркеров `+kubebuilder:rbac` рядом с кодом.
- `kubectl auth can-i --as=…` проверяет права до развёртывания.
- Кто создаёт Pod, тот может получить права любой учётной записи того же пространства имён.
- Контейнер оператора проходит профиль `restricted`.

## Минимальный пример

```bash
SA=system:serviceaccount:teashop-system:teashop-controller-manager
check() { printf '%-56s %s\n' "$*" "$(kubectl auth can-i "$@" --as=$SA -n default 2>/dev/null)"; }
check create deployments.apps
check delete deployments.apps
check get secrets
check update teashops.shop.example.com
check patch teashops.shop.example.com --subresource=status
```

```text
create deployments.apps                                  yes
delete deployments.apps                                  no
get secrets                                              no
update teashops.shop.example.com                         no
patch teashops.shop.example.com --subresource=status     yes
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| оператор обслуживает весь кластер | `ClusterRole` и `ClusterRoleBinding` |
| оператор одной команды | `Role` в её пространстве имён и ограниченный кэш |
| разработка на своей машине | права администратора, но с проверкой через `--as` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маркеры прав, проверка, контейнер без root |
| [2. Продвинутая теория](advanced.ru.md) | одно пространство имён, скрытые пути к правам, секреты |
| [3. Экспертная теория](expert.ru.md) | вызовы и глаголы, настройки контейнера, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 08-rbac-and-security level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 08-rbac-and-security level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [Пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)
- [12 · Поставка и обновление (Kubernetes operators)](../12-delivery/overview.ru.md)
