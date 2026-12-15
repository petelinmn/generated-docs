---
title: "Безопасность Kubernetes: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Безопасность Kubernetes: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Pod Security Admission

Встроенный контроллер применяет профили по меткам пространства имён: режимы `enforce` (отклонять), `audit` (записывать) и `warn` (предупреждать). Типичный путь внедрения: сначала `warn`/`audit` с `restricted`, исправить нарушения, затем `enforce`.

## Admission control

Контроллеры допуска проверяют и меняют объекты до записи в etcd. Движки политик (Kyverno, OPA Gatekeeper) выражают правила как код: запрет `latest`, обязательные лимиты, образы только из своего реестра, подпись образов ([цепочка поставок](../09-supply-chain-and-artifacts/overview.ru.md)). Те же правила проверяют в CI до применения ([IaC](../08-iac-security/overview.ru.md)).

## RBAC на практике

- Не использовать `cluster-admin` и `system:masters` для повседневной работы.
- Опасные права: `secrets` (чтение), `pods/exec`, `create pods`, `escalate`/`bind`, wildcard. Модель находит их автоматически:

```text
god -> ['god: wildcard in rule', 'god: reads secrets']
```

- Регулярно пересматривайте привязки; у ServiceAccount по умолчанию прав быть не должно.

## Секреты

Включите шифрование в etcd (провайдер шифрования) или используйте внешнее хранилище ([секреты](../04-secrets-management/overview.ru.md)); ограничьте чтение Secret через RBAC; не кладите секреты в переменные окружения без необходимости.

## Сеть и узлы

- NetworkPolicy: запрет по умолчанию в каждом пространстве имён, исходящий трафик — тоже.
- Доступ к API сервера ограничен сетью, kubelet требует аутентификации.
- Узлы усилены ([усиление хоста](../02-host-hardening/overview.ru.md)); проверка по CIS Kubernetes Benchmark (kube-bench).

## Обнаружение

Аудит API-сервера и события времени выполнения (Falco) отправляют в мониторинг ([обнаружение](../11-detection-and-monitoring/overview.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
