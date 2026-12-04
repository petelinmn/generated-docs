---
title: "Quiz: GitOps in the pipeline"
lang: en
track: cicd
kind: module
doc: quiz
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Quiz: GitOps in the pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does CI do in the GitOps pull model?

- A) Nothing: the agent does everything
- B) Publishes the image and changes the tag in the configuration repository
- C) Runs `kubectl apply` in production
- D) Stores the cluster kubeconfig

<details><summary>Answer</summary>

**B.** The agent in the cluster applies.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why keep environments as overlay directories rather than branches?

- A) Directories sync faster
- B) kustomize requires it
- C) The difference is visible in one diff, promotion is one line, no merge conflicts
- D) Argo CD does not support branches

<details><summary>Answer</summary>

**C.** Environment branches drift apart.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is `newTag: latest` a mistake in GitOps?

- A) kustomize does not support latest
- B) latest downloads slower
- C) It is not a mistake
- D) Git does not change, and the agent sees no new version

<details><summary>Answer</summary>

**D.** An immutable tag or digest is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where are the cluster credentials in the pull model?

- A) Only inside the cluster, with the agent
- B) In CI secrets
- C) In the configuration repository
- D) With every developer

<details><summary>Answer</summary>

**A.** CI has no cluster access.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Which OpenGitOps principle describes constant state alignment?

- A) Pulled Automatically
- B) Continuously Reconciled
- C) Declarative
- D) Versioned and Immutable

<details><summary>Answer</summary>

**B.** Agents compare actual and desired state.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 The second pipeline got `! [rejected] main -> main (fetch first)`. What should the script do?

- A) Fail and wait for a person
- B) Nothing: the change is already applied
- C) Take the fresh state, repeat the change and push
- D) `git push --force`

<details><summary>Answer</summary>

**C.** Force would wipe out another rollout.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which token is best for writing to another config repository from Actions?

- A) `GITHUB_TOKEN`
- B) A user's password
- C) A classic PAT with the `repo` scope
- D) A GitHub App token for one repository

<details><summary>Answer</summary>

**D.** `GITHUB_TOKEN` only works on its own repository.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does merging a promotion PR to production decide?

- A) That the version is rolled out to production
- B) That the image will be rebuilt
- C) That tests are skipped
- D) Nothing: the rollout already happened

<details><summary>Answer</summary>

**A.** After the merge the agent syncs production.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Which Flux resource picks a tag by semver?

- A) `GitRepository`
- B) `ImagePolicy`
- C) `ImageRepository`
- D) `ImageUpdateAutomation`

<details><summary>Answer</summary>

**B.** `ImageRepository` scans, `ImageUpdateAutomation` commits.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 The update script runs a second time with the same tag. What is right?

- A) Fail with an error
- B) Roll the tag back
- C) Commit nothing
- D) Make an empty commit

<details><summary>Answer</summary>

**C.** `staging already at 1.5.1`: idempotency.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 The configuration is in the same repository, CI commits the tag with an App token. What happens?

- A) Nothing: CI commits do not start workflows
- B) The push is rejected
- C) Argo CD reverts the commit
- D) The commit starts CI again — a path filter or `[skip ci]` is needed

<details><summary>Answer</summary>

**D.** Only `GITHUB_TOKEN` creates no new runs.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 An engineer ran `kubectl rollout undo` in a cluster with self-heal. What happens?

- A) The agent restores the version from Git
- B) The rollback persists
- C) Git updates automatically
- D) The cluster stops

<details><summary>Answer</summary>

**A.** Rollback in GitOps is `git revert`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 The pipeline is green, but the new pod does not start. Why did CI not notice?

- A) CI always notices this
- B) CI ended at the tag commit; the agent does the rollout
- C) A kustomize bug
- D) `fetch-depth: 0` is needed

<details><summary>Answer</summary>

**B.** Feedback from the agent is needed.
→ [Expert theory](expert.en.md)

</details>
