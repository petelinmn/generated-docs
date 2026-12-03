---
title: "Quiz: Images and registries"
lang: en
track: docker
kind: module
doc: quiz
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Quiz: Images and registries

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `docker tag alpine:3.20 learn/alpine:custom` do?

- A) Removes `alpine:3.20`
- B) Adds a second name to the same image
- C) Copies the image
- D) Pulls a new image

<details><summary>Answer</summary>

**B.** No data is copied; the identifier is the same.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which tag is used when none is given?

- A) `stable`
- B) An error
- C) `latest`
- D) The newest

<details><summary>Answer</summary>

**C.** `latest` is the ordinary default tag.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How many layers does `alpine:3.20` have per `docker image inspect`?

- A) 0
- B) 5
- C) 8
- D) 1

<details><summary>Answer</summary>

**D.** In our run `layers=1`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to push an image to a registry at `localhost:15000`?

- A) Retag with `localhost:15000/…` and `push`
- B) `docker push alpine:3.20`
- C) Copy a tar into the registry folder
- D) `docker run --push`

<details><summary>Answer</summary>

**A.** The registry address is part of the image name.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `docker diff` show after a file is written in a container?

- A) Nothing
- B) `A /path` — an added file
- C) The image size
- D) The list of layers

<details><summary>Answer</summary>

**B.** `A` is added, `C` changed, `D` deleted.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why is a digest needed?

- A) A download limit
- B) A registry password
- C) An immutable reference to specific content
- D) A short image name

<details><summary>Answer</summary>

**C.** A tag can be redirected; a digest cannot.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How does `docker save` differ from `docker export`?

- A) They are the same
- B) `export` keeps tags
- C) `save` works only with containers
- D) `save` keeps the whole image with layers; `export` — a flat container file system

<details><summary>Answer</summary>

**D.** `export` loses history and configuration.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `docker rmi` do for an image with two tags by one of them?

- A) Removes only that tag
- B) Removes the whole image
- C) An error
- D) Removes containers

<details><summary>Answer</summary>

**A.** The image is deleted when no tags and containers remain.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why can't `alpine:3.20` be pushed to your registry without `docker tag`?

- A) Registries accept only `latest`
- B) The name has no address of your registry; it means Docker Hub
- C) The image is too small
- D) The `--force` flag is needed

<details><summary>Answer</summary>

**B.** Without an address Docker targets `docker.io/library/alpine`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What happens if a secret is written into a layer and removed by the next command?

- A) The image fails to build
- B) The secret is encrypted
- C) It stays in the earlier layer and is readable
- D) It disappears from the image

<details><summary>Answer</summary>

**C.** Layers are immutable; deletion adds a whiteout on top.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What is a whiteout in a layer?

- A) An empty layer
- B) A compressed layer
- C) An encrypted file
- D) A marker deleting a file from lower layers

<details><summary>Answer</summary>

**D.** The union file system hides files by this marker.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How does Docker pick an image from a multi-architecture tag?

- A) It takes the manifest from the index for the host platform
- B) Always `amd64`
- C) A random one
- D) It pulls all of them

<details><summary>Answer</summary>

**A.** A tag points to an index of manifests per platform.
→ [Expert theory](expert.en.md)

</details>
