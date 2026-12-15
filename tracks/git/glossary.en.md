---
title: "Glossary: Git"
lang: en
track: git
kind: track
doc: glossary
slug: git
tags: [git, glossary]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Glossary: Git

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. The site highlights these words in the text, and a click opens the explanation. Highlighting can be turned off with the “Hints” switch in the header.

## Repository

<!-- match: repository, repositories -->

A project directory together with the history of all its versions. [Details](modules/01-basics/basics.en.md)

## Commit

<!-- match: commit, commits -->

A snapshot of all tracked files with an author, a message and a link to the parent. [Details](modules/01-basics/basics.en.md)

## Index

<!-- match: index, staging area -->

The area where the content of the next commit is assembled. [Details](modules/01-basics/basics.en.md)

## HEAD

<!-- match: =HEAD -->

A reference to where you are now: usually the current branch. [Details](modules/01-basics/expert.en.md)

## Reflog

<!-- match: reflog -->

A local journal of HEAD and branch movements; helps find “lost” commits. [Details](modules/01-basics/advanced.en.md)

## Fast-forward

<!-- match: fast-forward -->

Moving a branch forward without a merge commit. [Details](modules/02-branching-and-merging/basics.en.md)

## Merge conflict

<!-- match: conflict, conflicts, merge conflict -->

Both sides changed the same place and Git cannot choose by itself. [Details](modules/02-branching-and-merging/advanced.en.md)

## Remote

<!-- match: remote repository, remotes -->

A named address of another copy of the repository, usually `origin`. [Details](modules/03-remotes/basics.en.md)

## Refspec

<!-- match: refspec -->

A rule saying which references are copied from where to where. [Details](modules/03-remotes/expert.en.md)

## Reset

<!-- match: reset, git reset -->

A command that moves the branch to another commit and, depending on the mode (`--soft`, `--mixed`, `--hard`), resets the index and the working tree. [Details](modules/04-undoing-changes/basics.en.md)

## Revert

<!-- match: revert, git revert -->

A command that creates a new commit with the opposite change without rewriting history. [Details](modules/04-undoing-changes/basics.en.md)

## Blame

<!-- match: blame, git blame -->

A command that shows, for each line of a file, the last commit and author that changed it. [Details](modules/05-exploring-history/advanced.en.md)

## Pickaxe

<!-- match: pickaxe -->

Searching commits by content change: `git log -S` (occurrences of a string) and `-G` (regex over changed lines). [Details](modules/05-exploring-history/advanced.en.md)

## Rebase

<!-- match: rebase, git rebase -->

Replaying a branch's commits on top of another base: copies with new hashes and a linear history are created. [Details](modules/06-rebase/basics.en.md)

## Stash

<!-- match: stash, git stash -->

A stack of temporarily hidden uncommitted changes: `git stash` puts them away, `git stash pop` brings them back. [Details](modules/07-stash-and-worktrees/basics.en.md)

## Worktree

<!-- match: worktree -->

An additional working directory of the same repository with its own branch, `HEAD` and index (`git worktree add`). [Details](modules/07-stash-and-worktrees/basics.en.md)

## Cherry-pick

<!-- match: cherry-pick, git cherry-pick -->

Copying a single commit onto another branch as a new commit with the same change. [Details](modules/08-workflows/advanced.en.md)

## Squash

<!-- match: squash, squash merge -->

Combining several commits into one: `merge --squash` or `squash` in `rebase -i`. [Details](modules/08-workflows/basics.en.md)

## Bisect

<!-- match: bisect, git bisect -->

Binary search through history: Git halves the good–bad interval and finds the first commit that introduced a bug. [Details](modules/09-recovery-and-bisect/basics.en.md)

## Dangling object

<!-- match: dangling, unreachable object -->

An object in the Git database that no reference points at; `git fsck --lost-found` finds it. [Details](modules/09-recovery-and-bisect/advanced.en.md)

## Hook

<!-- match: hook, hooks -->

An executable script Git runs at a given moment (`pre-commit`, `commit-msg`, `pre-push`). [Details](modules/10-hooks-and-attributes/basics.en.md)

## gitattributes

<!-- match: `.gitattributes`, gitattributes -->

A rules file that defines how Git treats paths: line endings, comparison, merging, filters, archives. [Details](modules/10-hooks-and-attributes/advanced.en.md)

## Blob

<!-- match: blob, blobs -->

A Git object that stores a file's content without a name. [Details](modules/11-internals/basics.en.md)

## Packfile

<!-- match: packfile, pack -->

A file holding many objects packed together with delta compression. [Details](modules/11-internals/advanced.en.md)

## filter-branch

<!-- match: filter-branch -->

A built-in history-rewriting command that applies filters to every commit. Slow; Git recommends filter-repo. [Details](modules/12-rewriting-history/basics.en.md)

## force-with-lease

<!-- match: force-with-lease -->

A safer forced push: overwrites the branch only if the server has what you last saw. [Details](modules/12-rewriting-history/advanced.en.md)

## Partial clone

<!-- match: partial clone, promisor -->

A clone without some objects (such as file contents); the missing ones are fetched on demand. [Details](modules/13-large-repositories/basics.en.md)

## sparse-checkout

<!-- match: sparse-checkout -->

A mode in which only chosen folders are kept in the working tree. [Details](modules/13-large-repositories/basics.en.md)

## Submodule

<!-- match: submodule, submodules, gitlink -->

A repository inside another repository: the parent stores only the path, URL and exact commit. [Details](modules/14-submodules-and-subtrees/basics.en.md)

## Subtree

<!-- match: subtree, git subtree -->

A way to include another repository in a directory of yours as ordinary files and commits, with no separate reference. [Details](modules/14-submodules-and-subtrees/advanced.en.md)

## Commit signature

<!-- match: commit signature, signed commit, gpgsig, allowed_signers -->

A cryptographic signature of a commit or tag made with the author's key: it confirms the key's owner, not the code's safety. [Details](modules/15-signing-and-security/basics.en.md)
