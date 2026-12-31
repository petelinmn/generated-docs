---
title: "03 · Resources and URIs: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 03 · Resources and URIs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

A URI according to RFC 3986 consists of parts:

```text
https://shop.example:443/products/green%20tea?category=green#reviews
scheme  authority        path                 query          fragment
```

The fragment (after `#`) stays with the client and is not sent to the server. Characters outside the allowed set are percent-encoded: a space is `%20`, a slash inside a segment is `%2F`. A server must first split the path into segments and then decode each; in the reverse order `%2F` turns into a separator.

## Reference

| What | Rule |
|---|---|
| Scheme and host name | case-insensitive |
| Path and query | case-sensitive |
| Unreserved characters | `A-Z a-z 0-9 - . _ ~`; `%2D` is equivalent to `-` |
| Reserved | `: / ? # [ ] @ ! $ & ' ( ) * + , ; =`; the encoded and plain forms differ |
| `+` in the query string | a space only by form rules, not by RFC 3986 |
| Length | the standard sets no limit; RFC 9110 recommends supporting at least 8000 octets; exceeding gives `414` |

## Gotchas

### The client normalizes the path

```bash
curl http://127.0.0.1:8765/products/../orders/17
curl --path-as-is http://127.0.0.1:8765/products/../orders/17
```

```text
{"id": 17, "customer": 5, "status": "new"}
{"error": "not found", "segments": ["products", "..", "orders", "17"]}
```

`curl` removes `..` before sending. A path check done with an "ordinary" client does not show what the server will receive from a malicious one.

### %2F inside a segment

```bash
curl http://127.0.0.1:8765/products/a%2Fb
```

```text
{"error": "not found", "segments": ["products", "a/b"]}
```

The learning server decodes after splitting and sees one segment `a/b`. Many proxies and frameworks treat `%2F` differently by default, so identifiers with a slash are better avoided.

### A plus turns into a space

`?category=green+tea` is parsed by `parse_qs` as the value `green tea`. To pass the plus itself it is encoded as `%2B`. With dates like `2026-12-31T10:00:00+03:00` this is a frequent mistake.

## Code review checklist

- [ ] Addresses name resources; verbs are only a deliberate exception.
- [ ] Naming matches the rest of the API.
- [ ] Nesting is no deeper than necessary.
- [ ] Access to an object is checked by owner, not by knowledge of the identifier.
- [ ] The path is split into segments before decoding.
- [ ] There are no secrets or personal data in a URI.

## Trade-offs and alternatives

Nested addresses are illustrative but fix a hierarchy that may change. Flat addresses are more stable but require filters. A verb in the address is more honest than a contrived resource if the operation has neither data nor state; the more such addresses, the more the API resembles RPC.

## Interview questions

**1. Plural or singular?**

<details><summary>Answer</summary>

The standard does not require either. Usually collections are plural and singletons singular; consistency is what matters.

</details>

**2. How to express order cancellation?**

<details><summary>Answer</summary>

By changing the status, by a subresource or, as a compromise, by an address with a verb. The choice depends on whether the action has its own data and history.

</details>

**3. Path or query parameter?**

<details><summary>Answer</summary>

Identity goes in the path; selection, sorting and the page go in the query.

</details>

**4. Will the server receive the fragment?**

<details><summary>Answer</summary>

No.

</details>

**5. Are /a and /a/ the same?**

<details><summary>Answer</summary>

No, they are different URIs. A server may redirect one to the other.

</details>

**6. What is dangerous about sequential identifiers?**

<details><summary>Answer</summary>

They reveal volumes and ease enumeration. But the protection is permission checks, not randomness.

</details>

**7. What is a canonical URI?**

<details><summary>Answer</summary>

The main address of a resource, to which links point and the others redirect.

</details>

**8. Trick question: does REST require "pretty" URIs?**

<details><summary>Answer</summary>

No. In strict REST the client gets addresses from links, and their appearance does not matter to it. Readable addresses are for people.

</details>

**9. What to return on GET for the orders of a non-existent customer?**

<details><summary>Answer</summary>

`404`; an empty list is for an existing customer without orders.

</details>

**10. Can a filter be passed in the body of GET?**

<details><summary>Answer</summary>

There is no point: the body of `GET` is undefined. For a complex search, `QUERY` or `POST` to a search resource.

</details>

## Cheat sheet

```text
/products                      collection
/products/{id}                 item
/customers/{id}/orders         nested collection
/customers/{id}/cart           singleton
/orders/{id}/cancellation      action as a resource
/products?category=green       filter
```

## Related materials

- [REST architecture](../../../software-design/modules/15-rest-architecture/expert.en.md)

## Sources

- [RFC 3986: URI](https://www.rfc-editor.org/rfc/rfc3986.html)
- [RFC 9110: URIs in HTTP](https://www.rfc-editor.org/rfc/rfc9110.html#name-identifiers-in-http)
