---
title: "Безопасность Kubernetes: экспертная теория"
lang: ru
track: infrastructure-security
kind: module
doc: expert
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
versions: "Kubernetes 1.36 (kubectl client), kubeconform 0.8.0, Python 3.14, PyYAML"
status: draft
updated: 2026-12-15
---

# Безопасность Kubernetes: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Цепочка запроса к API.** Аутентификация (кто) → авторизация (RBAC: можно ли глагол над ресурсом) → admission (мутирующие, затем проверяющие контроллеры) → запись в etcd. Отказ на любом шаге прекращает запрос.

**RBAC.** Правила только разрешают (запретов нет); права суммируются по всем привязкам субъекта. `Role` действует в пространстве имён, `ClusterRole` — на весь кластер или, привязанная `RoleBinding`, в одном пространстве. Привязка (`roleRef`) неизменяема.

**ServiceAccount.** Идентичность Pod'а. Токен монтируется автоматически, если не отключить `automountServiceAccountToken: false` (как в примере); токены современных версий — ограниченные по времени и аудитории.

**securityContext.** Поля Pod'а (`runAsNonRoot`, `seccompProfile`) и контейнера (`allowPrivilegeEscalation`, `capabilities`, `readOnlyRootFilesystem`) настраивают механизмы ядра из [безопасности контейнеров](../05-container-security/expert.ru.md): `allowPrivilegeEscalation: false` включает `no_new_privs`.

**NetworkPolicy.** Аддитивна: политика `default-deny` с пустым `podSelector` выбирает все Pod'ы; дальнейшие политики только добавляют разрешения. Без поддержки CNI объект принимается, но не действует.

> ⚠️ Проверить: применение манифестов в кластере, Pod Security Admission, проверки `kubectl auth can-i`, Kyverno/OPA Gatekeeper и kube-bench не запускались: в тестовой среде нет кластера. Проверены схемы (kubeconform) и модель проверки манифестов. Имена меток Pod Security Admission и уровни сверьте с документацией Kubernetes.

## Справочник

| Объект/поле | Назначение | Рекомендация |
|---|---|---|
| `Role`/`ClusterRole` | набор прав | минимум, без `*` |
| `RoleBinding` | привязка субъекта | по пространству имён |
| `ServiceAccount` | идентичность Pod'а | отдельная, без токена, если API не нужен |
| `runAsNonRoot` | не root | `true` |
| `allowPrivilegeEscalation` | повышение прав | `false` |
| `capabilities.drop` | возможности | `[ALL]` |
| `seccompProfile` | фильтр системных вызовов | `RuntimeDefault` |
| `readOnlyRootFilesystem` | запись в корень | `true` |
| `NetworkPolicy` | сетевые правила | default-deny + разрешения |
| Pod Security Admission | профили по меткам | `restricted` |

## Подвохи

### Подвох 1. Схема не проверяет безопасность

kubeconform пропускает опасный Pod (проверено: 7 из 7 валидны); нужны политики.

### Подвох 2. Нет запретов в RBAC

Лишнее право нельзя «вычесть» другим правилом: убирайте привязку.

### Подвох 3. NetworkPolicy без CNI

Объект принимается, но не работает, если плагин сети его не поддерживает.

### Подвох 4. `securityContext` на разных уровнях

Поле контейнера переопределяет поле Pod'а; проверяйте оба (модель так и делает для `runAsNonRoot` и seccomp).

### Подвох 5. Токен ServiceAccount по умолчанию

Без `automountServiceAccountToken: false` токен есть в каждом Pod'е: компрометация даёт доступ к API.

### Подвох 6. Base64 в Secret

Это кодирование, не шифрование; читатель Secret получает значение.

## Чек-лист code review

- [ ] Нет `cluster-admin` у приложений; Role без `*`, чтение `secrets` обосновано.
- [ ] У каждого приложения своя ServiceAccount; токен отключён, если не нужен.
- [ ] Pod'ы соответствуют `restricted`: non-root, `drop: ALL`, seccomp, без privileged и hostPath.
- [ ] В каждом пространстве имён default-deny и явные разрешения.
- [ ] Образы закреплены, из доверенного реестра, с лимитами.
- [ ] Секреты зашифрованы в etcd или во внешнем хранилище.
- [ ] Манифесты проверяются политиками в CI и при допуске.

## Вопросы с собеседований

**1. Из чего состоит RBAC?**

<details><summary>Ответ</summary>

Субъект, роль (глаголы на ресурсах) и привязка.

</details>

**2. (Подвох) (Подвох) Можно ли запретить глагол правилом RBAC?**

<details><summary>Ответ</summary>

Нет: правила только разрешают; лишнее убирают, удаляя привязку.

</details>

**3. Зачем `automountServiceAccountToken: false`?**

<details><summary>Ответ</summary>

Токен не попадает в Pod: компрометация не даёт доступ к API.

</details>

**4. Назовите три профиля Pod Security Standards.**

<details><summary>Ответ</summary>

privileged, baseline, restricted.

</details>

**5. (Подвох) (Подвох) kubeconform пропустил Pod с `privileged: true`. Это ошибка?**

<details><summary>Ответ</summary>

Нет: проверяется схема, а не политика безопасности (проверено).

</details>

**6. Что делает политика с пустым `podSelector` и без правил?**

<details><summary>Ответ</summary>

Выбирает все Pod'ы и запрещает указанные направления (default-deny).

</details>

**7. Что значит `allowPrivilegeEscalation: false`?**

<details><summary>Ответ</summary>

Процесс не получит больше прав, чем у родителя (`no_new_privs`).

</details>

**8. (Подвох) (Подвох) NetworkPolicy применена, но трафик идёт. Почему?**

<details><summary>Ответ</summary>

CNI может не поддерживать NetworkPolicy; объект принимается, но не действует.

</details>

**9. Как внедрять Pod Security Admission безопасно?**

<details><summary>Ответ</summary>

Сначала `warn`/`audit`, исправить нарушения, затем `enforce`.

</details>

**10. Зашифрован ли Secret в etcd по умолчанию?**

<details><summary>Ответ</summary>

Нет; включают провайдер шифрования или внешнее хранилище.

</details>

## Шпаргалка

```text
RBAC: минимум, без *, SA на приложение
restricted: non-root, drop ALL, seccomp, без privileged/hostPath
NetworkPolicy: default-deny + разрешения
адмиссия: Kyverno/Gatekeeper   секреты: etcd-шифрование
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [Kubernetes: Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
- [Kubernetes: Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Kubernetes: Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Good practices for Kubernetes Secrets](https://kubernetes.io/docs/concepts/security/secrets-good-practices/)
- [kubeconform](https://github.com/yannh/kubeconform)
