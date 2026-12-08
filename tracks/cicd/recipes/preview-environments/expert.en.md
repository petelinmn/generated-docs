---
title: "Preview environments for pull requests: expert"
lang: en
track: cicd
kind: recipe
doc: expert
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Preview environments for pull requests: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The full pipeline, security and alternatives.

## A label-gated pipeline with a comment

`.github/workflows/preview.yml`:

```yaml
name: preview
on:
  pull_request:
    types: [opened, synchronize, reopened, labeled]
permissions:
  contents: read
concurrency:
  group: preview-${{ github.event.pull_request.number }}
  cancel-in-progress: false
jobs:
  image:
    if: >-
      github.event.pull_request.head.repo.full_name == github.repository &&
      contains(github.event.pull_request.labels.*.name, 'preview')
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v7
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/build-push-action@v7
        with:
          push: true
          context: .
          tags: ghcr.io/${{ github.repository }}:pr-${{ github.event.pull_request.number }}-${{ github.event.pull_request.head.sha }}
  deploy:
    needs: image
    runs-on: ubuntu-latest
    permissions:
      contents: read
      pull-requests: write
    environment:
      name: preview-${{ github.event.pull_request.number }}
      url: https://pr-${{ github.event.pull_request.number }}.preview.example.com
    env:
      PR: ${{ github.event.pull_request.number }}
      SHA: ${{ github.event.pull_request.head.sha }}
    steps:
      - uses: actions/checkout@v7
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.PREVIEW_KUBE_CONFIG }}
      - run: bash preview-up.sh "$PR" "ghcr.io/${GITHUB_REPOSITORY,,}:pr-$PR-$SHA"
      - name: Comment once, then update
        run: |
          body="Preview: https://pr-$PR.preview.example.com (commit ${SHA::7})"
          gh pr comment "$PR" --body "$body" --edit-last --create-if-none
        env:
          GH_TOKEN: ${{ github.token }}
```

- An environment is created only for pull requests labelled `preview`, which saves resources.
- The tag contains the SHA: a new commit changes the pod template and triggers a rollout.
- `--edit-last --create-if-none` updates a single comment instead of adding one per push.
- `environment.url` shows a link in the pull request interface.
- Removal on `closed` and on schedule stays in separate workflows.

## Threat model

| Risk | Protection |
|---|---|
| Fork code obtains secrets | do not use `pull_request_target` with a checkout of PR code; exclude forks |
| Any branch author runs code in the cluster | a separate preview cluster with no route to production |
| A pod reads the cluster API | `automountServiceAccountToken: false` |
| Access to other services | a default-deny `NetworkPolicy` |
| Real data in previews | synthetic data and separate secrets |
| Pipeline credentials | rights limited to preview namespaces, short-lived tokens |

The right to create namespaces is cluster-wide: RBAC cannot restrict it to a name prefix. That takes admission policies or a separate cluster.

## Edge cases and alternatives

- A namespace may hang in `Terminating` because of finalizers: cleanup should notice.
- Images of closed pull requests pile up in the registry: clean them too.
- Run preview database migrations against a separate schema or database per environment.
- The `closed` event fires both on merge and on closing without merge.
- With a merge conflict, `pull_request` workflows do not run.

| Approach | Gain | Cost |
|---|---|---|
| A namespace per PR | cheap and fast | a shared control plane |
| A virtual cluster per PR | stronger isolation | more complex and costly |
| Argo CD ApplicationSet | declarative, cleanup built in | requires Argo CD |
| A PaaS with previews | almost no setup | vendor lock-in |

> ⚠️ Check: the GitHub workflows, `gh pr comment`, Ingress, `NetworkPolicy`, virtual clusters and ApplicationSet were not run.

## Interview questions

<details><summary>1. Why validate the PR number?</summary>

It goes into names and commands.

→ [basics](basics.en.md#up-and-down)

</details>

<details><summary>2. Why are forks excluded?</summary>

No secrets and untrusted code.

→ [basics](basics.en.md#the-workflow)

</details>

<details><summary>3. What does a quota do when exceeded?</summary>

Rejects pod creation.

→ [advanced](advanced.en.md#quotas)

</details>

<details><summary>4. Why a scheduled sweep?</summary>

The close event may fail.

→ [advanced](advanced.en.md#sweeping-orphans)

</details>

<details><summary>5. Why the SHA in the tag?</summary>

To trigger a rollout.

→ [expert](expert.en.md#a-label-gated-pipeline-with-a-comment)

</details>

<details><summary>6. Can RBAC allow creating only `pr-*`?</summary>

No.

→ [expert](expert.en.md#threat-model)

</details>

<details><summary>7. When does `closed` fire?</summary>

On merge and on close.

→ [expert](expert.en.md#edge-cases-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
- [GitHub CLI](../../tools/gh/overview.en.md)
- [Probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Resource quotas](https://kubernetes.io/docs/concepts/policy/resource-quotas/)
- [Events that trigger workflows: pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [Secure use of pull_request_target](https://docs.github.com/en/actions/reference/security/secure-use)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [gh pr comment](https://cli.github.com/manual/gh_pr_comment)
- [Pull Request Generator](https://argo-cd.readthedocs.io/en/stable/operator-manual/applicationset/Generators-Pull-Request/)
