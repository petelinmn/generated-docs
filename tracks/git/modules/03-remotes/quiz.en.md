---
title: "Quiz: Remote repositories"
lang: en
track: git
kind: module
doc: quiz
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Quiz: Remote repositories

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `git clone` do?

- A) Downloads only the latest files
- B) Copies the repository with history and configures `origin`
- C) Creates a branch on the server
- D) Sends your repository

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does `git fetch` change your branches?

<details><summary>Answer</summary>

No, only tracking references such as `origin/main`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is a `push` rejected?

- A) There are no commits
- B) The server has commits you do not have
- C) The branch is called `main`
- D) No tag was given

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟡 What does `-u` do in `git push -u origin feature`?

<details><summary>Answer</summary>

Remembers the upstream so that plain `git push` and `git pull` work afterwards.
→ [Advanced](advanced.en.md)

</details>

## 5. 🟡 A branch was deleted on the server but `git branch -r` still shows it. What do you run?

<details><summary>Answer</summary>

`git fetch --prune`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the second `ls-remote` print?

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

<details><summary>Answer</summary>

A reference to the tag object and a line with `^{}`, the commit. Before the tag is pushed explicitly the output is empty.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements about `pull`

- [ ] A) It is `fetch` plus combining
- [ ] B) `--rebase` creates a merge commit
- [ ] C) `--ff-only` refuses when histories diverged
- [ ] D) Without a setting Git asks to choose when histories diverged

<details><summary>Answer</summary>

**A, C, D.**
→ [Basics](basics.en.md)

</details>

## 8. 🔴 Find the bug

```bash
git fetch
git push --force-with-lease      # my branch does not contain the new commits
```

<details><summary>Answer</summary>

After `fetch` the check compares the server with what was just seen and lets the push through, erasing other people's commits. Use `--force-if-includes` or an explicit expected hash.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 What does `+` mean in `+refs/heads/*:refs/remotes/origin/*`?

<details><summary>Answer</summary>

Update the tracking reference even if it is not a fast-forward.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is the common ancestor of branches not found in CI?

<details><summary>Key points of a good answer</summary>

- the clone is shallow (`--depth`);
- old commits are absent locally;
- increase the depth or use `--unshallow`.

</details>
