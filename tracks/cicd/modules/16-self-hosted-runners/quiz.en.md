---
title: "Quiz: Self-hosted runners"
lang: en
track: cicd
kind: module
doc: quiz
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-04
---

# Quiz: Self-hosted runners

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What are the network requirements of a self-hosted runner?

- A) SSH access from GitHub
- B) Outbound HTTPS 443 to GitHub; no inbound ports are needed
- C) Inbound port 443 for webhooks
- D) A public IP

<details><summary>Answer</summary>

**B.** The runner polls GitHub itself.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Runners: A `[self-hosted, Linux, X64]`, B `[self-hosted, Linux, ARM64, gpu]`. Where does `runs-on: [self-hosted, linux, gpu]` go?

- A) To neither: label case does not match
- B) To any idle one
- C) Only to B
- D) To A and B

<details><summary>Answer</summary>

**C.** All labels are required; case does not matter.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 There is no matching runner. What happens to the job?

- A) It goes to GitHub-hosted
- B) It fails immediately
- C) It is skipped
- D) It waits in the queue; fails after 24 hours

<details><summary>Answer</summary>

**D.** The queue waits for a runner.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why are self-hosted runners not recommended for public repositories?

- A) Code of PRs from forks runs on your machine
- B) They are slower
- C) They are paid
- D) GitHub forbids them

<details><summary>Answer</summary>

**A.** Malicious code can stay on the machine.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Job A put a fake `pip` into `~/bin`. What does job B see on the same persistent runner?

- A) Job B will not start
- B) The fake, if `~/bin` is in `PATH`
- C) A clean machine
- D) A permission error

<details><summary>Answer</summary>

**B.** State persists between jobs.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `--ephemeral` do?

- A) Disables logs
- B) Runs jobs in a container
- C) The runner runs one job and is de-registered
- D) Cleans the machine after the job

<details><summary>Answer</summary>

**C.** Destroying the machine is the automation's job.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What goes into `runs-on` for ARC?

- A) `self-hosted`
- B) The namespace name
- C) The pod name
- D) The scale set name (the Helm release name or `runnerScaleSetName`)

<details><summary>Answer</summary>

**D.** ARC does not support the `self-hosted` label.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `minRunners: 0` mean?

- A) No idle runners, a pod is created per job
- B) The scale set is disabled
- C) No upper limit
- D) Runners are persistent

<details><summary>Answer</summary>

**A.** The cost is a cold start.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is a JIT runner more convenient than regular registration?

- A) It needs no network
- B) The configuration comes from the API, the machine needs no registration token
- C) It is persistent
- D) It is free

<details><summary>Answer</summary>

**B.** The `generate-jitconfig` endpoint.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 `runs-on: { group: build-runners, labels: [linux] }`. Which runner matches?

- A) Any from the group
- B) A GitHub-hosted linux one
- C) A runner from the build-runners group with the linux label
- D) Any with the linux label

<details><summary>Answer</summary>

**C.** Both the group and the labels are required.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 A runner with `--disableupdate` was not updated for 70 days after a new version. What happens?

- A) It updates itself
- B) Nothing
- C) It is removed after 14 days
- D) GitHub stops assigning jobs to it

<details><summary>Answer</summary>

**D.** The limit is 63 days.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is mounting `/var/run/docker.sock` into a runner dangerous?

- A) Any job gets root on the host
- B) Docker becomes slower
- C) The socket is not reachable from a container
- D) It is not dangerous

<details><summary>Answer</summary>

**A.** `docker run -v /:/host`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 actionlint: `label "gpu" is unknown`. What to do?

- A) It is a GitHub error
- B) List the label in `.github/actionlint.yaml` under `self-hosted-runner.labels`
- C) Rename the label to `self-hosted`
- D) Remove `runs-on`

<details><summary>Answer</summary>

**B.** actionlint does not know your labels.
→ [Expert theory](expert.en.md)

</details>
