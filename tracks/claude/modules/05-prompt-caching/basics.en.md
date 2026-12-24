---
title: "Prompt caching: basics"
lang: en
track: claude
kind: module
doc: basics
slug: 05-prompt-caching
part: 1
tags: [claude, prompt-caching, cache-control, usage, cost-optimization]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Prompt caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md) · **Time:** ~1 h

## What this module is about

If every request starts with the same large text — instructions, a reference, a document, a description of tools — paying for its processing each time is wasteful. Prompt caching stores the processed prefix and reads it for a small fraction of the price and time. The module analyzes how a prefix works, automatic and explicit caching, reading `usage`, the price of writing and reading; the through scenario in Python models a prefix cache with a time to live (TTL) and counts when caching pays off. It builds on [module 02](../02-messages-api/basics.en.md) (request structure: tools, `system`, `messages` and `usage`) and [module 04](../04-structured-output/basics.en.md) (a schema is also part of the repeating prefix).

By the end of the module the reader can:

- explain that a prefix is cached and a full match is needed;
- place the unchanging part at the start and the changing one at the end;
- read the `usage` fields about cache writes and reads;
- estimate the payback of a cache by price multipliers.

## How the code was checked

There was no API key during preparation, so the code was run against a **local mock server** (as in [module 02](../02-messages-api/basics.en.md)): it accepts requests from the `anthropic` 2.13.0 SDK, saves the body and returns a predefined `usage` field (with a cache write or read). What was checked are the request shapes, parsing of `usage` and the calculations; **real caching on the service side, hits and misses on real models were not checked**. The rules and prices come from the documentation page "Prompt caching".

## Why it matters

If every request starts with the same large text (instructions, a reference, a document, a description of tools), it can be processed once and then read cheaply from the cache. The gain is in the cost and latency of repeated requests.

## How a prefix works

A request's **prefix** is cached: everything up to and including the block with `cache_control`, in the order `tools` → `system` → `messages`. A hit is possible only with a **full match** of the prefix (all text and images). This means:

- the cache helps when the **shared part is at the start** and the changing part at the end;
- any change inside the prefix invalidates everything after it;
- caching does not change the result of the answer, only the cost and speed.

## Automatic caching

The simplest way is `cache_control` at the top level of the request: the point is put on the last cacheable block and moves forward by itself as the conversation grows.

```python
r = client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    cache_control={"type": "ephemeral"},
    system=BIG,  # a long unchanging text
    messages=[{"role": "user", "content": "Summarize"}],
)
u = r.usage
print(u.input_tokens, u.cache_creation_input_tokens, u.cache_read_input_tokens, u.cache_creation.ephemeral_5m_input_tokens, u.cache_creation.ephemeral_1h_input_tokens)
```

```text
20 2048 0 2048 0
```

In the experiment the SDK sent `"cache_control": {"type": "ephemeral"}` in the request body, and the mock returned a write of 2048 tokens (`cache_creation_input_tokens`), the 5-minute part (`ephemeral_5m_input_tokens`) and 20 uncached tokens in `input_tokens`.

## Explicit breakpoints

For precise control `cache_control` is put on specific blocks. The default TTL is 5 minutes; for an hour add `"ttl": "1h"`:

```python
r = client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    system=[{"type": "text", "text": "You are an expert.", "cache_control": {"type": "ephemeral", "ttl": "1h"}}],
    messages=[{"role": "user", "content": "Q"}],
)
print(r.usage.cache_read_input_tokens)
```

```text
2048
```

(In the experiment the mock returned a read of 2048 tokens; the request body contained `{"type": "ephemeral", "ttl": "1h"}` in the `system` block.) For tools `cache_control` is put on the **last** tool: all tools before it and it itself are cached as one prefix (in the experiment the request had `cache_control` only on the second tool). The maximum is **4 breakpoints** per request; automatic mode takes one.

## Reading usage

The effect is visible in `usage`:

| Field | Meaning |
|---|---|
| `input_tokens` | tokens **after** the last breakpoint: not cached |
| `cache_creation_input_tokens` | written to the cache |
| `cache_read_input_tokens` | read from the cache |
| `cache_creation.ephemeral_5m_input_tokens` / `ephemeral_1h_input_tokens` | the write split by TTL (the sum equals `cache_creation_input_tokens`) |

The total input size: `cache_read_input_tokens + cache_creation_input_tokens + input_tokens` (in the experiment `0 + 2048 + 20 = 2068`). If `cache_creation_input_tokens` and `cache_read_input_tokens` are both `0`, the prefix was not cached: it is shorter than the model's minimum or no breakpoint was set.

