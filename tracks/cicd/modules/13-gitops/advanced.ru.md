---
title: "GitOps в конвейере: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitOps в конвейере: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Гонки проверены на локальном «удалённом» репозитории (`git clone --bare`) и трёх клонах; workflow проверены actionlint 1.7.12; манифесты Flux сверены с документацией Flux 2.10, в кластере не применялись.

## Полный конвейер

```yaml
name: Deliver
on:
  push:
    branches: [main]
permissions:
  contents: read
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    outputs:
      tag: ${{ steps.tag.outputs.tag }}
    steps:
      - uses: actions/checkout@v7
      - id: tag
        run: echo "tag=sha-${GITHUB_SHA::7}" >> "$GITHUB_OUTPUT"
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/build-push-action@v7
        with:
          push: true
          tags: ghcr.io/${{ github.repository }}:${{ steps.tag.outputs.tag }}
  staging:
    needs: image
    runs-on: ubuntu-latest
    concurrency:
      group: config-repo
      cancel-in-progress: false
    steps:
      - uses: actions/create-github-app-token@v3
        id: app
        with:
          client-id: ${{ vars.CONFIG_APP_CLIENT_ID }}
          private-key: ${{ secrets.CONFIG_APP_KEY }}
          repositories: shop-config
      - uses: actions/checkout@v7
        with:
          repository: ${{ github.repository_owner }}/shop-config
          token: ${{ steps.app.outputs.token }}
      - run: |
          git config user.name "shop-ci[bot]"
          git config user.email "shop-ci[bot]@users.noreply.github.com"
          ./update-config.sh staging "$TAG"
        env:
          TAG: ${{ needs.image.outputs.tag }}
```

- Job `image` публикует образ с неизменяемым тегом `sha-<7 символов>` и отдаёт тег через `outputs`.
- Job `staging` получает токен GitHub App на один репозиторий `shop-config`, клонирует его и запускает `update-config.sh`.
- `concurrency: config-repo` без отмены выстраивает обновления конфигурации из этого репозитория в очередь.

## Гонки пайплайнов

Даже с `concurrency` в одном репозитории config-репозиторий могут менять пайплайны **разных** приложений. Два клона с одного коммита:

```console
# two pipelines cloned the config repo at the same commit
$ (cd ci-a && python scripts/set_image.py overlays/staging/kustomization.yaml ghcr.io/example/shop 1.5.1 && git commit -qam "deploy(staging): shop 1.5.1")
$ (cd ci-b && python scripts/set_image.py overlays/production/kustomization.yaml ghcr.io/example/shop 1.5.0 && git commit -qam "deploy(production): shop 1.5.0")
$ (cd ci-a && git push -q origin main && echo "A pushed")
A pushed
$ (cd ci-b && git push origin main)
 ! [rejected]        main -> main (fetch first)
hint: Updates were rejected because the remote contains work that you do not
```

`git pull --rebase` в таком случае тоже работает, но при правке одного файла даст конфликт. Надёжнее начать заново со свежего состояния и повторить изменение:

```bash
# update-config.sh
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

Три пайплайна одновременно:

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

- Первый staging прошёл с первой попытки.
- Production отклонили, со второй попытки он применил изменение поверх нового состояния.
- Второй staging увидел, что тег уже стоит, и ничего не коммитил — скрипт идемпотентен.

## Продвижение через PR

В production новая версия попадает не коммитом CI, а PR, который переносит тег из staging:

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

- Ревью и слияние PR — решение о выкладке; защита ветки `main` в config-репозитории требует одобрения.
- `peter-evans/create-pull-request@v8` нужны `contents: write` и `pull-requests: write`, а в настройках — разрешение «Allow GitHub Actions to create and approve pull requests».
- PR, созданный `GITHUB_TOKEN`, не запускает workflow проверок; если они нужны — токен App.

## Токен для чужого репозитория

`GITHUB_TOKEN` выдаётся только на свой репозиторий. Для записи в `shop-config`:

| Вариант | Плюсы | Минусы |
|---|---|---|
| GitHub App + `actions/create-github-app-token@v3` | короткоживущий токен, доступ к выбранным репозиториям, не привязан к человеку | нужно создать App |
| Fine-grained PAT | просто | привязан к пользователю, живёт долго |
| Deploy key (SSH) с записью | на один репозиторий | долгоживущий ключ, не работает с API |

У `create-github-app-token` v3 вход `client-id` (рекомендуется) и устаревший `app-id`; `repositories` ограничивает токен списком репозиториев.

## Flux image automation

Вместо коммита из CI тег может обновлять сам Flux. Синхронизация каталога:

```yaml
apiVersion: source.toolkit.fluxcd.io/v1
kind: GitRepository
metadata:
  name: shop-config
  namespace: flux-system
