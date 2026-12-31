---
title: "06 · Errors: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 06 · Errors: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

RFC 9457 (which replaced RFC 7807) requires a recipient to ignore extensions it does not know: so fields can be added without breaking. The `type` member defaults to `about:blank`; then the problem has no meaning beyond the status code, and `title` should repeat the phrase of that code. `status` is advisory: the real code is in the response line, and the two may diverge at an intermediary. A member with a wrong value type is ignored by the recipient.

## Reference

| Member | Type | Required |
|---|---|---|
| `type` | string (URI) | no, `about:blank` by default |
| `title` | string | no |
| `status` | number | no |
| `detail` | string | no |
| `instance` | string (URI) | no |

The RFC establishes a registry of common problem types and describes the XML variant `application/problem+xml`.

## Gotchas

### Responses that bypass your handler

```bash
curl -i http://127.0.0.1:8765/orders
```

```text
HTTP/1.1 501 Unsupported method ('GET')
Connection: close
Content-Type: text/html;charset=utf-8
Content-Length: 356
```

Frameworks, proxies and gateways build their own errors. A single format requires configuring every layer.

### An unexpected value type

`order.get("product") not in stock` looks safe, but a list cannot be used as a key: the result is `TypeError` and `500`. The type check must come before the lookup.

### bool is an int

`isinstance(True, int)` is true in Python. The server uses `type(quantity) is not int`, otherwise an order for `true` packs would pass.

## Code review checklist

- [ ] All errors, framework ones included, are in one format.
- [ ] The `type` values are stable and described.
- [ ] `status` in the body matches the code.
- [ ] There are no internal details in the response.
- [ ] Invalid input of any type gives `4xx`, not `500`.
- [ ] Unforeseen errors are logged with an identifier.
- [ ] The client does not parse texts.

## Trade-offs and alternatives

Detailed errors help the developer and help the attacker. Many types are precise and expensive to maintain. One common format is simpler for clients than "ideal" different ones. If clients have already adopted an own format, moving to Problem Details is a breaking change.

## Interview questions

**1. Why an error body if there is a code?**

<details><summary>Answer</summary>

The code describes the class, the body the particular problem and the data for a reaction.

</details>

**2. How does title differ from detail?**

<details><summary>Answer</summary>

`title` is constant for a type, `detail` refers to the occurrence.

</details>

**3. What is about:blank?**

<details><summary>Answer</summary>

The default type: the problem carries no meaning beyond the status code.

</details>

**4. What should a client branch on?**

<details><summary>Answer</summary>

On `type` and status, not on text.

</details>

**5. How to return several validation errors?**

<details><summary>Answer</summary>

With an extension holding a list where each error has a pointer to a field.

</details>

**6. What to return on 500?**

<details><summary>Answer</summary>

A general message and an identifier for searching the log.

</details>

**7. Why sometimes 404 instead of 403?**

<details><summary>Answer</summary>

So as not to confirm the existence of someone else's object.

</details>

**8. Trick question: can one always answer 200 and distinguish by the body?**

<details><summary>Answer</summary>

Technically yes, but intermediaries, caches, monitoring and libraries consider such a response a success.

</details>

**9. May one add own fields?**

<details><summary>Answer</summary>

Yes; clients must ignore unfamiliar ones.

</details>

**10. Where to convert exceptions into responses?**

<details><summary>Answer</summary>

At one point on the boundary, so that domain code does not depend on HTTP.

</details>

## Cheat sheet

```text
Content-Type: application/problem+json
{"type": URI, "title": "...", "status": 422, "detail": "...", "instance": URI, "errors": [...]}
```

## Related materials

- [Application security](../../../application-security/overview.en.md)

## Sources

- [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457.html)
- [OWASP: Error Handling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Error_Handling_Cheat_Sheet.html)
