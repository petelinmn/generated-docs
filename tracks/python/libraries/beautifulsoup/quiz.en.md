---
title: "Quiz: Beautiful Soup"
lang: en
track: python
kind: library
doc: quiz
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Beautiful Soup

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the package called on PyPI and where do you import from?

- A) `soup`, `import soup`
- B) `beautifulsoup4`, `from bs4 import BeautifulSoup`
- C) `bs`, `import bs`
- D) `beautifulsoup`, `import beautifulsoup`

<details><summary>Answer</summary>

**B.** The package and module names differ.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `soup.find("table")` return if there is no table?

- A) `KeyError`
- B) An empty `Tag`
- C) `None`
- D) An empty list

<details><summary>Answer</summary>

**C.** `find_all` returns an empty list.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you get `href` without an error if it is missing?

- A) `tag["href"]`
- B) `tag.href!`
- C) `tag.attrs.href`
- D) `tag.get("href")`

<details><summary>Answer</summary>

**D.** `tag["href"]` raises `KeyError`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `find_all("li")` give?

- A) A list of all `li`
- B) The first `li`
- C) The text of `li`
- D) The number of `li`

<details><summary>Answer</summary>

**A.** The first is `find`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How does `select_one("a.link")` differ from `find("a", class_="link")`?

- A) 100 times slower
- B) It takes a CSS selector; the result is the same here
- C) It returns a list
- D) It searches only by text

<details><summary>Answer</summary>

**B.** Selectors are more expressive.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you turn `/b` into an absolute address?

- A) `soup.absolute()`
- B) Not needed
- C) `urljoin(base, "/b")`
- D) `base + "/b"` always

<details><summary>Answer</summary>

**C.** Concatenation breaks on slashes.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `SoupStrainer` for?

- A) Stripping scripts from HTML
- B) Changing the parser
- C) Checking validity
- D) Parsing only the needed tags — saving memory

<details><summary>Answer</summary>

**D.** The `parse_only` parameter.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `decompose()` do?

- A) Removes the tag with its content; the object cannot be used any more
- B) Prints the tag
- C) Copies the tag
- D) Splits into lines

<details><summary>Answer</summary>

**A.** `extract()` keeps the tag.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why can tests on `html.parser` differ from production on `lxml`?

- A) They do not differ
- B) For invalid HTML the parsers build different trees
- C) Because of the Python version
- D) `lxml` ignores `class`

<details><summary>Answer</summary>

**B.** Choose the parser explicitly.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A page shows the data in the browser but `find` does not find it. The most likely cause?

- A) A wrong encoding
- B) A request limit
- C) JavaScript inserts the data after loading
- D) A Beautiful Soup bug

<details><summary>Answer</summary>

**C.** A browser or the site's API is needed.
→ [Expert theory](expert.en.md)

</details>
