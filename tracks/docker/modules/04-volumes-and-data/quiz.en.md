---
title: "Quiz: Volumes and data"
lang: en
track: docker
kind: module
doc: quiz
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Quiz: Volumes and data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What remains after `docker run --rm -v learn-vol:/data …` and the container's removal?

- A) Only logs
- B) The `learn-vol` volume with the data
- C) Nothing
- D) Only the image

<details><summary>Answer</summary>

**B.** A volume lives apart from the container.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a bind mount?

- A) An in-memory file system
- B) A network disk
- C) Attaching a specific host folder
- D) A Docker-managed volume

<details><summary>Answer</summary>

**C.** The source is an absolute host path.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `:ro` give?

- A) Speed-up
- B) Encryption
- C) A backup
- D) A read-only mount

<details><summary>Answer</summary>

**D.** Writing gives `Read-only file system`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens to data in `--tmpfs`?

- A) They vanish when the container stops
- B) They are kept in a volume
- C) They are written to the host disk
- D) They go into the image

<details><summary>Answer</summary>

**A.** tmpfs is memory.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How to distinguish a volume from a bind mount in `-v`?

- A) By the first letter
- B) A name without a slash is a volume, a path is a bind mount
- C) By the extension
- D) You cannot

<details><summary>Answer</summary>

**B.** `data:/x` is a volume, `./data:/x` a folder.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which values does `type=` take in `--mount`?

- A) `local`, `remote`
- B) Only `volume`
- C) `volume`, `bind`, `tmpfs`
- D) `disk`, `net`, `ram`

<details><summary>Answer</summary>

**C.** The three mount types correspond to `-v` and `--tmpfs`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to safely back up a volume?

- A) By copying from /var/lib/docker
- B) With a `docker backup` command
- C) By stopping Docker
- D) With a temporary container running `tar`

<details><summary>Answer</summary>

**D.** The storage path depends on the environment.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why might a process be denied write access to a volume?

- A) A UID/GID mismatch of the file owner
- B) The volume is always full
- C) `--rm` is needed
- D) A volume is read-only by default

<details><summary>Answer</summary>

**A.** Permissions are by numeric UID/GID.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does Docker do when an empty volume is mounted over a folder with image files?

- A) An error
- B) Copies the image files into the volume
- C) Hides the files forever
- D) Deletes the image files

<details><summary>Answer</summary>

**B.** This does not happen for a bind mount.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Can one volume be attached to two containers?

- A) Only read-only
- B) Only in Compose
- C) Yes
- D) No

<details><summary>Answer</summary>

**C.** Parallel writes are coordinated by the application.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Where do anonymous volumes come from?

- A) From `docker volume create`
- B) From `--tmpfs`
- C) From `docker commit`
- D) `VOLUME` in the image or `-v /path`

<details><summary>Answer</summary>

**D.** They get random names and pile up.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does `docker volume prune` do?

- A) Removes volumes not used by any container
- B) Removes all volumes
- C) Compresses volumes
- D) Copies volumes

<details><summary>Answer</summary>

**A.** Dangerous on a shared machine.
→ [Expert theory](expert.en.md)

</details>
