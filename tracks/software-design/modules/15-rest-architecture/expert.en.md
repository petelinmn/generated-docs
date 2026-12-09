---
title: "REST as an architectural style: expert theory"
lang: en
track: software-design
kind: module
doc: expert
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST as an architectural style: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

- **Method semantics are defined in RFC 9110.** `GET`, `HEAD`, `OPTIONS` are safe; `PUT` and `DELETE` are idempotent; `POST` is neither; `PATCH` (RFC 5789) need be neither safe nor idempotent. Idempotency concerns the **server state**, not the response being the same: a repeated `DELETE` returns `404`, but the state is the same.
- **Validators.** `ETag` is an opaque version label; `Last-Modified` is a time with one-second resolution. A strong `ETag` (`"abc"`) means a byte-for-byte identical representation, a weak one (`W/"abc"`) a semantically equivalent one. `If-Match` uses strong comparison, `If-None-Match` weak.
- **The cache and its key.** A cache keys a response by method and address, and the headers listed in `Vary` add the request's values to the key. `Vary: *` makes a response unusable for reuse without validation.
- **`304 Not Modified`** must carry the headers that update the stored response (`ETag`, `Cache-Control`, `Vary` and others), but not a body.
- **Responses to `POST`** are almost never cached; the result of creation is returned with `Location`, and a retry is protected by an idempotency key (see [API design](../../../system-design/modules/05-api-design/overview.en.md)).
- **Links** are expressed with the `Link` header (RFC 8288) or inside the body; relation names are taken from the IANA registry or from your own namespace (a URI).

## Reference

### Methods

| Method | Safe | Idempotent | Cacheable | Typical use |
|---|---|---|---|---|
| `GET` | yes | yes | yes | reading a resource |
| `HEAD` | yes | yes | yes | headers without a body |
| `OPTIONS` | yes | yes | no | resource capabilities, CORS |
| `PUT` | no | yes | no | replacing a resource entirely, creating at a known address |
| `DELETE` | no | yes | no | deletion |
| `POST` | no | no | hardly | creating in a collection, actions |
| `PATCH` | no | no (in general) | no | partial change |

### Status codes in REST

| Code | When |
|---|---|
| 200 | success with a body |
| 201 | created; `Location` points to the new resource |
| 202 | accepted for processing; the result comes later |
| 204 | success without a body (deletion, `PUT` with no reply) |
| 303 | the result is at another address (after a long operation) |
| 304 | conditional `GET`: not modified |
| 400 | the request is syntactically wrong |
| 401 / 403 | not authenticated / no permission |
| 404 / 410 | not found / permanently gone |
| 405 | the method is not supported; `Allow` is mandatory |
| 406 / 415 | no suitable representation (`Accept`) / unsupported request type |
| 409 | a conflict with the current state of the resource |
| 412 | a condition (`If-Match`) was not met |
| 422 | the request is understood but the data failed validation |
| 428 | the server requires a conditional request |
| 429 | too many requests; `Retry-After` |
| 500 / 503 | internal error / temporarily unavailable |

### Headers

| Header | Purpose |
|---|---|
| `Cache-Control` | `max-age`, `no-cache`, `no-store`, `private`, `public`, `must-revalidate` |
| `ETag`, `Last-Modified` | version validators |
| `If-None-Match`, `If-Modified-Since` | conditional `GET` (304) |
| `If-Match`, `If-Unmodified-Since` | conditional change (412) |
| `Location`, `Content-Location` | address of the created resource / address of the representation |
| `Retry-After` | when to retry (429, 503, 202) |
| `Allow` | permitted methods (405) |
| `Link` | typed links |
| `Vary` | which request headers the response depends on |
| `Deprecation`, `Sunset` | announcing deprecation and the switch-off time |

### Hypermedia formats

| Format | Content type | Notes |
|---|---|---|
| HAL | `application/hal+json` | `_links` and `_embedded`, minimal |
| JSON:API | `application/vnd.api+json` | strict rules for resources, relationships, errors |
| Siren | `application/vnd.siren+json` | also describes actions with fields |
| Hydra (JSON-LD) | `application/ld+json` | API description based on RDF |

### Partial updates: two PATCH formats

**JSON Merge Patch** (RFC 7396, `application/merge-patch+json`) — the patch looks like a document: objects are merged, `null` deletes a member, everything else, arrays included, is replaced entirely. **JSON Patch** (RFC 6902, `application/json-patch+json`) — a list of operations `add`, `remove`, `replace`, `move`, `copy`, `test` by JSON Pointer. A simplified implementation of the first and of a subset of the second:

