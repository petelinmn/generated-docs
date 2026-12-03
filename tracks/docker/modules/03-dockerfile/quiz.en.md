---
title: "Quiz: Dockerfile"
lang: en
track: docker
kind: module
doc: quiz
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Quiz: Dockerfile

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `CACHED` mean in build output?

- A) The image was pulled from a registry
- B) The step was taken from the cache without running
- C) The step failed
- D) The step was skipped by an instruction

<details><summary>Answer</summary>

**B.** The cache is used if the instruction and input files did not change.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why are dependencies copied and installed before `COPY . .`?

- A) To make the image twice smaller
- B) To speed up container start
- C) So a code change does not reset the install cache
- D) The syntax requires it

<details><summary>Answer</summary>

**C.** The install step depends only on the dependency file.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens on `docker run learn/app:2 --custom 42`?

- A) `ENTRYPOINT` is replaced
- B) An error: arguments are not allowed
- C) The arguments are appended to `CMD`
- D) `CMD` is replaced by `--custom 42`, `ENTRYPOINT` stays

<details><summary>Answer</summary>

**D.** We got `app started with args: ['--custom', '42']`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to replace `ENTRYPOINT` at run time?

- A) `--entrypoint`
- B) With arguments after the image
- C) `-e ENTRYPOINT=…`
- D) It is impossible

<details><summary>Answer</summary>

**A.** Arguments replace only `CMD`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does the dot in `docker build -t learn/app:1 .` mean?

- A) A typo
- B) The build context — the current folder
- C) The image name
- D) The platform

<details><summary>Answer</summary>

**B.** `COPY` sees only the context files.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What goes into the image if `.dockerignore` lists `big/` and the Dockerfile has `COPY . /ctx`?

- A) Nothing
- B) Everything including `big/`
- C) Everything except the `big/` folder
- D) Only `big/`

<details><summary>Answer</summary>

**C.** In our run `ls -A /ctx` did not show `big`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which process is PID 1 for `CMD sleep 300 && echo done`?

- A) `sleep 300`
- B) `docker-init`
- C) `echo done`
- D) `/bin/sh -c …`

<details><summary>Answer</summary>

**D.** The shell form starts a shell; `sleep` is its child.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to stop `sleep 300` in the exec form quickly?

- A) Run with `--init`
- B) Use the shell form
- C) Add `EXPOSE`
- D) Increase `-t`

<details><summary>Answer</summary>

**A.** `docker-init` forwards SIGTERM; in our measurement the stop was fast.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why are `RUN apt-get update` and `install` better in one `RUN`?

- A) It saves ports
- B) A separate `update` is cached and goes stale
- C) It starts faster
- D) The syntax requires it

<details><summary>Answer</summary>

**B.** The cache does not know the package index is stale.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What does `WORKDIR /app` do?

- A) Copies files
- B) Publishes a port
- C) Sets the working folder and creates it
- D) Mounts a volume

<details><summary>Answer</summary>

**C.** It also becomes the container process's folder.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Does `EXPOSE 80` publish a port on the host?

- A) Yes, port 80
- B) Yes, a random port
- C) Yes, on localhost only
- D) No, it is documentation

<details><summary>Answer</summary>

**D.** Publishing is done by `-p` or `-P`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What happens if a Dockerfile has two `CMD`s?

- A) The last one counts
- B) A build error
- C) Both run
- D) The first one counts

<details><summary>Answer</summary>

**A.** Only the last `CMD` ends up in the configuration.
→ [Expert theory](expert.en.md)

</details>
