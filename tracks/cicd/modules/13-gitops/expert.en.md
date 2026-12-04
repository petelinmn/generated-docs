---
title: "GitOps in the pipeline: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# GitOps in the pipeline: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The Argo CD reference (Application fields, statuses, commands) is in [Kubernetes: GitOps — expert theory](../../../kubernetes/modules/20-gitops/expert.en.md).

## Reference

### Where to keep "what runs where"

| Layout | How | When |
|---|---|---|
| Overlay directories on one branch | `overlays/<env>/kustomization.yaml` | by default |
| Separate Helm values per environment | `values-<env>.yaml` | Helm charts |
| Environment branches | `staging`, `production` | not recommended: drift, conflicts |
| A repository per environment/cluster | `config-prod`, `config-stage` | strict access separation |
| A monorepo (code + configuration) | a `deploy/` directory | small teams; risk of a CI loop |

### How the tag is updated

| Who | Mechanism | Pros | Cons |
|---|---|---|---|
| CI | a `newTag` commit / a PR | explicit, visible in CI history | needs a write token |
| Flux | `ImageRepository` + `ImagePolicy` + `ImageUpdateAutomation` | no code in CI | Flux needs registry access and Git write access |
| Argo CD Image Updater | the `ImageUpdater` resource; `argocd` or `git` write-back | no code in CI | `argocd` leaves no trace in Git |

### Flux 2.10 — resources

| Resource | API | Key fields |
|---|---|---|
| `GitRepository` | `source.toolkit.fluxcd.io/v1` | `url`, `ref.branch`, `interval`, `secretRef` |
| `Kustomization` | `kustomize.toolkit.fluxcd.io/v1` | `path`, `prune` (required), `sourceRef`, `interval` (at least 60 s), `targetNamespace` |
| `ImageRepository` | `image.toolkit.fluxcd.io/v1` | `image`, `interval` |
| `ImagePolicy` | `image.toolkit.fluxcd.io/v1` | `imageRepositoryRef`, `policy.semver.range` |
| `ImageUpdateAutomation` | `image.toolkit.fluxcd.io/v1` | `sourceRef`, `git.checkout`, `git.commit`, `git.push`, `update.path`; the strategy is `Setters` |

### Skipping CI with a commit

GitHub Actions skips workflows on `push` and `pull_request` if the commit message contains `[skip ci]`, `[ci skip]`, `[no ci]`, `[skip actions]` or `[actions skip]`, or the `skip-checks: true` trailer. The checks of such workflows stay Pending and may block a merge with required checks.

## Internals

