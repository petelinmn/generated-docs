---
title: "Quiz: Security"
lang: en
track: javascript
kind: module
doc: quiz
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-04
---

# Quiz: Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How do you properly defend against SQL injection?

- A) Limit the input length
- B) Parameterized queries
- C) Remove quotes from input
- D) Lowercase the input

<details><summary>Answer</summary>

**B.** The value is passed separately from the SQL text, so it is never parsed as SQL.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is safer to run an external program with user input?

- A) `execSync` with a string
- B) `spawn` with `shell: true`
- C) `execFile` with an argument list
- D) `exec` with a string

<details><summary>Answer</summary>

**C.** Without a shell metacharacters are not executed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What must be done with user text output into HTML?

- A) Nothing: the browser protects
- B) Convert to JSON
- C) Encrypt it
- D) Escape it by context

<details><summary>Answer</summary>

**D.** Otherwise XSS is possible.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What should generate a session token?

- A) `crypto.randomBytes`
- B) `Math.random`
- C) `Date.now()`
- D) A counter

<details><summary>Answer</summary>

**A.** A cryptographically strong generator is needed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What makes prototype pollution dangerous?

- A) The Node.js version changes
- B) The property appears on all objects in the process
- C) The compiler crashes
- D) Files are deleted

<details><summary>Answer</summary>

**B.** A write to `Object.prototype` affects the whole application.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What do you check when defending against SSRF?

- A) Only the port
- B) Nothing: DNS is safe
- C) All IPs the name resolves to, and redirects
- D) Only the URL string with a regex

<details><summary>Answer</summary>

**C.** A name can point to an internal address and a redirect can lead to it.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which path check is correct?

- A) `full.startsWith(root)`
- B) `!input.includes("..")`
- C) `input.length < 255`
- D) `full.startsWith(root + path.sep)` after `path.resolve`

<details><summary>Answer</summary>

**D.** Without a separator the sibling directory `public-secret` passes.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which cookie flag prevents reading it from JavaScript?

- A) `HttpOnly`
- B) `Secure`
- C) `SameSite`
- D) `Path`

<details><summary>Answer</summary>

**A.** `Secure` is HTTPS only, `SameSite` is about cross-site requests.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does `timingSafeEqual` throw for buffers of different length?

- A) `await` is needed
- B) It requires the same length; compare lengths beforehand
- C) Comparison is impossible
- D) It is a Node.js bug

<details><summary>Answer</summary>

**B.** The error code is `ERR_CRYPTO_TIMING_SAFE_EQUAL_LENGTH`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Is `vm.runInNewContext` a sandbox for untrusted code?

- A) Yes, if you set `timeout`
- B) Yes, in strict mode
- C) No: objects of the outer context give a path to `process`
- D) Yes, fully

<details><summary>Answer</summary>

**C.** A separate process, a container or an isolated environment is needed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What happens when you read a file outside `--allow-fs-read` in `--permission` mode?

- A) An empty string is returned
- B) The process exits silently
- C) Reading is allowed
- D) An `ERR_ACCESS_DENIED` error

<details><summary>Answer</summary>

**D.** The error has a `permission` field, for example `FileSystemRead`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why does `JSON.parse('{"__proto__": {"a": 1}}')` not pollute the prototype by itself?

- A) It creates an own property; the later unsafe merge pollutes
- B) `JSON.parse` ignores the key
- C) The prototype is frozen by default
- D) It works only in a browser

<details><summary>Answer</summary>

**A.** The dangerous part is assignment through the `__proto__` key in a merge.
→ [Expert theory](expert.en.md)

</details>
