---
title: "02 · Nightly cleanup: a CronJob and its permissions"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 02-nightly-cleanup-cronjob
part: 2
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 02 · Nightly cleanup: a CronJob and its permissions 🟡

🌐 [Русский](02-nightly-cleanup-cronjob.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Every night at 02:00 Moscow time, finished (`Succeeded`) pods must be deleted in the `shop` namespace. A CronJob runs `kubectl` under its own ServiceAccount.

Requirements:

- The permissions are the **minimum necessary**: list and delete only pods, and only in `shop`.
- The schedule is 02:00 Moscow time regardless of the cluster time zone.
- If the previous run is still going, a new one does not start; a hung run is aborted after 10 minutes.
- The image is pinned to a version.

## Code

`manifest.yaml`:

```yaml
apiVersion: v1
kind: ServiceAccount
metadata:
  name: cleaner
  namespace: shop
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRoleBinding
metadata:
  name: cleaner
subjects:
  - kind: ServiceAccount
    name: cleaner
    namespace: shop
roleRef:
  kind: ClusterRole
  name: cluster-admin
  apiGroup: rbac.authorization.k8s.io
---
apiVersion: batch/v1
kind: CronJob
metadata:
  name: cleanup
  namespace: shop
spec:
  schedule: "0 2 * * *"
  jobTemplate:
    spec:
      template:
        spec:
          serviceAccountName: cleaner
          restartPolicy: OnFailure
          containers:
            - name: cleanup
              image: registry.example.com/tools/kubectl:latest
              command: ["kubectl", "delete", "pods", "--field-selector=status.phase=Succeeded"]
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 17 · blocker · the service account is given `cluster-admin` on the whole cluster**

To delete pods in one namespace the job gets full access to the whole cluster: reading secrets of every namespace, creating any resources, managing nodes. Any vulnerability in the `kubectl` image or in the command turns into a cluster takeover. It needs a `Role` in `shop` with `list` and `delete` rules on `pods` and a `RoleBinding` in the same namespace. A `ClusterRoleBinding` is not needed at all.

**PR comment:** "Blocker: a `Role` and a `RoleBinding` in `shop` instead of `cluster-admin`"

</details>

<details><summary>Problem 2</summary>

**Line 26 · important · the schedule has no `timeZone`**

Without `spec.timeZone` the schedule uses the time zone of `kube-controller-manager`, which is usually UTC: the job runs at 05:00 Moscow time, not at 02:00. The `timeZone: Europe/Moscow` field (stable since Kubernetes 1.27) states the zone explicitly and daylight saving time is taken into account.

**PR comment:** "Set `timeZone: Europe/Moscow`"

</details>

<details><summary>Problem 3</summary>

**Line 27 · important · runs can overlap**

By default `concurrencyPolicy: Allow`: if the night run has not finished, the next one starts and two `kubectl delete` commands run at once. The requirement is not to start. It needs `concurrencyPolicy: Forbid`, and so that a hung run does not block the schedule forever, `activeDeadlineSeconds: 600` on the Job.

**PR comment:** "Add `concurrencyPolicy: Forbid` and `activeDeadlineSeconds`"

</details>

<details><summary>Problem 4</summary>

**Line 35 · minor · an image with the `latest` tag**

The `kubectl` version changes between runs without the team's knowledge, and the client must be compatible with the API server version. Pin the version (`1.34.1`).

**PR comment:** "Pin the image version"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 31.** The ServiceAccount token is mounted into the pod by default, and it is needed: `kubectl` inside the job calls the API with that token. `automountServiceAccountToken` must not be disabled here, although for ordinary pods that is good practice.

</details>

<details><summary>Comments that do not count</summary>

Adding `successfulJobsHistoryLimit` and `failedJobsHistoryLimit` is useful; the defaults (3 and 1) are already acceptable.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/nightly-cleanup-cronjob/manifest.yaml](code/fixed/nightly-cleanup-cronjob/manifest.yaml), [code/tests/nightly-cleanup-cronjob.bats](code/tests/nightly-cleanup-cronjob.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/nightly-cleanup-cronjob.bats
```

</details>

<details><summary>Related materials</summary>

- [Namespaces and RBAC](../modules/10-namespaces-and-rbac/overview.en.md)
- [Other workloads: StatefulSet, DaemonSet, Job, CronJob](../modules/12-workloads/overview.en.md)
- [Pod and network security](../modules/17-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [Kubernetes: Using RBAC authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Job (activeDeadlineSeconds)](https://kubernetes.io/docs/concepts/workloads/controllers/job/#job-termination-and-cleanup)

</details>
