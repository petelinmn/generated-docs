---
title: "GitOps in the pipeline: advanced"
lang: en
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

# GitOps in the pipeline: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The races were checked on a local "remote" repository (`git clone --bare`) and three clones; the workflows were checked with actionlint 1.7.12; the Flux manifests were checked against the Flux 2.10 documentation and were not applied to a cluster.

## The full pipeline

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

- The `image` job publishes an image with the immutable tag `sha-<7 characters>` and passes the tag on through `outputs`.
- The `staging` job gets a GitHub App token for the single `shop-config` repository, clones it and runs `update-config.sh`.
- `concurrency: config-repo` without cancellation queues configuration updates from this repository.

## Pipeline races

Even with `concurrency` in one repository, pipelines of **different** applications can change the config repository. Two clones from one commit:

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

`git pull --rebase` also works in this case, but editing the same file gives a conflict. It is more reliable to start over from the fresh state and repeat the change:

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

Three pipelines at once:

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

- The first staging update succeeded on the first attempt.
- Production was rejected; on the second attempt it applied the change on top of the new state.
- The second staging update saw that the tag was already set and committed nothing — the script is idempotent.

## Promotion through PRs

A new version gets into production not by a CI commit but by a PR that moves the tag from staging:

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

- Reviewing and merging the PR is the deployment decision; branch protection on `main` in the config repository requires approval.
- `peter-evans/create-pull-request@v8` needs `contents: write` and `pull-requests: write`, and in settings — the "Allow GitHub Actions to create and approve pull requests" permission.
- A PR created by `GITHUB_TOKEN` does not start check workflows; if they are needed — an App token.

## A token for another repository

`GITHUB_TOKEN` is issued only for its own repository. To write to `shop-config`:

| Option | Pros | Cons |
|---|---|---|
| A GitHub App + `actions/create-github-app-token@v3` | a short-lived token, access to chosen repositories, not tied to a person | an App must be created |
| A fine-grained PAT | simple | tied to a user, long-lived |
| A deploy key (SSH) with write access | one repository | a long-lived key, does not work with the API |

`create-github-app-token` v3 has the `client-id` input (recommended) and the legacy `app-id`; `repositories` limits the token to a list of repositories.

## Flux image automation

Instead of a commit from CI, Flux itself can update the tag. Syncing a directory:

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

Automatic tag updates:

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

And a marker in the overlay that tells Flux which field to change:

```yaml
images:
- name: ghcr.io/example/shop
  newTag: 1.5.0 # {"$imagepolicy": "flux-system:shop:tag"}
```

> ⚠️ Check: the `:tag` marker suffix for the `newTag` field in kustomization.yaml — the Flux guide verbatim shows a marker without a suffix on a Deployment's `image:` field, and the `newTag` variant could be confirmed only from a summary of the page.

In Argo CD, Argo CD Image Updater does the same: since version 1.0 it is configured with the `ImageUpdater` resource; the `argocd` write-back method (the default) changes the Application resource directly, `git` commits to the repository.

## Best practices

- Immutable tags or digests; never `latest`.
- Automatic updates for staging, a reviewed PR for production.
- Writes to the config repository — only with an App token with minimal access.
- The update script is idempotent and retries on races.
- Secrets in the config repository — only encrypted (SOPS, Sealed Secrets) or as references (External Secrets).

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [Kubernetes: GitOps — advanced theory](../../../kubernetes/modules/20-gitops/advanced.en.md) — auto-sync, self-heal, Helm and Kustomize as a source
- [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md) — `GITHUB_TOKEN` permissions
- [10 · Releases and versioning](../10-releases-and-versioning/overview.en.md) — which tags to use

## Sources

- [peter-evans/create-pull-request](https://github.com/peter-evans/create-pull-request)
- [actions/create-github-app-token](https://github.com/actions/create-github-app-token)
- [Flux: Automate image updates to Git](https://fluxcd.io/flux/guides/image-update/)
- [Flux: ImagePolicies](https://fluxcd.io/flux/components/image/imagepolicies/)
- [Flux: ImageUpdateAutomations](https://fluxcd.io/flux/components/image/imageupdateautomations/)
- [Argo CD Image Updater: Update methods](https://argocd-image-updater.readthedocs.io/en/stable/basics/update-methods/)
