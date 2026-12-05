---
title: "Quiz: An application with a database in Compose"
lang: en
track: docker
kind: recipe
doc: quiz
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Quiz: An application with a database in Compose

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does the application reach the database in Compose?

- A) Through host `127.0.0.1:5432`
- B) By the service name `db`
- C) By `localhost`
- D) By the container IP, manually

<details><summary>Answer</summary>

**B.** The project network has DNS by service name.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What keeps the database data between container recreations?

- A) An environment variable
- B) The build cache
- C) A named volume
- D) An image layer

<details><summary>Answer</summary>

**C.** A volume lives separately from the container.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `pg_isready` check?

- A) The database size
- B) The version
- C) The password
- D) That PostgreSQL is ready to accept connections

<details><summary>Answer</summary>

**D.** For the `healthcheck`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `docker compose down` do by default?

- A) Removes containers and the network, volumes stay
- B) Removes volumes too
- C) Only stops
- D) Removes images

<details><summary>Answer</summary>

**A.** Only `-v` removes volumes.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `depends_on` without `condition` do?

- A) Nothing
- B) Waits only for the container to start
- C) Waits for `healthy`
- D) Waits for connections to be accepted

<details><summary>Answer</summary>

**B.** Database readiness must be checked separately.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you reset the database data fully?

- A) `docker compose stop`
- B) `docker compose build`
- C) `docker compose down -v`
- D) `docker compose restart`

<details><summary>Answer</summary>

**C.** It removes the `pgdata` volume.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why should you not publish port `5432` outside?

- A) It is forbidden in Compose
- B) The port cannot be opened
- C) It speeds up the database
- D) The database becomes reachable from outside for no reason

<details><summary>Answer</summary>

**D.** The application is fine with the internal network.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `up --wait` give?

- A) Waiting for the `healthy` state
- B) Rebuilding images
- C) A restart
- D) A cleanup

<details><summary>Answer</summary>

**A.** A script continues when the stand is ready.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why does changing `POSTGRES_PASSWORD` on an existing volume have no effect?

- A) The password is cached in the image
- B) The password applies only at the first cluster initialization
- C) The variable is not read
- D) Compose forbids it

<details><summary>Answer</summary>

**B.** The saved data is used later.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Is changing the postgres image tag enough for a major upgrade?

- A) Yes, but only with `-v`
- B) No, the service name must change
- C) No, a data migration is needed
- D) Yes, always

<details><summary>Answer</summary>

**C.** The data format is incompatible between major versions.
→ [Expert theory](expert.en.md)

</details>
