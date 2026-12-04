---
title: "Упражнения: GitOps в конвейере"
lang: ru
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

# Упражнения: GitOps в конвейере

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Окружения

**Задача:** соберите `base` и два overlay: staging (namespace `shop-staging`, 1 реплика) и production (namespace `shop-production`, 3 реплики), оба на теге 1.4.2.

**Ожидаемый результат:** `diff` отрендеренных overlays показывает только namespace, replicas и (после упражнения 2) тег.

<details><summary>Подсказка</summary>

`namespace`, `replicas`, `images` в kustomization; `kubectl kustomize`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Смена тега

**Задача:** скрипт `set_image.py <файл> <образ> <тег>`, который меняет `newTag` и даёт diff в одну строку.

**Ожидаемый результат:** `git diff` показывает только строку `newTag`.

<details><summary>Подсказка</summary>

`yaml.safe_load`/`safe_dump(sort_keys=False)`; на Windows — `newline="\n"`, иначе изменится весь файл.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Без потерь при гонках

**Задача:** скрипт `update-config.sh <env> <tag>`: обновить тег, закоммитить, запушить; при отказе — начать со свежего `origin/main`, до 5 попыток; если тег уже стоит — ничего не делать. Проверьте тремя параллельными запусками.

**Ожидаемый результат:** все изменения в истории, дубль — `already at`.

<details><summary>Подсказка</summary>

`git fetch` + `git reset --hard origin/main`, `git diff --quiet`, push в цикле.

</details>

<details><summary>Решение</summary>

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

## 4. 🟡 PR продвижения

**Задача:** workflow `workflow_dispatch` в config-репозитории: взять тег из staging, поставить его в production и открыть PR.

**Ожидаемый результат:** actionlint без замечаний; PR с заголовком `deploy(production): shop <тег>`.

<details><summary>Подсказка</summary>

Выход step с тегом; `peter-evans/create-pull-request@v8`; права `contents` и `pull-requests: write`.

</details>

<details><summary>Решение</summary>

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
