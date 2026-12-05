---
title: "Quiz: Containerizing a Python application"
lang: en
track: docker
kind: recipe
doc: quiz
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Quiz: Containerizing a Python application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is `COPY requirements.txt` placed before `COPY app.py`?

- A) It makes no difference
- B) To cache the dependency layer
- C) pip requires it
- D) For start-up speed

<details><summary>Answer</summary>

**B.** The layer is rebuilt only if the file changed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is the process uid in a container by default?

- A) 10001
- B) 65534
- C) 0 (root)
- D) 1000

<details><summary>Answer</summary>

**C.** Until `USER` is set.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `docker inspect --format '{{.State.Health.Status}}'` show?

- A) The image size
- B) The port
- C) The Docker version
- D) The healthcheck state

<details><summary>Answer</summary>

**D.** `starting`, `healthy` or `unhealthy`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `.dockerignore` exclude?

- A) Files from the build context
- B) Layers from the image
- C) Volumes
- D) Ports

<details><summary>Answer</summary>

**A.** A smaller context and no secrets.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why is `CMD ["gunicorn", ...]` better than `CMD gunicorn ...`?

- A) Only it works
- B) The process gets signals directly
- C) It is faster
- D) It is shorter

<details><summary>Answer</summary>

**B.** The shell form runs `/bin/sh -c`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens with `USER app` before `pip install`?

- A) The image shrinks
- B) The cache resets
- C) Installing into system directories fails
- D) Everything works

<details><summary>Answer</summary>

**C.** Write permission is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--start-period` give in `HEALTHCHECK`?

- A) The check interval
- B) The command timeout
- C) The number of workers
- D) Start-up time during which failures do not count

<details><summary>Answer</summary>

**D.** Otherwise the application is "unhealthy" while starting.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does Docker do with an `unhealthy` container without an orchestrator?

- A) Nothing, the status is informational
- B) Restarts it
- C) Deletes it
- D) Stops everything

<details><summary>Answer</summary>

**A.** The restart decision is taken by an orchestrator.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 When is a `COPY` layer considered cached?

- A) If the time did not change
- B) If neither the instruction nor the file contents changed
- C) If the file name did not change
- D) Always

<details><summary>Answer</summary>

**B.** The contents are compared.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why does `latest` harm reproducibility?

- A) It is forbidden
- B) It is bigger
- C) The tag can point to different images at different times
- D) It is slower

<details><summary>Answer</summary>

**C.** Pin a version or a digest.
→ [Expert theory](expert.en.md)

</details>
