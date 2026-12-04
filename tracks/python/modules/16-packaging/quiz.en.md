---
title: "Quiz: Packaging and publishing"
lang: en
track: python
kind: module
doc: quiz
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Packaging and publishing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `uv build` produce?

- A) A virtual environment
- B) An sdist (`.tar.gz`) and a wheel (`.whl`) in `dist/`
- C) Only an `.exe`
- D) `uv.lock`

<details><summary>Answer</summary>

**B.** Both archives are for publishing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is a package's console command defined?

- A) `__main__.py`, necessarily
- B) `uv.lock`
- C) `[project.scripts]`
- D) `[build-system]`

<details><summary>Answer</summary>

**C.** The installer creates an executable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you get the version of the installed `greet` package in code?

- A) `greet.__version__` always exists
- B) `sys.version`
- C) Read `pyproject.toml`
- D) `importlib.metadata.version("greet")`

<details><summary>Answer</summary>

**D.** The installation metadata.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How does a wheel differ from an sdist?

- A) A wheel installs without a build
- B) A wheel contains only tests
- C) An sdist installs faster
- D) No difference

<details><summary>Answer</summary>

**A.** An sdist is first built into a wheel.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does `[build-system]` specify?

- A) The PyPI address
- B) The build backend and its dependencies
- C) The application's dependencies
- D) The Python version

<details><summary>Answer</summary>

**B.** PEP 517/518.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which versions match `~=1.4.2`?

- A) Only 1.4.2
- B) 1.4.1 and above
- C) 1.4.2 and 1.4.9, but not 1.5.0
- D) Any 1.x

<details><summary>Answer</summary>

**C.** `>=1.4.2, ==1.4.*`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where do you put `pytest` in a library project?

- A) Into `dependencies`
- B) Into a `test` extra, necessarily
- C) Into `[build-system] requires`
- D) Into the `dev` dependency group

<details><summary>Answer</summary>

**D.** Groups do not go into the metadata.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Does `uv.lock` go into the published wheel?

- A) No, users get the ranges from `dependencies`
- B) Yes, always
- C) Only into the sdist
- D) Only with `--locked`

<details><summary>Answer</summary>

**A.** The lock is for the project's environment.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How do you read a template file located inside a package?

- A) `sys.path[0]`
- B) `importlib.resources.files("pkg")`
- C) `open("templates/x.txt")`
- D) `os.getcwd()`

<details><summary>Answer</summary>

**B.** Independent of the current directory and the install method.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Version 1.0.0 was published with a bug. What do you do?

- A) Overwrite the file
- B) Nothing can be done
- C) Release 1.0.1
- D) Delete and upload 1.0.0 again

<details><summary>Answer</summary>

**C.** Versions on PyPI are immutable.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does the `cp315-cp315-win_amd64` tag in a wheel name mean?

- A) Pure Python for all platforms
- B) A source archive
- C) A test version
- D) A build for CPython 3.15 on 64-bit Windows

<details><summary>Answer</summary>

**D.** Python, ABI and platform tags.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Which PEP describes metadata inside a single-file script?

- A) PEP 723
- B) PEP 621
- C) PEP 517
- D) PEP 735

<details><summary>Answer</summary>

**A.** The `# /// script` block.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does a library usually not set `requests<3`?

- A) Upper bounds are not supported
- B) It prevents users from upgrading and causes conflicts
- C) PyPI forbids it
- D) It slows down installation

<details><summary>Answer</summary>

**B.** Compatibility is checked in CI.
→ [Expert theory](expert.en.md)

</details>