```python
import copy


def merge_patch(target, patch):
    """JSON Merge Patch (RFC 7396): null deletes a member, objects merge, everything else replaces."""
    if not isinstance(patch, dict):
        return patch
    result = copy.deepcopy(target) if isinstance(target, dict) else {}
    for key, value in patch.items():
        if value is None:
            result.pop(key, None)
        else:
            result[key] = merge_patch(result.get(key), value)
    return result


def json_patch(doc, operations):
    """A tiny subset of JSON Patch (RFC 6902): add, remove, replace on objects and arrays."""
    doc = copy.deepcopy(doc)
    for op in operations:
        *parents, last = op["path"].strip("/").split("/")
        node = doc
        for part in parents:
            node = node[int(part)] if isinstance(node, list) else node[part]
        if isinstance(node, list):
            index = len(node) if last == "-" else int(last)
            if op["op"] == "add":
                node.insert(index, op["value"])
            elif op["op"] == "remove":
                node.pop(index)
            elif op["op"] == "replace":
                node[index] = op["value"]
        else:
            if op["op"] in ("add", "replace"):
                node[last] = op["value"]
            elif op["op"] == "remove":
                del node[last]
    return doc


# the example from RFC 7396, section 1
original = {"a": "b", "c": {"d": "e", "f": "g"}}
print(merge_patch(original, {"a": "z", "c": {"f": None}}))
print(merge_patch({"tags": ["x", "y"]}, {"tags": ["z"]}))        # arrays are replaced as a whole
print(json_patch({"tags": ["x"]}, [{"op": "add", "path": "/tags/-", "value": "y"}]))
```

```text
{'a': 'z', 'c': {'d': 'e'}}
{'tags': ['z']}
{'tags': ['x', 'y']}
```

The example from RFC 7396: `c.f` is removed, `a` is replaced, `c.d` is kept; the `tags` array is replaced entirely. Merge Patch has no way to set a value to `null` or change a single array element; JSON Patch can, but is more complex.

## Gotchas

### PATCH need not be idempotent

```python
patch = [{"op": "add", "path": "/tags/-", "value": "new"}]
doc = {"tags": ["x"]}
once = json_patch(doc, patch)
twice = json_patch(once, patch)
print(once, twice, once == twice)               # PATCH is not required to be idempotent

merged_once = merge_patch(doc, {"title": "t"})
print(merge_patch(merged_once, {"title": "t"}) == merged_once)    # a merge patch of values is
```

```text
{'tags': ['x', 'new']} {'tags': ['x', 'new', 'new']} False
True
```

A JSON Patch `add` to the end of an array adds a second element when repeated. A Merge Patch of values is idempotent, but with retries after a timeout a JSON Patch `PATCH` is dangerous: use `If-Match` or an idempotency key.

### An ETag from unstable serialization

```python
import hashlib
import json

a = {"id": 1, "title": "x"}
b = {"title": "x", "id": 1}                      # the same data, keys in another order


def naive(obj):
    return hashlib.sha256(json.dumps(obj).encode()).hexdigest()[:8]


def canonical(obj):
    return hashlib.sha256(json.dumps(obj, sort_keys=True, separators=(",", ":")).encode()).hexdigest()[:8]


print(naive(a) == naive(b), canonical(a) == canonical(b))
```

```text
False True
```

The same data with a different key order gives different hashes: clients get extra `200`s instead of `304`s, and `If-Match` starts randomly giving `412`. Compute the tag from the canonical representation or from a version number in the database.

### Vary

```python
def shared_cache(vary):
    """A shared cache that stores GET /orders/1; `vary` says which request headers form the key."""
    store = {}

    def get(url, accept, origin):
        key = (url,) + ((accept,) if vary else ())
        if key not in store:
            store[key] = origin(url, accept)
        return store[key]
    return get


origin = lambda url, accept: "XML" if accept == "application/xml" else "JSON"
for vary in (False, True):
    get = shared_cache(vary)
    first = get("/orders/1", "application/xml", origin)
    second = get("/orders/1", "application/json", origin)
    print(f"Vary: Accept = {vary}:", first, second)
```

```text
Vary: Accept = False: XML XML
Vary: Accept = True: XML JSON
```

Without `Vary: Accept` a shared cache serves the first stored representation to everyone: a client that asked for JSON gets XML. This is both a correctness bug and a security hole (content substitution for other users).

### Other

- `404` instead of `403` is sometimes chosen to avoid revealing a resource's existence, but then it must be done the same way everywhere.
- `Location` may be relative; the client resolves it against the request address.
- `If-Match: *` means "the resource exists"; `If-None-Match: *` on `PUT` means "create only if the resource does not exist".
- `Last-Modified` with one-second resolution cannot tell apart two edits in the same second: `ETag` is more reliable for concurrency.
- `204` must not contain a body, nor must `304`; `HEAD` returns the same headers as `GET`, without a body.
- A version in the address (`/v2/`) and negotiation by `Accept` at the same time confuse clients; choose one scheme.

## Trade-offs and alternatives

- **REST and RPC.** REST suits data and long-lived public contracts with caching; RPC and gRPC are better for internal calls with a strict schema, streaming and low latency (see [real-time communication and RPC](../../../networks/modules/09-realtime-and-rpc/advanced.en.md)).
- **REST and GraphQL.** GraphQL saves requests for heterogeneous selections but loses caching by address and complicates load control.
- **Full HATEOAS and "level 2".** Hypermedia pays off with independent evolution of many clients and complex states; for two own frontends level 2 and good documentation (OpenAPI) are usually enough.
- **A version in the address or in the content type.** An address is simpler for people and tools, a content type is more precise in the model but harder to debug.
- **A synchronous reply or `202`.** Asynchrony complicates clients; choose it when the operation is really long or depends on external systems.

