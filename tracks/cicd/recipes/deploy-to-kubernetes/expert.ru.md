---
title: "Развёртывание в Kubernetes: экспертная теория"
lang: ru
track: cicd
kind: recipe
doc: expert
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Развёртывание в Kubernetes: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Проверка на сервере

```console
$ kubectl apply -k k8s/overlays/production --dry-run=server
service/web created (server dry run)
deployment.apps/web created (server dry run)
$ kubectl apply -k k8s/overlays/production
service/web created
deployment.apps/web created
$ kubectl -n production rollout status deployment/web --timeout=90s
deployment "web" successfully rolled out
```

`--dry-run=server` пропускает запрос через проверки API-сервера, не сохраняя объект. Манифест с `maxSurge: 0` и `maxUnavailable: 0` синтаксически верен, но сервер его отклоняет:

```console
$ kubectl apply -n staging -f bad.yaml --dry-run=server
The Deployment "web" is invalid: spec.strategy.rollingUpdate.maxUnavailable: Invalid value: 0: may not be 0 when `maxSurge` is 0
```

## Минимальные права

`deployer.yaml`:

```yaml
apiVersion: v1
kind: ServiceAccount
metadata:
  name: deployer
---
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata:
  name: deployer
rules:
  - apiGroups: [apps]
    resources: [deployments]
    verbs: [get, list, watch, create, patch, update]
  - apiGroups: [apps]
    resources: [replicasets]
    verbs: [get, list, watch]
  - apiGroups: ['']
    resources: [services]
    verbs: [get, list, create, patch, update]
  - apiGroups: ['']
    resources: [pods]
    verbs: [get, list, watch]
---
apiVersion: rbac.authorization.k8s.io/v1
kind: RoleBinding
metadata:
  name: deployer
subjects:
  - kind: ServiceAccount
    name: deployer
    namespace: staging
roleRef:
  apiGroup: rbac.authorization.k8s.io
  kind: Role
  name: deployer
```

```console
$ kubectl auth can-i patch deployments -n staging --as=system:serviceaccount:staging:deployer
yes
$ kubectl auth can-i get secrets -n staging --as=system:serviceaccount:staging:deployer
no
$ kubectl auth can-i delete deployments -n staging --as=system:serviceaccount:staging:deployer
no
$ kubectl auth can-i patch deployments -n production --as=system:serviceaccount:staging:deployer
no
```

Короткоживущий токен вместо вечного секрета:

```console
$ TOKEN=$(kubectl -n staging create token deployer --duration=15m)
$ kubectl --token="$TOKEN" -n staging get deployments -o name
deployment.apps/web
$ kubectl --token="$TOKEN" -n staging get secrets
Error from server (Forbidden): secrets is forbidden: User "system:serviceaccount:staging:deployer" cannot list resource "secrets" in API group "" in the namespace "staging"
```

Проверка сертификата отключена только ради краткости примера на локальном кластере: в конвейере передавайте CA кластера. Учтите, что право менять Deployment позволяет запустить pod с любым секретом namespace, поэтому namespace — настоящая граница доверия.

## Конвейер с окружениями

`.github/workflows/rollout.yml`:

```yaml
name: rollout
on:
  workflow_call:
    inputs:
      environment:
        required: true
        type: string
      tag:
        required: true
        type: string
permissions:
  contents: read
jobs:
  rollout:
    runs-on: ubuntu-latest
    environment: ${{ inputs.environment }}
    concurrency:
      group: deploy-${{ inputs.environment }}
      cancel-in-progress: false
    steps:
      - uses: actions/checkout@v7
      - uses: azure/setup-kubectl@v5
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.KUBE_CONFIG }}
      - name: Pin the image tag
        run: |
          cd k8s/base
          sed -i "s|newTag: .*|newTag: \"$TAG\"|" kustomization.yaml
        env:
          TAG: ${{ inputs.tag }}
      - run: bash deploy.sh "$TARGET"
        env:
          TARGET: ${{ inputs.environment }}
```

`.github/workflows/deploy.yml`:

```yaml
name: deploy
on:
  workflow_dispatch:
    inputs:
      tag:
        description: image tag to deploy
        required: true
        type: string
permissions:
  contents: read
jobs:
  staging:
    uses: ./.github/workflows/rollout.yml
    with:
      environment: staging
      tag: ${{ inputs.tag }}
    secrets: inherit
  production:
    needs: staging
    uses: ./.github/workflows/rollout.yml
    with:
      environment: production
      tag: ${{ inputs.tag }}
    secrets: inherit
```

- `environment` берёт свой `KUBE_CONFIG` и может требовать подтверждения перед production.
- `concurrency` с `cancel-in-progress: false` не даёт двум выкаткам идти одновременно и не обрывает начатую.
- В production попадает тот же тег, что прошёл staging; надёжнее передавать дайджест (`newDigest` или `digest` в `images`).
- Для облачных кластеров вместо статического kubeconfig используйте вход по OIDC.

## Граничные случаи

- Миграции базы не откатываются вместе с Deployment: изменения схемы должны быть совместимы с прошлой версией.
- `rollout status` проверяет готовность pod'ов, а не работу приложения: добавьте smoke-тест после него.
- Тот же тег с новым содержимым не меняет шаблон pod'а, и выкатки не будет.
- `apply` не удаляет объекты, исчезнувшие из манифестов; для этого есть `--prune` с ограничениями или GitOps.
- `revisionHistoryLimit` задаёт, на сколько ревизий можно откатиться.

| Подход | Плюс | Минус |
|---|---|---|
| `kubectl` из конвейера | просто и прозрачно | конвейер хранит доступ к кластеру |
| Helm `upgrade --atomic` (в Helm 4 — `--rollback-on-failure`) | релизы и откат из коробки | шаблоны сложнее читать |
| GitOps-агент | доступ остаётся внутри кластера, виден drift | ещё один компонент |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем плох `apply` без `rollout status`?</summary>

Не видно, поднялась ли версия.

→ [основы](basics.ru.md#первая-выкатка)

</details>

<details><summary>2. Что значит код 1 у `kubectl diff`?</summary>

Есть различия.

→ [продвинутая](advanced.ru.md#что-изменится)

</details>

<details><summary>3. Что происходит со старыми pod'ами при неудаче?</summary>

Продолжают работать при `maxUnavailable: 0`.

→ [продвинутая](advanced.ru.md#неудачная-выкатка)

</details>

<details><summary>4. Достаточно ли `rollout undo`?</summary>

Нет, нужно откатить git.

→ [продвинутая](advanced.ru.md#откат)

</details>

<details><summary>5. Чем опасно право менять Deployment?</summary>

Можно смонтировать любой секрет namespace.

→ [эксперт](expert.ru.md#минимальные-права)

</details>

<details><summary>6. Что не откатится вместе с Deployment?</summary>

Миграции базы.

→ [эксперт](expert.ru.md#граничные-случаи)

</details>

<details><summary>7. Тот же тег, новое содержимое — будет выкатка?</summary>

Нет.

→ [эксперт](expert.ru.md#граничные-случаи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [13 · GitOps](../../modules/13-gitops/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [Deployment в Kubernetes](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [kubectl diff](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_diff/)
- [Using RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [k8s-set-context](https://github.com/Azure/k8s-set-context/blob/v5/README.md)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
