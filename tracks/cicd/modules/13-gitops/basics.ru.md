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
updated: 2026-12-28
---

# GitOps в конвейере: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [08 · Контейнеры в CI](../08-containers-in-ci/basics.ru.md) и [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/basics.ru.md). Манифесты рендерились `kubectl kustomize` (kubectl 1.36.1, kustomize 5.8.1) без кластера; git-операции выполнялись в локальных репозиториях. Агент GitOps в этом модуле не запускался — его работа показана в [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/basics.ru.md).

## О чём этот модуль

Если конвейер сам выполняет `kubectl apply` и хранит доступ к кластеру, то реальное состояние кластера знает только последний запуск, а ручные правки остаются незамеченными. GitOps переворачивает схему: желаемое состояние лежит в Git, а агент внутри кластера постоянно подтягивает его и выравнивает. Модуль объясняет принципы OpenGitOps, различие push и pull, два репозитория, окружения как overlays и роль CI, который лишь меняет тег образа; сквозной сценарий на Python моделирует цикл выравнивания, дрейф и откат. Опирается на [модуль 11](../11-deployment-strategies/basics.ru.md) (как выкатывать) и [модуль 06](../06-secrets-and-environments/basics.ru.md) (доступ CI к окружениям — что GitOps уменьшает); манифесты Kubernetes описаны в [треке Kubernetes](../../../kubernetes/overview.ru.md).

К концу модуля читатель умеет:

- назвать четыре принципа OpenGitOps;
- сравнить push- и pull-развёртывание;
- разделить репозитории приложения и конфигурации;
- выполнить откат как `git revert`.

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

## Аналогия: чертёж и прораб

Чертёж здания хранится в архиве (Git) с историей правок. Прораб (агент) каждый день сверяет стройку с чертежом и исправляет отклонения, даже если кто-то перенёс стену по-своему. Чтобы изменить здание, правят чертёж, а не стену. Откат — возвращение предыдущей редакции чертежа.

```mermaid
flowchart LR
  A[app repo CI] -->|builds image, commits new tag| G[(config repo in Git)]
  G -->|pulls| AG[agent in the cluster]
  AG -->|reconcile| K[cluster]
  K -.drift.-> AG
```

## Сценарий: цикл выравнивания

`render` собирает состояние окружения как «база плюс overlay» и подставляет образ. `Git` хранит историю, откат — новый коммит со старым значением. `reconcile` сравнивает желаемое и фактическое состояние, выравнивает его и возвращает список изменений. Скрипт `gitops.py` использует только стандартную библиотеку (Python 3.13); реальные агенты — Argo CD и Flux:

```python
import copy

base = {"image": "shop:1.0.0", "replicas": 2, "env": "base"}
overlays = {"staging": {"env": "staging"}, "production": {"env": "production", "replicas": 5}}

def render(environment, commit_image):
    """Kustomize-like: base + overlay patch; CI only changes the image tag in the config repo."""
    state = {**copy.deepcopy(base), **overlays[environment]}
    state["image"] = commit_image
    return state

class Git:
    """The source of truth: an append-only history; a rollback is a new commit."""
    def __init__(self): self.history = []
    def commit(self, image): self.history.append(image)
    def revert(self): self.history.append(self.history[-2])
    @property
    def head(self): return self.history[-1]

def reconcile(desired, actual):
    """The agent compares and aligns; returns the list of changes it made."""
    changes = [f"{k}: {actual.get(k)} -> {v}" for k, v in desired.items() if actual.get(k) != v]
    actual.update(desired)
    return changes

git = Git()
git.commit("shop:1.0.0")
cluster = {}
print("first sync:", reconcile(render("production", git.head), cluster))
print("in sync   :", reconcile(render("production", git.head), cluster))

cluster["replicas"] = 1                       # someone edited the cluster by hand (drift)
print("drift fixed:", reconcile(render("production", git.head), cluster))

git.commit("shop:1.1.0")                      # CI committed a new image tag
print("deploy    :", reconcile(render("production", git.head), cluster))
git.revert()                                  # rollback = git revert, then the same loop
print("rollback  :", reconcile(render("production", git.head), cluster), "| history:", git.history)

# Push model for comparison: nothing fixes drift until the next pipeline run.
push_cluster = render("production", "shop:1.0.0"); push_cluster["replicas"] = 1
print("push model keeps drift:", push_cluster["replicas"])
print("staging vs production:", render("staging", "shop:1.0.0")["replicas"], render("production", "shop:1.0.0")["replicas"])
```