spec:
  interval: 1m
  url: https://github.com/example/shop-config
  ref:
    branch: main
---
apiVersion: kustomize.toolkit.fluxcd.io/v1
kind: Kustomization
metadata:
  name: shop-staging
  namespace: flux-system
spec:
  interval: 10m
  path: ./overlays/staging
  prune: true
  sourceRef:
    kind: GitRepository
    name: shop-config
```

Автоматическое обновление тега:

```yaml
apiVersion: image.toolkit.fluxcd.io/v1
kind: ImageRepository
metadata:
  name: shop
  namespace: flux-system
spec:
  image: ghcr.io/example/shop
  interval: 5m
---
apiVersion: image.toolkit.fluxcd.io/v1
kind: ImagePolicy
metadata:
  name: shop
  namespace: flux-system
spec:
  imageRepositoryRef:
    name: shop
  policy:
    semver:
      range: ">=1.0.0"
---
apiVersion: image.toolkit.fluxcd.io/v1
kind: ImageUpdateAutomation
metadata:
  name: shop-config
  namespace: flux-system
spec:
  interval: 30m
  sourceRef:
    kind: GitRepository
    name: shop-config
  git:
    checkout:
      ref:
        branch: main
    commit:
      author:
        name: fluxcdbot
        email: fluxcdbot@users.noreply.github.com
      messageTemplate: "deploy(staging): update images"
    push:
      branch: main
  update:
    path: ./overlays/staging
```

И маркер в overlay, по которому Flux понимает, какое поле менять:

```yaml
images:
- name: ghcr.io/example/shop
  newTag: 1.5.0 # {"$imagepolicy": "flux-system:shop:tag"}
```

> ⚠️ Проверить: суффикс `:tag` у маркера для поля `newTag` в kustomization.yaml — в руководстве Flux дословно показан маркер без суффикса у поля `image:` Deployment, а вариант для `newTag` удалось подтвердить только по пересказу страницы.

В Argo CD то же делает Argo CD Image Updater: с версии 1.0 он настраивается ресурсом `ImageUpdater`; способ записи `argocd` (по умолчанию) меняет ресурс Application напрямую, `git` — коммитит в репозиторий.

## Best practices

- Неизменяемые теги или дайджесты; `latest` — никогда.
- Автоматическое обновление staging, PR с ревью — для production.
- Запись в config-репозиторий — только токеном App с минимальным доступом.
- Скрипт обновления идемпотентный и с повтором при гонках.
- Секреты в config-репозитории — только зашифрованными (SOPS, Sealed Secrets) или ссылками (External Secrets).

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [Kubernetes: GitOps — продвинутая теория](../../../kubernetes/modules/20-gitops/advanced.ru.md) — auto-sync, self-heal, Helm и Kustomize как источник
- [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md) — права `GITHUB_TOKEN`
- [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md) — какие теги ставить

## Источники

- [peter-evans/create-pull-request](https://github.com/peter-evans/create-pull-request)
- [actions/create-github-app-token](https://github.com/actions/create-github-app-token)
- [Flux: Automate image updates to Git](https://fluxcd.io/flux/guides/image-update/)
- [Flux: ImagePolicies](https://fluxcd.io/flux/components/image/imagepolicies/)
- [Flux: ImageUpdateAutomations](https://fluxcd.io/flux/components/image/imageupdateautomations/)
- [Argo CD Image Updater: Update methods](https://argocd-image-updater.readthedocs.io/en/stable/basics/update-methods/)
