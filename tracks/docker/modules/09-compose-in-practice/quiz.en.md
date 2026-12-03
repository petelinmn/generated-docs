---
title: "Quiz: Compose in practice"
lang: en
track: docker
kind: module
doc: quiz
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Quiz: Compose in practice

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to make `client` wait for `api` to be healthy?

- A) `restart: always`
- B) `depends_on` with `condition: service_healthy` and a `healthcheck` on `api`
- C) `sleep` in `client`
- D) `ports` on `api`

<details><summary>Answer</summary>

**B.** The short `depends_on` sets only the order.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why `$$GREETING` in `command`?

- A) For double substitution
- B) To hide the variable
- C) So the substitution happens inside the container, not by Compose
- D) A typo

<details><summary>Answer</summary>

**C.** `$$` becomes a single `$`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Will the `debug` service start on `docker compose up`?

- A) Yes
- B) Only on Linux
- C) Only with `-d`
- D) No, `--profile debug` is needed

<details><summary>Answer</summary>

**D.** Services with a profile are enabled explicitly.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What wins: `GREETING` in the shell or in `.env`?

- A) The shell
- B) `.env`
- C) The default value
- D) A random one

<details><summary>Answer</summary>

**A.** In our run we got `GREETING=shell`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `docker compose config` show?

- A) Images
- B) The result after file merging and substitution
- C) Logs
- D) Container status

<details><summary>Answer</summary>

**B.** Useful for checks in CI.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is a safer way to pass a secret than `environment`?

- A) `command`
- B) `labels`
- C) `secrets`: a file in `/run/secrets`
- D) `ARG`

<details><summary>Answer</summary>

**C.** Not visible in environment variables.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to combine two Compose files?

- A) `cat a b`
- B) Impossible
- C) `docker compose merge`
- D) `-f a.yaml -f b.yaml`

<details><summary>Answer</summary>

**D.** Later ones override earlier ones.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `include:` do?

- A) Attaches another compose file as part of the project
- B) Enables a profile
- C) Imports an image
- D) Enables logs

<details><summary>Answer</summary>

**A.** Handy for shared services.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What if `depends_on` uses `service_healthy` but there is no `healthcheck`?

- A) The service starts without waiting
- B) The condition cannot be met, the project will not come up
- C) Nothing
- D) A check is created automatically

<details><summary>Answer</summary>

**B.** An explicit health check is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Why is `client` in `exited` not an error?

- A) Out of memory
- B) The network is down
- C) It is a one-shot command that finished
- D) Compose crashed

<details><summary>Answer</summary>

**C.** The exit code is visible in `ps -a`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Who runs the `healthcheck` command?

- A) Compose on the host
- B) The registry
- C) The browser
- D) Docker Engine inside the container

<details><summary>Answer</summary>

**D.** So the utilities must be in the image.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How are lists and scalars combined when merging files?

- A) Lists are combined, scalars are replaced
- B) Everything is replaced
- C) Everything is combined
- D) The first file is taken

<details><summary>Answer</summary>

**A.** So the `-f` order matters.
→ [Expert theory](expert.en.md)

</details>
