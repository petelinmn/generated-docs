---
title: "Practicum: GitOps"
lang: en
track: cicd
kind: module
doc: practice
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: GitOps

🌐 [Русский](practice.ru.md) · **English**

A configuration repository with a Kustomize base and environments, a rollout by changing the image version and a rollback with `git revert`. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: the configuration repository

```bash
kubectl version --client | head -1
mkdir -p learn-ci13 && cd learn-ci13
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig13" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop-config && cd shop-config
mkdir -p base overlays/staging overlays/production
```

```text
Client Version: v1.34.1
```

## Part 1. The base and the environments

```bash
cat > base/deployment.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
spec:
  replicas: 1
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: shop
          image: ghcr.io/example/shop
          ports:
            - containerPort: 8000
EOF
printf 'apiVersion: kustomize.config.k8s.io/v1beta1\nkind: Kustomization\nresources:\n- deployment.yaml\n' > base/kustomization.yaml
cat > overlays/staging/kustomization.yaml <<'EOF'
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-staging
resources:
- ../../base
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
EOF
sed -e 's/shop-staging/shop-production/' overlays/staging/kustomization.yaml > overlays/production/kustomization.yaml
printf 'replicas:\n- name: shop\n  count: 3\n' >> overlays/production/kustomization.yaml
git add . && git commit -qm "Shop config: staging and production"
diff <(kubectl kustomize overlays/staging) <(kubectl kustomize overlays/production)
```

```text
5c5
<   namespace: shop-staging
---
>   namespace: shop-production
7c7
<   replicas: 1
---
>   replicas: 3
```

## Part 2. A rollout: a change in Git

```bash
sed -i 's/newTag: 1.4.2/newTag: 1.5.0/' overlays/staging/kustomization.yaml
git diff --stat
kubectl kustomize overlays/staging | grep image:
kubectl kustomize overlays/production | grep image:
git commit -qam "staging: shop 1.5.0"
```

```text
 overlays/staging/kustomization.yaml | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
      - image: ghcr.io/example/shop:1.5.0
      - image: ghcr.io/example/shop:1.4.2
```

## Part 3. Rollback

```bash
git revert --no-edit HEAD > /dev/null
kubectl kustomize overlays/staging | grep image:
git log --oneline
```

```text
      - image: ghcr.io/example/shop:1.4.2
b411fd7 Revert "staging: shop 1.5.0"
433cd5c staging: shop 1.5.0
97a9ab4 Shop config: staging and production
```

## Part 4. Synchronising into a cluster

⚠️ Check: these commands change a cluster and were not run while the practicum was written. A practice cluster is needed (`kind create cluster --name learn`). A GitOps operator (Argo CD, Flux) does the same on its own: it compares the repository with the cluster and applies the difference.

```bash
kubectl --context kind-learn create namespace shop-staging
kubectl --context kind-learn diff -k overlays/staging        # what would change
kubectl --context kind-learn apply -k overlays/staging
kubectl --context kind-learn delete namespace shop-staging   # clean up
```

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci13 gitconfig13
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