## What it costs

Relative to the base price of input tokens:

| Operation | Multiplier |
|---|---|
| A 5-minute write | 1.25× |
| A 1-hour write | 2× |
| A cache read | 0.1× (lower on a number of models; see the [expert theory](expert.en.md#reference)) |
| Ordinary input with no cache | 1× |

A calculation at a conventional base price of $5 per million tokens (a number for the example, not the price of a specific model):

```python
def cost(usage, base=5.0, mult_write5=1.25, mult_write1h=2.0, mult_read=0.1):
    per = base / 1_000_000
    cc = usage.cache_creation
    w5 = cc.ephemeral_5m_input_tokens if cc else usage.cache_creation_input_tokens
    w1 = cc.ephemeral_1h_input_tokens if cc else 0
    return per * (usage.input_tokens + w5 * mult_write5 + w1 * mult_write1h + usage.cache_read_input_tokens * mult_read)
```

```python
w, h = usage_of_write_request, usage_of_read_request   # usage from the experiment on the mock
nocache = 5.0 / 1_000_000 * (20 + 2048)
print(round(cost(w), 6), round(cost(h), 6), round(nocache, 6), round(cost(h) / nocache, 3))
```

```text
0.0129 0.001124 0.01034 0.109
```

The numbers are the cost of the write, the cost of the read, the cost without a cache and the ratio "read / without cache". For 2048 cacheable tokens and 20 ordinary ones, the first send (the write) is about a quarter more expensive than a request without a cache, but every read costs about 11% of the ordinary price. The cache pays off from the second request if the prefix matches. The calculation shows orders of magnitude: take real prices from the price list.

## Beginner mistakes

- ❌ Caching a prefix shorter than the model's minimum → ✅ check the minimum length and `usage`.
- ❌ Putting changing text (time, UUID) at the start → ✅ stable at the start, variable at the end.
- ❌ Changing tools or `system` between requests → ✅ keep them unchanged.
- ❌ Expecting savings from the first request → ✅ the write is dearer; the gain is on repeats.
- ❌ Not looking at `usage` → ✅ check `cache_read_input_tokens`.
- ❌ More than 4 breakpoints → ✅ 400.

## An analogy: prep work in a kitchen

A cook cuts vegetables in advance for all dishes of a shift: the first dish is more expensive because it includes the prep and the next ones take the ready one. But if the recipe changed at the very beginning (another knife, another cut) the prep has to be done again and if the shift is over the prep is thrown away. So it is with a cache: the gain is only from an identical start and while the prep is fresh.

```mermaid
sequenceDiagram
  participant C as client
  participant K as cache
  C->>K: prefix P + question 1
  K-->>C: miss: write P (1.25x)
  C->>K: prefix P + question 2 (within 5 min)
  K-->>C: hit: read P (0.1x)
  C->>K: prefix P changed by one character
  K-->>C: miss: write again
```

## A scenario: a prefix cache with a TTL

The class `PrefixCache` stores prefixes and their expiry time: a hit is possible only with a full match of the prefix and a live TTL (five minutes by default). The price multipliers are taken from this module (a 5-minute write is 1.25×, an hour 2×, a read 0.1×) and the base price is conventional, only for the example. The script `cache.py` uses only the standard library (Python 3.13); token counting is by words, real counting is done by the API:

```python
BASE = 5.0 / 1_000_000                 # a conventional price per input token, for the example only
WRITE_5M, WRITE_1H, READ = 1.25, 2.0, 0.1

class PrefixCache:
    """Model of prompt caching: a hit needs a FULL match of the prefix and a live TTL."""
    def __init__(self): self.entries = {}          # prefix -> expires_at (seconds)

    def request(self, prefix, rest, now, ttl=300):
        n_prefix, n_rest = len(prefix.split()), len(rest.split())
        live = self.entries.get(prefix, -1) >= now
        if live:
            usage = dict(read=n_prefix, write=0, plain=n_rest)
        else:
            usage = dict(read=0, write=n_prefix, plain=n_rest)
        self.entries[prefix] = now + ttl            # a read refreshes the TTL; a write creates the entry
        mult = READ if live else (WRITE_5M if ttl == 300 else WRITE_1H)
        usage["cost"] = round((usage["plain"] + (usage["read"] + usage["write"]) * mult) * BASE, 8)
        return usage

doc = "reference " * 2000                       # a long unchanging text (2000 tokens)
cache = PrefixCache()
for label, prefix, rest, t in (
    ("first request", doc, "Summarize", 0),
    ("30 s later", doc, "List the risks", 30),
    ("one char changed in the prefix", "X" + doc, "List the risks", 60),
    ("after the 5 min TTL expired", doc, "Summarize", 500),
):
    u = cache.request(prefix, rest, t)
    print(f"{label:32} read={u['read']:5} write={u['write']:5} plain={u['plain']:2} cost=${u['cost']:.5f}")

no_cache = (2000 + 2) * BASE
print(f"without caching one request costs ${no_cache:.5f}")

# break-even: a 5-minute write pays 1.25x once; each hit pays 0.1x instead of 1x.
def total(requests, cached):
    return requests * 2000 * BASE if not cached else (1.25 + 0.1 * (requests - 1)) * 2000 * BASE
for n in (1, 2, 5):
    print(f"{n} request(s): cached ${total(n, True):.4f} vs plain ${total(n, False):.4f}")
```

```text
first request                    read=    0 write= 2000 plain= 1 cost=$0.01251
30 s later                       read= 2000 write=    0 plain= 3 cost=$0.00102
one char changed in the prefix   read=    0 write= 2000 plain= 3 cost=$0.01252
after the 5 min TTL expired      read=    0 write= 2000 plain= 1 cost=$0.01251
without caching one request costs $0.01001
1 request(s): cached $0.0125 vs plain $0.0100
2 request(s): cached $0.0135 vs plain $0.0200
5 request(s): cached $0.0165 vs plain $0.0500
```

### Walkthrough

- The first request writes 2000 tokens of the prefix (`write=2000`) and costs more than a non-cached one (`$0.01251` versus `$0.01001`). The second one, 30 seconds later, reads the prefix (`read=2000`) and costs ten times less — `$0.00102`.
- The third request changed one character at the start of the prefix: there is no full match, a write again (`write=2000`). The fourth one came after the TTL expired — also a write. That is why variable data (time, user name) must not be placed at the start of a request.
- Payback: one request with a cache is more expensive (1.25×) but the second is already cheaper (`$0.0135` versus `$0.0200`) and on five requests the cost is three times lower. If requests are rare (less often than the TTL) or the prefix is shorter than the model minimum there is no gain.

## When to use what

| Decision | Suits | Does not suit, better |
|---|---|---|
| automatic caching | a conversation where the prefix grows | exact control of points is needed |
| explicit points (`cache_control`) | several stable parts: tools, an instruction, a document | everything changes with each request |
| a 5-minute TTL | frequent requests | rare requests: an hour |
| a 1-hour TTL | sessions with pauses, an expensive prefix | requests every few seconds: 5 minutes suffice |

Comparison: caching does not change the answer but only price and latency unlike shortening the context which changes the answer. For long conversations it is combined with shortening the old part of the history ([module 13](../13-long-context/basics.en.md)). An application cache (whole answers) is another level described in the [LLM](../../../llm/modules/15-production/basics.en.md) track.

## Try it yourself

1. Make the first request with `ttl=3600`. How does the write price change?
2. Send the second request after 400 seconds instead of 30. What results?
3. Where in a request should the current date be placed?

<details>
<summary>Answers</summary>

1. The write price will grow to 2×: `(1 + 2000 × 2) × BASE`; an hour pays off only with a sufficient number of reads within an hour.
2. A write instead of a read: the TTL of 300 seconds has expired.
3. At the end after the cached prefix (for example in a user message): any edit inside the prefix resets the cache for everything that goes after it.

</details>

## Summary

- The prefix of a request is cached in the order `tools` → `system` → `messages` and a full match is needed.
- The unchanging goes at the start and the changing at the end.
- A write is more expensive than ordinary input (1.25× for 5 minutes) and a read is much cheaper (0.1×) so a cache pays off from the second request.
- The effect is visible in `usage`: a write, a read and the unprocessed input.

**Next:** big documents can be cached too; how to pass a document so that the answer refers to sources is in the module [Documents and citations](../06-documents-and-citations/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — TTL, pre-warming, parallel requests, prefix architecture
- Earlier: [02 · Messages API](../02-messages-api/basics.en.md)
- Parallels: [LLM](../../../llm/overview.en.md)

## Sources

- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Cache diagnostics](https://platform.claude.com/docs/en/build-with-claude/cache-diagnostics)