1. CI publishes the image `ghcr.io/example/shop:sha-abc1234` and commits the tag to `shop-config`.
2. The agent polls the repository (or gets a webhook) and sees a new revision.
3. It renders the manifests (`kustomize build overlays/staging`) and compares them with the live objects.
4. It applies the difference; the Deployment starts a rolling update ([11 · Deployment strategies](../11-deployment-strategies/basics.en.md#recreate-and-rolling-update)).
5. The sync and health status is visible in the agent; CI does not know whether the rollout succeeded unless it asks the agent (the Argo CD CLI, notifications, a commit status).

Hence the main gap of GitOps: a green pipeline means "the tag is committed", not "the version works".

## Gotchas

### Mutable tags

`newTag: latest` never changes in Git. The agent does not notice a new image under the same tag, different nodes may hold different images, rollback through Git is impossible. Tags are a version or a SHA, for strict pinning — a digest (`digest:` in `images`).

### A CI loop

If the configuration lives in the same repository, a tag commit from CI starts CI again. `GITHUB_TOKEN` commits create no new runs, but an App token or a PAT do. Protection: a path filter (`paths-ignore: [deploy/**]`), `[skip ci]` in the message or a separate config repository.

### A race on push

Two pipelines, one config repository — the second push is rejected (`! [rejected] … (fetch first)`). Without a retry the rollout is silently lost. The fix is a [retry from the fresh state](advanced.en.md#pipeline-races).

### Rollback is a revert

A manual `kubectl rollout undo` in a cluster with self-heal is undone by the agent: Git still describes the new version. Rollback is `git revert` of the tag commit (or a PR with the old tag).

### actionlint and new action inputs

actionlint 1.7.12 knows an old list of `create-github-app-token` inputs and complains about the recommended `client-id`:

```console
$ actionlint .github/workflows/deliver.yml
deliver.yml:35:15: missing input "app-id" which is required by action "actions/create-github-app-token@v3". all required inputs are "app-id", "private-key" [action]
deliver.yml:38:11: input "client-id" is not defined in action "actions/create-github-app-token@v3". available inputs are "app-id", "github-api-url", "owner", … [action]
```

This is a false positive from an outdated built-in list; `app-id` passes the linter but is declared deprecated by the action itself.

### A green pipeline, a broken rollout

CI finished after the commit. If the new pod does not pass readiness, the pipeline does not find out. You need feedback: agent notifications, waiting for the sync status in a separate job or a commit status from the agent.

## Trade-offs and alternatives

- **Push from CI** — simpler, you see at once whether the rollout succeeded; the cost is cluster credentials in CI and drift.
- **GitOps with a commit from CI** — an explicit history and control in CI; the cost is a write token and races.
- **GitOps with image automation** — CI knows nothing about the rollout; the cost is less control, logic in the cluster.
- **Kargo and the like** — a separate promotion layer between environments on top of Argo CD.

## Interview questions

<details><summary>1. What is GitOps according to OpenGitOps?</summary>

Four principles: the desired state is declarative; stored versioned and immutable; agents pull it automatically; and continuously reconcile the system to it.

→ [basics](basics.en.md#what-is-gitops)

</details>

<details><summary>2. How does the pull model differ from push?</summary>

In push, CI applies changes to the cluster itself and holds its credentials. In pull, an agent in the cluster (Argo CD, Flux) reads Git and applies; CI only changes Git and has no cluster access.

→ [basics](basics.en.md#push-and-pull)

</details>

<details><summary>3. Why a separate config repository?</summary>

The history of "what runs where" is separate from code history, with its own access rights and review; CI tag commits do not clutter the code or trigger a build.

→ [basics](basics.en.md#two-repositories)

</details>

<details><summary>4. Why are environments overlay directories rather than branches?</summary>

Environment branches drift apart, merges between them conflict, and the difference between environments is hard to see. Directories on one branch are visible in one `diff`, promotion is a one-line change.

→ [basics](basics.en.md#environments-as-overlays)

</details>

<details><summary>5. How does CI tell GitOps about a new version?</summary>

It commits the new image tag into the environment's configuration (`images.newTag` in kustomization, Helm values) or opens a PR; the agent notices the commit and syncs.

→ [basics](basics.en.md#ci-changes-the-tag)

</details>

<details><summary>6. What happens if two pipelines update the config repository at the same time?</summary>

The second push is rejected as non-fast-forward. The script must start over from the fresh state and retry the push; changes to different files do not conflict.

→ [advanced](advanced.en.md#pipeline-races)

</details>

<details><summary>7. How do you promote a version to production in GitOps?</summary>

A PR to the config repository that moves the tag from staging to production; reviewing and merging the PR is the deployment decision.

→ [advanced](advanced.en.md#promotion-through-prs)

</details>

<details><summary>8. Which token does CI use to write to another repository?</summary>

`GITHUB_TOKEN` works only on its own repository. You need a GitHub App token (`actions/create-github-app-token`) with access to a specific repository or a fine-grained PAT; an App is preferable.

→ [advanced](advanced.en.md#a-token-for-another-repository)

</details>

<details><summary>9. What is Flux image automation?</summary>

`ImageRepository` scans the registry, `ImagePolicy` picks a tag (for example, by semver), `ImageUpdateAutomation` commits it to Git by markers in YAML — tag updates without CI.

→ [advanced](advanced.en.md#flux-image-automation)

</details>

<details><summary>10. Why does the `latest` tag break GitOps?</summary>

Nothing changes in Git when `latest` points to a new image: the agent sees no changes, rollback through Git is impossible, different nodes may run different things.

→ [expert](expert.en.md#mutable-tags)

</details>

<details><summary>11. How do you avoid looping a CI that commits itself?</summary>

`GITHUB_TOKEN` commits do not start workflows; with a PAT — a path filter, `[skip ci]` in the message or a separate config repository.

→ [expert](expert.en.md#a-ci-loop)

</details>

<details><summary>12. How do you roll back a deployment in GitOps?</summary>

`git revert` of the tag commit in the config repository; the agent returns the cluster. A manual rollback in the cluster will be undone by self-heal.

→ [expert](expert.en.md#rollback-is-a-revert)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/expert.en.md)
- [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)

## Sources

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Flux: Automate image updates to Git](https://fluxcd.io/flux/guides/image-update/)
- [Flux: GitRepositories](https://fluxcd.io/flux/components/source/gitrepositories/)
- [Argo CD Image Updater](https://argocd-image-updater.readthedocs.io/)
- [GitHub Docs: Skipping workflow runs](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/skip-workflow-runs)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
