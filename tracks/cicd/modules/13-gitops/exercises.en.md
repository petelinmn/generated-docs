---
title: "Exercises: GitOps in the pipeline"
lang: en
track: cicd
kind: module
doc: exercises
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: GitOps in the pipeline

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Environments

**Task:** build `base` and two overlays: staging (namespace `shop-staging`, 1 replica) and production (namespace `shop-production`, 3 replicas), both on tag 1.4.2.

**Expected result:** a `diff` of the rendered overlays shows only namespace, replicas and (after exercise 2) the tag.

<details><summary>Hint</summary>

`namespace`, `replicas`, `images` in kustomization; `kubectl kustomize`.

</details>

<details><summary>Solution</summary>

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-staging
resources:
- ../../base
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-production
resources:
- ../../base
replicas:
- name: shop
  count: 3
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

```console
$ diff <(kubectl kustomize overlays/staging) <(kubectl kustomize overlays/production)
5c5
<   namespace: shop-staging
---
>   namespace: shop-production
7c7
<   replicas: 1
---
>   replicas: 3
17c17
<       - image: ghcr.io/example/shop:1.5.0
---
>       - image: ghcr.io/example/shop:1.4.2
```

</details>

## 2. 🟡 Changing the tag

**Task:** a `set_image.py <file> <image> <tag>` script that changes `newTag` and gives a one-line diff.

**Expected result:** `git diff` shows only the `newTag` line.

<details><summary>Hint</summary>

`yaml.safe_load`/`safe_dump(sort_keys=False)`; on Windows — `newline="\n"`, otherwise the whole file changes.

</details>

<details><summary>Solution</summary>

```python
"""Set the image tag in an overlay's kustomization.yaml (what `kustomize edit set image` does)."""
import sys

import yaml

path, image, tag = sys.argv[1:4]
doc = yaml.safe_load(open(path, encoding="utf-8"))
for entry in doc.setdefault("images", []):
    if entry["name"] == image:
        old = entry.get("newTag")
        entry["newTag"] = tag
        break
else:
    old = None
    doc["images"].append({"name": image, "newTag": tag})
with open(path, "w", encoding="utf-8", newline="\n") as f:
    yaml.safe_dump(doc, f, sort_keys=False)
print(f"{path}: {image} {old} -> {tag}")
```

```console
$ python scripts/set_image.py overlays/staging/kustomization.yaml ghcr.io/example/shop 1.5.0
overlays/staging/kustomization.yaml: ghcr.io/example/shop 1.4.2 -> 1.5.0
$ git diff
--- a/overlays/staging/kustomization.yaml
+++ b/overlays/staging/kustomization.yaml
@@ -5,4 +5,4 @@ resources:
 - ../../base
 images:
 - name: ghcr.io/example/shop
-  newTag: 1.4.2
+  newTag: 1.5.0
$ kubectl kustomize overlays/staging
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  namespace: shop-staging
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
      - image: ghcr.io/example/shop:1.5.0
        name: shop
        ports:
        - containerPort: 8000
```

</details>

## 3. 🔴 No losses in races

**Task:** a `update-config.sh <env> <tag>` script: update the tag, commit, push; on rejection — start from a fresh `origin/main`, up to 5 attempts; if the tag is already set — do nothing. Test with three parallel runs.

**Expected result:** all changes in the history, the duplicate — `already at`.

<details><summary>Hint</summary>

`git fetch` + `git reset --hard origin/main`, `git diff --quiet`, push in a loop.

</details>

<details><summary>Solution</summary>

```bash
#!/usr/bin/env bash
# Set the image tag for one environment and push; on a race with another
# pipeline, start over from the fresh remote state instead of merging.
set -euo pipefail
env=$1 tag=$2
for attempt in 1 2 3 4 5; do
  git fetch -q origin main
  git reset -q --hard origin/main
  python3 scripts/set_image.py "overlays/$env/kustomization.yaml" ghcr.io/example/shop "$tag"
  if git diff --quiet; then
    echo "$env already at $tag"
    exit 0
  fi
  git commit -qam "deploy($env): shop $tag"
  if git push -q origin HEAD:main 2>/dev/null; then
    echo "$env -> $tag pushed on attempt $attempt"
    exit 0
  fi
  sleep $((attempt * 2))
done
echo "gave up after 5 attempts" >&2
exit 1
```

```console
$ (cd ci-a && ../update-config.sh staging 1.5.1) & (cd ci-b && ../update-config.sh production 1.5.0) & (cd ci-c && ../update-config.sh staging 1.5.1) & wait
overlays/staging/kustomization.yaml: ghcr.io/example/shop 1.5.0 -> 1.5.1
overlays/production/kustomization.yaml: ghcr.io/example/shop 1.4.2 -> 1.5.0
overlays/staging/kustomization.yaml: ghcr.io/example/shop 1.5.0 -> 1.5.1
staging -> 1.5.1 pushed on attempt 1
overlays/staging/kustomization.yaml: ghcr.io/example/shop 1.5.1 -> 1.5.1
overlays/production/kustomization.yaml: ghcr.io/example/shop 1.4.2 -> 1.5.0
staging already at 1.5.1
production -> 1.5.0 pushed on attempt 2
$ git --git-dir=remote.git log --oneline -3 main
91bba81 deploy(production): shop 1.5.0
504dd9f deploy(staging): shop 1.5.1
63ec596 deploy(staging): shop 1.5.0
```

</details>

## 4. 🟡 A promotion PR

**Task:** a `workflow_dispatch` workflow in the config repository: take the tag from staging, set it in production and open a PR.

**Expected result:** no actionlint findings; a PR titled `deploy(production): shop <tag>`.

<details><summary>Hint</summary>

A step output with the tag; `peter-evans/create-pull-request@v8`; `contents` and `pull-requests: write` permissions.

</details>

<details><summary>Solution</summary>

```yaml
name: Promote to production
on:
  workflow_dispatch:
permissions:
  contents: write
  pull-requests: write
jobs:
  promote:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: tag
        run: |
          tag=$(python3 -c 'import yaml; d = yaml.safe_load(open("overlays/staging/kustomization.yaml")); print(d["images"][0]["newTag"])')
          echo "tag=$tag" >> "$GITHUB_OUTPUT"
          python3 scripts/set_image.py overlays/production/kustomization.yaml ghcr.io/example/shop "$tag"
      - uses: peter-evans/create-pull-request@v8
        with:
          branch: promote/production
          title: "deploy(production): shop ${{ steps.tag.outputs.tag }}"
          body: "Promotes the image that is running in staging."
          commit-message: "deploy(production): shop ${{ steps.tag.outputs.tag }}"
```

</details>
