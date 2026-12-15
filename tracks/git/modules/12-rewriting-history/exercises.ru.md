---
title: "Упражнения: Переписывание истории"
lang: ru
track: git
kind: module
doc: exercises
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Переписывание истории

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Удалить файл из истории

**Задача:** в репозитории из трёх коммитов файл `secret.env` добавлен вторым. Удалите его из всех коммитов.

**Ожидаемый результат:** `git ls-tree -r HEAD --name-only` показывает только `app.txt`; у первого коммита хеш не изменился.

<details><summary>Подсказка</summary>

`filter-branch --index-filter 'git rm --cached --ignore-unmatch ...'`.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline
fff7922 update app
771e3e2 add config
b44a0d7 add app
$ git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q secret.env' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --oneline                  # the commits after the change got new hashes
4f1e3b1 update app
4534b1e add config
b44a0d7 add app
$ git ls-tree -r HEAD --name-only
app.txt
$ git for-each-ref --format='%(refname)'     # a backup of the old branch remains
refs/heads/main
refs/original/refs/heads/main
$ git log --oneline refs/original/refs/heads/main
fff7922 update app
771e3e2 add config
b44a0d7 add app
```

</details>

## 2. 🟡 Стереть следы

**Задача:** после задания 1 убедитесь, что blob файла больше нельзя прочитать.

**Ожидаемый результат:** `git cat-file -t` для хеша blob сообщает об ошибке.

<details><summary>Подсказка</summary>

Три шага: backup, reflog, gc.

</details>

<details><summary>Решение</summary>

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

</details>

## 3. 🟡 Переписать сообщения и почту

**Задача:** замените в сообщениях `app` на `application` и смените e-mail автора во всех коммитах.

**Ожидаемый результат:** сообщения изменены, у всех коммитов один новый адрес.

<details><summary>Подсказка</summary>

`--msg-filter` и `--env-filter`.

</details>

<details><summary>Решение</summary>

```console
$ git filter-branch -f --msg-filter 'sed s/app/application/' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format=%s
update application
add config
add application
$ git filter-branch -f --env-filter 'GIT_AUTHOR_EMAIL=new@example.com; GIT_COMMITTER_EMAIL=new@example.com' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format='%an <%ae>'
Ann <new@example.com>
Ann <new@example.com>
Ann <new@example.com>
```

</details>

## 4. 🔴 Безопасная публикация

**Задача:** воспроизведите ситуацию, где `--force-with-lease` отклоняется, а затем покажите, как `fetch` убирает защиту.

**Ожидаемый результат:** первый `push` — `stale info`, второй — `forced update`.

<details><summary>Подсказка</summary>

Нужны два клона одного bare-репозитория.

</details>

<details><summary>Решение</summary>

```console
$ git commit -q --amend -m "one (amended)"           # in w1; meanwhile a colleague pushed "two"
$ git push --force-with-lease origin main
To /tmp/origin.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/tmp/origin.git'
$ git fetch -q                                       # this updates our idea of the remote...
$ git push --force-with-lease origin main            # ...so the lease no longer protects
To /tmp/origin.git
 + b814730...3150869 main -> main (forced update)
```

</details>

## 5. 🔴 Исправить автора и сравнить

**Задача:** исправьте автора в трёх коммитах через `rebase --root`, затем сравните версии с помощью `range-diff`.

**Ожидаемый результат:** все коммиты с верным автором; `range-diff` показывает изменения.

<details><summary>Подсказка</summary>

Перед rebase создайте ветку `old`.

</details>

<details><summary>Решение</summary>

```console
$ git log --format='%s %ae'
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
$ git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
$ git log --format='%s %ae'
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

```console
$ git branch old                                     # remember the version before the rewrite
$ git rebase -q --root --exec 'git commit --amend -q -m "r$(git log -1 --format=%s)"'
$ git range-diff --no-color old...HEAD | head -9
1:  973f448 ! 1:  646fdb6 c1
    @@ Metadata
     Author: Ann <ann@example.com>

      ## Commit message ##
    -    c1
    +    rc1

      ## f1 (new) ##
     @@
```

</details>
