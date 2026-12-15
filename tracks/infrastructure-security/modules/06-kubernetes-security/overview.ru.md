---
title: "Безопасность Kubernetes"
lang: ru
track: infrastructure-security
kind: module
doc: overview
slug: 06-kubernetes-security
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Безопасность Kubernetes

🌐 **Русский** · [English](overview.en.md)

## Коротко

Безопасность Kubernetes строится на нескольких уровнях: кто имеет доступ к API (аутентификация и RBAC), что могут делать Pod'ы (Pod Security Standards и `securityContext`), какой трафик разрешён (NetworkPolicy), что попадёт в кластер (admission control) и как хранятся секреты. Каждый уровень по умолчанию открыт: нужно явно закрывать.

## Ключевые идеи

- RBAC: роли выдают только нужные глаголы на нужные ресурсы; wildcard `*` — запрещён.
- У каждого приложения своя ServiceAccount; токен монтируется, только если нужен.
- Pod Security Standards: профили privileged, baseline, restricted; цель — restricted.
- `securityContext`: не root, без повышения прав, `drop: ALL`, seccomp RuntimeDefault, файловая система только для чтения.
- NetworkPolicy: сначала «запретить всё», затем явные разрешения.
- Admission control проверяет и меняет объекты до записи: политики, образы, ограничения.
- Секреты Kubernetes по умолчанию не зашифрованы в etcd: нужно шифрование или внешнее хранилище.

## Минимальный пример

```bash
kubeconform -strict -summary pod.yaml
```

```text
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

## Когда применять, а когда нет

- ✅ Любой кластер с несколькими командами или внешним трафиком.
- ✅ Проверка манифестов в CI до применения.
- ❌ Выдавать `cluster-admin` приложениям и людям «для удобства».
- ❌ Полагаться на то, что внутри кластера «все свои».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | RBAC, ServiceAccount, Pod Security, securityContext |
| [2. Продвинутая](advanced.ru.md) | NetworkPolicy, admission control, секреты |
| [3. Экспертная](expert.ru.md) | модель проверки манифестов, подвохи, чек-лист |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: безопасность контейнеров](../05-container-security/overview.ru.md)
- [Следующий модуль: безопасность облака](../07-cloud-security/overview.ru.md)
- [Kubernetes: пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Kubernetes: безопасность](../../../kubernetes/modules/17-security/overview.ru.md)
- [Идентичность: авторизация](../../../identity/modules/05-authorization-models/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
