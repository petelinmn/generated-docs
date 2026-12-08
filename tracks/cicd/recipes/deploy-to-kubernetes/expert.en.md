---
title: "Deploying to Kubernetes: expert"
lang: en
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

# Deploying to Kubernetes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Pipeline permissions, GitHub environments and edge cases.

## Server-side validation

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

`--dry-run=server` runs the request through the API server's checks without persisting the object. A manifest with `maxSurge: 0` and `maxUnavailable: 0` is syntactically fine, yet the server rejects it:

```console
$ kubectl apply -n staging -f bad.yaml --dry-run=server
The Deployment "web" is invalid: spec.strategy.rollingUpdate.maxUnavailable: Invalid value: 0: may not be 0 when `maxSurge` is 0
```

## Least privilege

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

A short-lived token instead of an eternal secret:

```console
$ TOKEN=$(kubectl -n staging create token deployer --duration=15m)
$ kubectl --token="$TOKEN" -n staging get deployments -o name
deployment.apps/web
$ kubectl --token="$TOKEN" -n staging get secrets
Error from server (Forbidden): secrets is forbidden: User "system:serviceaccount:staging:deployer" cannot list resource "secrets" in API group "" in the namespace "staging"
```

Certificate verification is disabled only to keep this local example short: a pipeline must pass the cluster CA. Note that the right to change a Deployment lets someone start a pod mounting any secret of the namespace, so the namespace is the real trust boundary.

## A pipeline with environments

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

- `environment` brings its own `KUBE_CONFIG` and can require approval before production.
- `concurrency` with `cancel-in-progress: false` prevents two rollouts at once and never interrupts a started one.
- Production gets the same tag that passed staging; passing a digest is safer (`digest` in `images`).
- For cloud clusters replace the static kubeconfig with an OIDC sign-in.

## Edge cases

- Database migrations are not undone with the Deployment: schema changes must stay compatible with the previous version.
- `rollout status` checks pod readiness, not that the application works: add a smoke test after it.
- The same tag with new content does not change the pod template, so no rollout happens.
- `apply` does not delete objects removed from the manifests; use `--prune` with care or GitOps.
- `revisionHistoryLimit` bounds how far back you can roll.

| Approach | Gain | Cost |
|---|---|---|
| `kubectl` from the pipeline | simple and transparent | the pipeline holds cluster access |
| Helm `upgrade --atomic` (`--rollback-on-failure` in Helm 4) | releases and rollback built in | templates are harder to read |
| A GitOps agent | access stays inside the cluster, drift is visible | one more component |

> ⚠️ Check: the workflows were not run on GitHub; environment approvals, `azure/k8s-set-context`, OIDC, `--prune` and Helm follow the documentation.

## Interview questions

<details><summary>1. What is wrong with `apply` alone?</summary>

You do not learn whether the version came up.

→ [basics](basics.en.md#the-first-rollout)

</details>

<details><summary>2. What does `kubectl diff` exit code 1 mean?</summary>

There are differences.

→ [advanced](advanced.en.md#what-will-change)

</details>

<details><summary>3. What happens to old pods on failure?</summary>

They keep serving with `maxUnavailable: 0`.

→ [advanced](advanced.en.md#a-failed-rollout)

</details>

<details><summary>4. Is `rollout undo` enough?</summary>

No, revert git as well.

→ [advanced](advanced.en.md#rollback)

</details>

<details><summary>5. Why is the right to change Deployments powerful?</summary>

Any secret of the namespace can be mounted.

→ [expert](expert.en.md#least-privilege)

</details>

<details><summary>6. What is not rolled back with a Deployment?</summary>

Database migrations.

→ [expert](expert.en.md#edge-cases)

</details>

<details><summary>7. Same tag, new content — is there a rollout?</summary>

No.

→ [expert](expert.en.md#edge-cases)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [13 · GitOps](../../modules/13-gitops/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [kubectl diff](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_diff/)
- [Using RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [k8s-set-context](https://github.com/Azure/k8s-set-context/blob/v5/README.md)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
