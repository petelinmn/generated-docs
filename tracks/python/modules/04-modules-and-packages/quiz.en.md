---
title: "Quiz: Modules and packages"
lang: en
track: python
kind: module
doc: quiz
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Quiz: Modules and packages

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A module prints a line at the top level. It is imported twice. How many times is the line printed?

- A) It depends on `__all__`
- B) Once
- C) Twice
- D) Never

<details><summary>Answer</summary>

**B.** The second import takes the module from `sys.modules`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is `__name__` in the `tools` module when it is imported?

- A) `None`
- B) The file path
- C) `"tools"`
- D) `"__main__"`

<details><summary>Answer</summary>

**C.** `"__main__"` only on direct execution.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `import os.path` bind in the current module?

- A) The name `path`
- B) The names `os` and `path`
- C) Nothing
- D) The name `os`

<details><summary>Answer</summary>

**D.** Access is `os.path`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `python shop/report.py` fails with `No module named 'shop'`, while `python -m shop.report` works. Why?

- A) When run by path, `sys.path[0]` is `shop/`, not the project root
- B) `-m` installs the package
- C) There is no `__init__.py`
- D) `PYTHONPATH` is needed

<details><summary>Answer</summary>

**A.** For `-m` the current directory comes first in `sys.path`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 The project has a `random.py` file. What happens on `import random; random.randint(1, 6)` from the same directory?

- A) A warning and the standard module
- B) `AttributeError`: your own file is imported
- C) The standard module works
- D) `ImportError`

<details><summary>Answer</summary>

**B.** The script directory is first in `sys.path`.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `ImportError: attempted relative import with no known parent package` mean?

- A) The package is not installed in site-packages
- B) A circular import
- C) A module with a relative import was run as a script by path
- D) There is no `..` file

<details><summary>Answer</summary>

**C.** Run with `python -m`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `__all__ = ["Circle"]` in `__init__.py`. What does `import geometry; geometry.units` give?

- A) An `AttributeError` because of `__all__`
- B) `ImportError`
- C) `None`
- D) The `units` submodule, if it is imported in `__init__.py`

<details><summary>Answer</summary>

**D.** `__all__` affects only `import *`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `orders` and `customers` do `from … import` from each other. What do you see?

- A) `ImportError: cannot import name … partially initialized module`
- B) Infinite recursion
- C) Everything works
- D) `SyntaxError`

<details><summary>Answer</summary>

**A.** The module is already in `sys.modules`, but not executed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why the src layout?

- A) It forbids relative imports
- B) So that tests run against the installed package, not files from the root
- C) Imports are faster
- D) `pyproject.toml` is impossible without it

<details><summary>Answer</summary>

**B.** Packaging errors show up immediately.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How does a namespace package differ from a regular one?

- A) It is only for the standard library
- B) It is always lazy
- C) No `__init__.py`, it can consist of several directories
- D) It cannot be imported

<details><summary>Answer</summary>

**C.** It has no `__file__`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 `from config import DEBUG; config.DEBUG = True; print(DEBUG)` (it was `False`). What is printed?

- A) `True`
- B) `NameError`
- C) `None`
- D) `False`

<details><summary>Answer</summary>

**D.** `from import` copies the reference.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Where can you write `lazy import m` in Python 3.15?

- A) Only at the top level of a module, not in `try`
- B) Anywhere
- C) Only in functions
- D) Only in `__init__.py`

<details><summary>Answer</summary>

**A.** In a function — `SyntaxError`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 When does a module get into `sys.modules` on first import?

- A) Never for packages
- B) Before its code runs
- C) After its code runs
- D) Only on `reload`

<details><summary>Answer</summary>

**B.** That is why a cycle sees a partially initialized module.
→ [Expert theory](expert.en.md)

</details>
