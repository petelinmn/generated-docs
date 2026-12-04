---
title: "Project: dotfiles"
lang: en
track: linux
kind: project
doc: overview
slug: dotfiles
part: 2
tags: [linux, shell, bash-scripting, dotfiles, automation]
status: draft
updated: 2026-12-04
---

# Project: dotfiles

🌐 [Русский](overview.ru.md) · **English**

> We collect our environment settings into a repository and write an idempotent install script. It reinforces the shell, permissions, bash scripting and file handling.

**Uses modules:** [03 · Shell basics](../../modules/03-shell-basics/overview.en.md), [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md), [05 · Text processing](../../modules/05-text-processing/overview.en.md), [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)  
**Time:** ~3–5 h

## Requirements

### Mandatory

- A repository of settings: `.bashrc` fragments, aliases, `.gitconfig`, `.inputrc` and so on (no secrets or personal data).
- An `install.sh` script with `set -euo pipefail`: creates symbolic links; existing files are saved with a `.bak` suffix rather than overwritten.
- Idempotency: running it again breaks nothing and reports what is already done.
- A `--dry-run` mode that shows actions without changing anything.
- The script passes `shellcheck` with no warnings; bats tests check installation into a temporary directory instead of `$HOME`.

### Extra

- Profiles for different machines (work and home).
- An `uninstall` command that restores the saved files.
- Completion for your own functions.

## Architecture

```mermaid
flowchart LR
    R[(dotfiles repo)] --> I[install.sh]
    I --> L[Symlinks in target dir]
    I --> B[.bak copies of existing files]
    I --> D{--dry-run?}
    D -->|yes| P[Print actions only]
```

The target directory is a parameter (default `$HOME`) so the script can be tested with no risk to real files.

## Stages

1. К
2. а
3. р
4. к
5. а
6. с
7.  
8. `
9. i
10. n
11. s
12. t
13. a
14. l
15. l
16. .
17. s
18. h
19. `
20.  
21. и
22.  
23. п
24. а
25. р
26. а
27. м
28. е
29. т
30. р
31.  
32. ц
33. е
34. л
35. е
36. в
37. о
38. г
39. о
40.  
41. к
42. а
43. т
44. а
45. л
46. о
47. г
48. а
49. .

## Definition of done

- `
- s
- h
- e
- l
- l
- c
- h
- e
- c
- k
- `
-  
- б
- е
- з
-  
- з
- а
- м
- е
- ч
- а
- н
- и
- й
- ,
-  
- т
- е
- с
- т
- ы
-  
- b
- a
- t
- s
-  
- п
- р
- о
- х
- о
- д
- я
- т
- .

## Hints

<details><summary>Stuck on idempotency</summary>

Before creating a link check whether it already points where needed (`readlink`): if so, skip the step and report it ([09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
