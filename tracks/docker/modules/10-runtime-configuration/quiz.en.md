---
title: "Quiz: Runtime configuration"
lang: en
track: docker
kind: module
doc: quiz
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Quiz: Runtime configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which has priority: `-e B=override` or `B=two` from `--env-file`?

- A) An error
- B) `-e`
- C) `--env-file`
- D) Equal

<details><summary>Answer</summary>

**B.** In our run we got `override`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `-e A` without a value do?

- A) An empty string
- B) An error
- C) Takes the value from the shell environment
- D) Deletes the variable

<details><summary>Answer</summary>

**C.** We got `A=[fromhost]`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which statuses does a health check have?

- A) `ok`, `fail`
- B) `up`, `down`
- C) `ready`, `busy`
- D) `starting`, `healthy`, `unhealthy`

<details><summary>Answer</summary>

**D.** Until the first results — `starting`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Will Docker restart a container with status `unhealthy`?

- A) No, it is only a status
- B) Yes, at once
- C) Yes, after a minute
- D) Only with `--rm`

<details><summary>Answer</summary>

**A.** An orchestrator sets the reaction.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Where is it better to keep a database password?

- A) In the image name
- B) Pass at run time or as a secret file
- C) In the image `ENV`
- D) In `LABEL`

<details><summary>Answer</summary>

**B.** The image `ENV` is readable from metadata.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What enables `json-file` log rotation?

- A) `docker prune`
- B) Nothing, it is always on
- C) `--log-opt max-size` and `max-file`
- D) `--rotate`

<details><summary>Answer</summary>

**C.** Without `max-size` the log grows without limit.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to change a running container's memory limit?

- A) Impossible
- B) `docker restart --memory`
- C) `docker commit`
- D) `docker update --memory …`

<details><summary>Answer</summary>

**D.** And `--memory-swap` with it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What did `--ulimit nofile=256:256` do?

- A) Limited the process's open files
- B) Limited disk size
- C) Limited CPU
- D) Limited the network

<details><summary>Answer</summary>

**A.** `ulimit -n` inside showed 256.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What are labels for?

- A) Speeding up start
- B) Search, filtering and automation
- C) Encryption
- D) Resource limits

<details><summary>Answer</summary>

**B.** `--filter label=tier=web`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does `docker stats` show in the memory column?

- A) Only used
- B) The image size
- C) Used / limit
- D) Only the limit

<details><summary>Answer</summary>

**C.** In our run the limit was 128MiB.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is immutable for `docker update` on a running container?

- A) The memory limit
- B) The restart policy
- C) The CPU limit
- D) The image, environment variables, ports

<details><summary>Answer</summary>

**D.** Such changes require recreating the container.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why was the status `unhealthy` at 2 s although the service became ready later?

- A) Two failed checks in a row with a small `--health-retries`
- B) A Docker bug
- C) The network was down
- D) The disk was full

<details><summary>Answer</summary>

**A.** `--health-start-period` helps.
→ [Expert theory](expert.en.md)

</details>