## Interview questions

**1. Name the constraints of REST.**

<details><summary>Answer</summary>

Client-server, statelessness, caching, uniform interface, layered system and the optional code on demand. The uniform interface includes identification of resources, manipulation through representations, self-descriptive messages and hypermedia (HATEOAS).

</details>

**2. What does "stateless" mean in REST?**

<details><summary>Answer</summary>

The server keeps no client session state between requests: each request contains everything needed to process it (for example a token). Resource state is of course stored, but conversation state is not. This lets any instance serve any request.

</details>

**3. What is the Richardson maturity model?**

<details><summary>Answer</summary>

A four-level scale: 0 — HTTP as a transport, 1 — resources, 2 — methods and status codes, 3 — hypermedia. It describes how much an API uses the capabilities of HTTP but prescribes nothing itself.

</details>

**4. What is HATEOAS and why is it needed?**

<details><summary>Answer</summary>

A response contains links to the permitted actions, and the client follows them rather than pre-known addresses. This reduces coupling between client and server (the server changes addresses and transition rules) and moves the logic of "what can be done now" to the server.

</details>

**5. How do `PUT`, `PATCH` and `POST` differ?**

<details><summary>Answer</summary>

`PUT` replaces a resource entirely and is idempotent. `PATCH` applies a partial change and in general is not idempotent. `POST` creates in a collection or triggers an action and is not idempotent.

</details>

**6. How do `ETag` and `If-None-Match` work?**

<details><summary>Answer</summary>

The server returns an `ETag`, the client stores it and sends it in `If-None-Match` on a repeated `GET`. If the version has not changed, the server answers `304` with no body, and the client uses its cached copy.

</details>

**7. How do you prevent a "lost update" in REST?**

<details><summary>Answer</summary>

Optimistic concurrency: the client sends `If-Match` with the `ETag` read earlier; if the version has changed, the server answers `412 Precondition Failed`, and the server may require the header, answering `428`.

</details>

**8. How does `no-cache` differ from `no-store`?**

<details><summary>Answer</summary>

`no-cache` allows storing the response but requires validation with the server before each use. `no-store` forbids storing the response at all.

</details>

**9. How do you express a long-running operation?**

<details><summary>Answer</summary>

`POST` returns `202 Accepted` with a `Location` to an operation resource and `Retry-After`. The client polls the resource and on completion gets `303 See Other` to the result or a link to it in the body. The operation can be cancelled with `DELETE`.

</details>

**10. How do you change an API without breaking clients?**

<details><summary>Answer</summary>

Make only compatible changes (new optional fields and resources), require tolerant reading from clients, and for incompatible changes release a new version (in the address or content type) and announce deprecation in advance with the `Deprecation` and `Sunset` headers.

</details>

**11. (Trick) `DELETE` returned `204`, and on repeat `404`. Is idempotency violated?**

<details><summary>Answer</summary>

No. Idempotency concerns the server state: after the first and after the second call the resource is gone. The responses may differ.

</details>

**12. (Trick) The response depends on `Accept`, but `Vary` is not set. What will happen?**

<details><summary>Answer</summary>

A shared cache will store the first representation and serve it to all clients regardless of `Accept`. `Vary: Accept` is needed so that the cache distinguishes representations.

</details>

**13. (Trick) A JSON Merge Patch `{"tags": ["z"]}` is applied to `{"tags": ["x", "y"]}`. What results?**

<details><summary>Answer</summary>

`{"tags": ["z"]}`: arrays are replaced entirely, not merged element by element.

</details>

**14. When is HATEOAS not worth the effort?**

<details><summary>Answer</summary>

When the API has few clients under your control, the states are simple, and clients ship together with the server anyway. Then level 2 and documentation (for example OpenAPI) are enough.

</details>

## Cheat sheet

- Constraints: client-server, stateless, cache, uniform interface, layers (+ code on demand).
- Richardson: 0 one endpoint, 1 resources, 2 methods and statuses, 3 hypermedia.
- `GET` is safe; `PUT` and `DELETE` are idempotent; `POST` and usually `PATCH` are not.
- Cache: `max-age`, `no-cache` (validate), `no-store` (do not store), `Vary`, `ETag` + `If-None-Match` → 304.
- Concurrency: `If-Match` → 412; requiring a conditional request → 428.
- Long operation: 202 + `Location` + `Retry-After`, then 303 to the result.
- Evolution: compatible changes, content negotiation, `Deprecation` and `Sunset`.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [HTTP](../../../networks/modules/05-http/overview.en.md), [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 5789: PATCH Method for HTTP](https://www.rfc-editor.org/rfc/rfc5789)
- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396)
- [RFC 6902: JSON Patch](https://www.rfc-editor.org/rfc/rfc6902)
- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288)
- [RFC 6585: Additional HTTP Status Codes](https://www.rfc-editor.org/rfc/rfc6585)
