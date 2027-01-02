---
title: "lazydocker"
lang: en
track: docker
kind: library
doc: overview
slug: lazydocker
part: 2
levels: [1, 2, 3, 4]
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# lazydocker

🌐 [Русский](overview.ru.md) · **English**

> A terminal interface for Docker and Compose: containers, logs, statistics and common actions on one screen.

## In short

lazydocker shows panels for the project, services, containers, images, volumes and networks and runs actions on a keypress. It is a shell over the same Docker API: everything it does can be done with commands. Facts about lazydocker come from its documentation — the interactive interface was not run; the equivalent commands were run on Docker 29.6.1.

## Key ideas

- One screen instead of `ps`, `logs` and `stats`.
- Digits 1–6 switch panels.
- Your own commands go into `config.yml`.
- Deletion is a keypress: read the confirmation.
- CLI knowledge is still needed for scripts and servers.

## Minimal example

```bash
cd my-project
lazydocker
```

## When to use and when not

| Task | Tool |
|---|---|
| Local development with Compose | lazydocker |
| Scripts and CI | Docker CLI |
| A graphical interface and extensions | Docker Desktop |
| Kubernetes | k9s |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | panels, keys and CLI equivalents |
| [2. Advanced theory](advanced.en.md) | custom commands, settings, safety |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker lazydocker level 5` |
| 6. Tests | not created yet — `/learn docker lazydocker level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [06 · Compose](../../modules/06-compose/overview.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)
- [14 · Troubleshooting](../../modules/14-troubleshooting/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
- [k9s](../../../kubernetes/tools/k9s/overview.en.md)
