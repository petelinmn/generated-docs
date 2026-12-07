---
title: "Quiz: A web application with a database"
lang: en
track: kubernetes
kind: recipe
doc: quiz
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Quiz: A web application with a database

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which object runs the database in this recipe?

- A) Job
- B) StatefulSet
- C) Deployment
- D) DaemonSet

<details><summary>Answer</summary>

**B.** A stable name and a volume are needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How does the application find the database?

- A) Via `localhost`
- B) Via a ConfigMap with an IP
- C) By the Service DNS name `db`
- D) By the pod IP

<details><summary>Answer</summary>

**C.** Pod IPs change.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where is the password kept?

- A) In the application image
- B) In the Deployment as plain text
- C) In the Service
- D) In a Secret

<details><summary>Answer</summary>

**D.** The Secret is passed via `envFrom`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What survives deleting the pod `db-0`?

- A) The data in the PVC
- B) Process memory
- C) The pod IP
- D) Nothing

<details><summary>Answer</summary>

**A.** The new pod gets the same PVC.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does the application readiness probe do when the database is down?

- A) Nothing
- B) Removes the pod from the Service
- C) Restarts the pod
- D) Deletes the Deployment

<details><summary>Answer</summary>

**B.** Restarting is the job of liveness.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does the application liveness not touch the database?

- A) It makes the build faster
- B) The database does not speak HTTP
- C) So a database outage does not restart all pods
- D) Kubernetes forbids it

<details><summary>Answer</summary>

**C.** Otherwise there are cascading restarts.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is `PGDATA` set to a subdirectory?

- A) To speed up queries
- B) Kubernetes requires it
- C) For replication
- D) The volume root may be non-empty

<details><summary>Answer</summary>

**D.** PostgreSQL initializes only an empty directory.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `base64 -d` return for a Secret value?

- A) The original text
- B) A hash
- C) Encrypted bytes
- D) An error

<details><summary>Answer</summary>

**A.** base64 is not encryption.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `replicas: 3` give this StatefulSet?

- A) One database with three data copies
- B) Three independent databases
- C) Primary-replica replication
- D) Sharding

<details><summary>Answer</summary>

**B.** Replication is set up by an operator or by you.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 You changed `POSTGRES_PASSWORD` in the Secret and restarted the pod. Which password does the database have?

- A) Empty
- B) The database will not start
- C) The old one: the variable counts only at first initialization
- D) The new one

<details><summary>Answer</summary>

**C.** The password is changed with SQL.
→ [Expert theory](expert.en.md)

</details>
