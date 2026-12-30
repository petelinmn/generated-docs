---
title: "Quiz: How a page works"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: How a page works

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the DOM?

- A) the text of an HTML file
- B) a tree of objects in browser memory
- C) a set of styles
- D) a page transfer protocol

<details><summary>Answer</summary>

**B.** The DOM is built from HTML and can be changed by scripts.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 A script changed the price with `textContent`. What happens after a reload?

<details><summary>Answer</summary>

The old price: the file did not change.

</details>

## 3. 🟢 Which inclusion keeps order and does not block parsing?

<details><summary>Answer</summary>

`defer` (and modules).

</details>

## 4. 🟢 Select all correct statements

- [ ] A) An error in HTML stops display.
- [ ] B) The browser may add `tbody`.
- [ ] C) "View source" shows the current DOM.
- [ ] D) Spaces between tags form text nodes.

<details><summary>Answer</summary>

**B, D.**

</details>

## 5. 🟡 In what order do a `defer` script and a `DOMContentLoaded` handler run?

<details><summary>Answer</summary>

The script first.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the console print?

```js
const list = document.getElementsByTagName('p'), snap = document.querySelectorAll('p');
document.body.append(document.createElement('p'));
console.log(`${list.length} ${snap.length}`);
```

(the page had no paragraphs)

<details><summary>Answer</summary>

`1 0`: the first collection is live, the second a snapshot.

</details>

## 7. 🟡 Russian text turned into «Р—РµР»С‘…». Why?

<details><summary>Answer</summary>

A UTF-8 file was read as windows-1251: the encoding is not declared.

</details>

## 8. 🟡 Without a doctype the declaration `width: 100` in a `style` attribute…

<details><summary>Answer</summary>

is accepted as `100px`; in standards mode it is dropped.

</details>

## 9. 🔴 What is printed?

```js
setTimeout(() => console.log('a'));
queueMicrotask(() => console.log('b'));
console.log('c');
```

<details><summary>Answer</summary>

`c`, `b`, `a`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can a page opened from disk not load a module?

<details><summary>Key points of a good answer</summary>

- the `file://` origin is special;
- modules are loaded under CORS rules;
- an HTTP server is needed.

</details>