```text
first sync: ['image: None -> shop:1.0.0', 'replicas: None -> 5', 'env: None -> production']
in sync   : []
drift fixed: ['replicas: 1 -> 5']
deploy    : ['image: shop:1.0.0 -> shop:1.1.0']
rollback  : ['image: shop:1.1.0 -> shop:1.0.0'] | history: ['shop:1.0.0', 'shop:1.1.0', 'shop:1.0.0']
push model keeps drift: 1
staging vs production: 2 5
```

### Разбор

- Первая синхронизация применила всё состояние, вторая ничего не изменила (`[]`): выравнивание идемпотентно, его безопасно запускать постоянно.
- Дрейф: ручная правка `replicas = 1` исправлена агентом (`replicas: 1 -> 5`) без участия человека. В push-модели правка осталась бы до следующего запуска конвейера (последние строки вывода).
- Выкат и откат: CI лишь зафиксировал в репозитории конфигурации новый тег, агент применил его; откат — `git revert`, то есть ещё один коммит (в истории три записи), и агент вернул `shop:1.0.0`. История не переписывается: видно, кто и когда менял продакшн.
- Overlays: `staging` получает `replicas=2` из базы, `production` переопределяет значением `5`. Общая часть хранится один раз, различия — отдельно.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| GitOps (pull) | Kubernetes, много окружений, аудит и откат важны | один сервер без оркестратора: скрипт или push |
| push из CI | простая среда, мало окружений | требование «CI не имеет доступа к продакшну» |
| два репозитория | разные права для кода и конфигурации | маленький проект: один репозиторий достаточно |
| overlays | окружения различаются немного | окружения принципиально разные |

Сравнение: Argo CD и Flux — два популярных агента GitOps; Helm и Kustomize описывают сами манифесты. Секреты в Git хранят только зашифрованными (Sealed Secrets, SOPS) или тянут из внешнего хранилища ([безопасность конвейера](../14-pipeline-security/basics.ru.md)).

## Попробуйте сами

1. Присвойте `cluster["image"] = "hack"` и выполните `reconcile`. Что вернётся?
2. Добавьте в overlay `staging` значение `replicas: 1`. Изменится ли `production`?
3. Что произойдёт, если агент остановлен?

<details>
<summary>Ответы</summary>

1. `['image: hack -> shop:1.0.0']`: агент вернул образ из Git.
2. Нет: overlay применяется только к своему окружению, `production` остаётся с `5`.
3. Кластер продолжает работать, но перестаёт синхронизироваться: новые коммиты не применяются, а дрейф не исправляется, пока агент не вернётся. Поэтому состояние агента тоже мониторят.

</details>

## Итоги

- GitOps: желаемое состояние в Git, агент в кластере тянет и выравнивает.
- Pull убирает доступ к кластеру из CI и исправляет дрейф автоматически.
- CI собирает образ и лишь меняет тег в репозитории конфигурации.
- Откат — коммит `git revert`, история остаётся полной.

**Дальше:** автоматизация расширяет возможности, но и поверхность атаки: что может пойти не так в самом конвейере — в модуле [«Безопасность конвейера»](../14-pipeline-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): продвижение, гонки, токены, Flux
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md) — Argo CD, синхронизация, дрейф
- [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md)

## Источники

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Argo CD: Declarative setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Flux: Kustomization](https://fluxcd.io/flux/components/kustomize/kustomizations/)
