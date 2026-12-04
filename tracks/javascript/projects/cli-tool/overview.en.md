---
title: "Project: a Node.js CLI utility"
lang: en
track: javascript
kind: project
doc: overview
slug: cli-tool
part: 2
tags: [cli, nodejs, npm, testing, packaging]
status: draft
updated: 2026-12-04
---

# Project: a Node.js CLI utility

🌐 [Русский](overview.ru.md) · **English**

> We write a `wordstat` utility that counts words in files and is installed through `npm`. It reinforces modules, streams and files, error handling and testing.

**Uses modules:** [09 · Modules](../../modules/09-modules/overview.en.md), [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md), [15 · Testing](../../modules/15-testing/overview.en.md), [16 · Node.js: files, streams, processes](../../modules/16-nodejs-files-streams-processes/overview.en.md)  
**Time:** ~4–6 h

## Requirements

### Mandatory

- The command `wordstat [--top N] [--json] <file…>`: the top words with occurrence counts; reads stdin when no files are given.
- Large files are read as a stream rather than wholly into memory.
- Errors (no file, no permissions) — a message on stderr and a non-zero exit code, with no stack trace for the user.
- A `package.json` with a `bin` field, a shebang in the entry point; running after `npm link`.
- Tests on `node:test`: word counting is separated from I/O and tested on its own.

### Extra

- Counting several files in parallel.
- A `--ignore-case` flag and a stop-word list from a file.
- Colored output disabled when redirected.

## Architecture

```mermaid
flowchart LR
    A[argv] --> P[Argument parsing]
    P --> R[Stream reader: files / stdin]
    R --> C[countWords]
    C --> F[Formatter: table / JSON]
    F --> O[stdout]
    P --> E[stderr + exit code]
```

`countWords` is a pure function over a string or a stream, and that is what gets tested.

## Stages

1. Р
2. а
3. з
4. б
5. о
6. р
7.  
8. а
9. р
10. г
11. у
12. м
13. е
14. н
15. т
16. о
17. в
18.  
19. (
20. в
21. с
22. т
23. р
24. о
25. е
26. н
27. н
28. ы
29. й
30.  
31. `
32. u
33. t
34. i
35. l
36. .
37. p
38. a
39. r
40. s
41. e
42. A
43. r
44. g
45. s
46. `
47. )
48. .

## Definition of done

- П
- у
- с
- т
- о
- й
-  
- ф
- а
- й
- л
- ,
-  
- н
- е
- с
- у
- щ
- е
- с
- т
- в
- у
- ю
- щ
- и
- й
-  
- ф
- а
- й
- л
-  
- и
-  
- s
- t
- d
- i
- n
-  
- о
- б
- р
- а
- б
- о
- т
- а
- н
- ы
- .

## Hints

<details><summary>Stuck on streams</summary>

Read through `readline` over `fs.createReadStream`: it yields lines as they are read without loading the whole file ([16 · Files, streams](../../modules/16-nodejs-files-streams-processes/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
