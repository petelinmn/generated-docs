---
title: "GitOps в конвейере: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# GitOps в конвейере: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [08 · Контейнеры в CI](../08-containers-in-ci/basics.ru.md) и [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/basics.ru.md). Манифесты рендерились `kubectl kustomize` (kubectl 1.36.1, kustomize 5.8.1) без кластера; git-операции выполнялись в локальных репозиториях. Агент GitOps в этом модуле не запускался — его работа показана в [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/basics.ru.md).

## Что такое GitOps

Принципы OpenGitOps 1.0:

| Принцип | Смысл |
|---|---|
| Declarative | желаемое состояние описано декларативно |
| Versioned and Immutable | хранится с полной историей версий и не меняется задним числом |
| Pulled Automatically | агенты сами вытягивают описание из источника |
| Continuously Reconciled | агенты постоянно сравнивают фактическое состояние с желаемым и выравнивают |

## Push и pull

| | Push (CI деплоит сам) | Pull (GitOps) |
|---|---|---|
| Кто применяет | job CI: `kubectl apply`, `helm upgrade` | агент в кластере |
| Учётные данные кластера | в секретах CI | только внутри кластера |
| Дрейф (ручные правки) | остаётся до следующей выкладки | исправляется автоматически |
| Источник правды | последний успешный пайплайн | Git |
| Откат | перезапуск старого пайплайна | `git revert` |

## Два репозитория

```text
shop/                      app repository: code, Dockerfile, CI
shop-config/               config repository: what runs where
├── base/
│   ├── deployment.yaml
│   └── kustomization.yaml
├── overlays/
│   ├── staging/kustomization.yaml
│   └── production/kustomization.yaml
└── scripts/set_image.py
```

- **Репозиторий приложения** — код, тесты, Dockerfile; его CI собирает и публикует образ.
- **Репозиторий конфигурации** — манифесты всех окружений; его читает агент GitOps.

Так история выкладок не смешивается с историей кода, у конфигурации свои права (кто может менять production), а коммиты CI с тегами не запускают сборку приложения.

## Окружения как overlays

Общая часть — в `base`:

```yaml
# base/deployment.yaml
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
```

Окружения отличаются только тем, что действительно разное:

```yaml
# overlays/staging/kustomization.yaml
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
# overlays/production/kustomization.yaml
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

Разница между окружениями видна одной командой (staging уже на 1.5.0):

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

## CI меняет тег

Шаг CI после публикации образа — поменять `newTag` в overlay окружения. Так делает `kustomize edit set image`; здесь то же на Python, чтобы не зависеть от бинарника:

```python
# scripts/set_image.py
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

Коммит `deploy(staging): shop 1.5.0` — единственное, что делает CI. Агент GitOps видит новый коммит и приводит кластер к нему.

## Частые ошибки

- `kubectl apply` из CI «на всякий случай» рядом с GitOps — два источника правды.
- Тег `latest` в манифестах: Git не меняется, агент не видит новой версии.
- Окружения в ветках `staging`, `production` вместо каталогов.
- Секреты открытым текстом в репозитории конфигурации — нужны Sealed Secrets, SOPS или External Secrets.
- Права на запись в config-репозиторий у всех разработчиков.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): продвижение, гонки, токены, Flux
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md) — Argo CD, синхронизация, дрейф
- [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md)

## Источники

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Argo CD: Declarative setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Flux: Kustomization](https://fluxcd.io/flux/components/kustomize/kustomizations/)
