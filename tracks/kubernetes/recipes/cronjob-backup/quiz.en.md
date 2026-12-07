---
title: "Quiz: Backups with a CronJob"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: cronjob-backup
part: 2
tags: [cronjob,job,backup,postgresql,pg-dump,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Quiz: Backups with a CronJob

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a CronJob create on schedule?

- A) A PVC
- B) A Job
- C) A Deployment
- D) A Service

<details><summary>Answer</summary>

**B.** The Job then creates a pod.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How do you run a backup manually?

- A) `kubectl exec cronjob`
- B) You cannot
- C) `kubectl create job --from=cronjob/pg-backup x`
- D) `kubectl run cronjob`

<details><summary>Answer</summary>

**C.** The `jobTemplate` is used.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where are the copies kept in the recipe?

- A) In the database pod
- B) In a Secret
- C) In the image
- D) On a separate PVC

<details><summary>Answer</summary>

**D.** The Job pod is temporary.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which tool restores a `-Fc` format dump?

- A) `pg_restore`
- B) `psql`
- C) `pg_dump`
- D) `kubectl cp`

<details><summary>Answer</summary>

**A.** `psql` reads only plain SQL.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `concurrencyPolicy: Forbid` do?

- A) Disables the schedule
- B) Skips a run while the previous one is unfinished
- C) Kills the previous one
- D) Runs in parallel

<details><summary>Answer</summary>

**B.** `Replace` kills the previous one.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens to the `.part` file if the dump fails?

- A) The volume is deleted
- B) The CronJob is deleted
- C) It is not renamed to `.dump`
- D) It becomes a good copy

<details><summary>Answer</summary>

**C.** `set -e` stops the script.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which `restartPolicy` is forbidden for a Job?

- A) `Never`
- B) `OnFailure`
- C) All are allowed
- D) `Always`

<details><summary>Answer</summary>

**D.** A Job has to finish.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is needed to learn about a failed backup?

- A) Monitoring Jobs and `lastSuccessfulTime`
- B) Nothing, the CronJob sends mail
- C) A liveness probe
- D) A PDB

<details><summary>Answer</summary>

**A.** A CronJob sends no notifications.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why must a CronJob task be idempotent?

- A) Because of DNS
- B) A run may be repeated
- C) It is faster
- D) The PVC requires it

<details><summary>Answer</summary>

**B.** There is no exactly-once guarantee.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What is not part of a `pg_dump` of one database?

- A) Indexes
- B) Data
- C) Cluster roles
- D) Tables

<details><summary>Answer</summary>

**C.** Use `pg_dumpall` for roles.
→ [Expert theory](expert.en.md)

</details>
