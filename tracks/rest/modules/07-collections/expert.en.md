---
title: "07 · Collections: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 07 · Collections: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

The cursor of the training server is base64 of the JSON `[sort key, id]`; for descending order the key is negated. Base64 is an encoding, not protection: a client can read a cursor and craft its own. Here that only allows starting from another place in the same list. When a cursor carries permissions, a tenant identifier or a fragment of a query, it is signed or encrypted.

## Reference

| Parameter | Meaning | Bound |
|---|---|---|
| `limit` | page size | a default and a maximum |
| `offset` | skip N | a depth limit |
| `cursor` | continue after a key | not combined with `offset` |
| `sort` | order | a closed set |
| `fields` | which fields to return | a closed set |

`Link` relation types: `next`, `prev`, `first`, `last`.

## Pitfalls

### A cursor from another sorting

```bash
curl -i "http://127.0.0.1:8765/products?sort=-price&cursor=WzcwMCwgMV0%3D"
```

```text
HTTP/1.1 200 OK

{"items": []}
```

No error and no data: the client concludes the list is over. The cursor has to store the sorting and filters, and a mismatch gets `400`.

### A typo in a field name

```bash
curl -i "http://127.0.0.1:8765/products?fields=nmae"
```

```text
{"items": [{}, {}], "next": "/products?fields=nmae&cursor=WzIsIDJd"}
```

The server checks parameter names but not the values of `fields`.

### A mutable sort key

A cursor over price or modification time does not protect against the item itself moving. A full walk uses an immutable key: `id`, or creation time together with `id`.

## Code review checklist

- [ ] Every collection has a page size limit.
- [ ] The order is unambiguous.
- [ ] A cursor is checked for shape and for matching the query.
- [ ] `sort`, filters and `fields` come from closed sets.
- [ ] Permissions are part of the query, not applied after cutting.
- [ ] Sortings are backed by indexes.

## Trade-offs and alternatives

A cursor is stable and fast but cannot jump to an arbitrary page and complicates the server. An offset is clear to people and broken on moving data. For exporting a whole collection a separate [long-running operation](../09-reliability/basics.en.md) returning a file is better than thousands of page requests.

## Interview questions

**1. What is wrong with offset on large data?**

<details><summary>Answer</summary>

The database reads and discards skipped rows; inserts and deletes cause repeats and gaps.

</details>

**2. What is keyset pagination?**

<details><summary>Answer</summary>

Selecting rows whose key follows the last shown one, relying on an index.

</details>

**3. Why is id in the sort key?**

<details><summary>Answer</summary>

So that the order is unambiguous for equal values.

</details>

**4. Why is a cursor opaque?**

<details><summary>Answer</summary>

So the server can change its format without breaking clients.

</details>

**5. How does a client know the pages are over?**

<details><summary>Answer</summary>

There is no `next` link.

</details>

**6. Is total needed?**

<details><summary>Answer</summary>

Only if it is used: counting costs a separate query.

</details>

**7. What to do with an unknown parameter?**

<details><summary>Answer</summary>

Choose a policy: rejecting catches typos, ignoring is softer for compatibility.

</details>

**8. Trick question: does a cursor give a consistent snapshot of the collection?**

<details><summary>Answer</summary>

No. Data is read at different moments; a changed item can repeat or drop out.

</details>

**9. How to hand out 10 million records?**

<details><summary>Answer</summary>

As an asynchronous export to a file or as a stream, not as pages of 100.

</details>

**10. What is dangerous about sort=?**

<details><summary>Answer</summary>

Injection and sorting by an unindexed or hidden field.

</details>

## Cheat sheet

```text
GET /products?kind=green&sort=-price&limit=20&fields=id,name
→ {"items": [...], "next": "...&cursor=..."}
```

## Related materials

- [API security](../../../application-security/modules/11-api-security/overview.en.md)

## Sources

- [RFC 8288](https://www.rfc-editor.org/rfc/rfc8288.html)
- [PostgreSQL: Row Constructor Comparison](https://www.postgresql.org/docs/current/functions-comparisons.html#ROW-WISE-COMPARISON)
