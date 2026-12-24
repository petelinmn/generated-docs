---
title: "Working with LLM APIs: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-24
---

# Working with LLM APIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md) and [module 02](../02-prompt-engineering/overview.en.md). The code was run on Python 3.15 without a network.

## What this module is about

A model usually works not in your program but on the provider's server: the program sends an HTTP request with messages and receives a response with text and usage information. The module covers the shape of such a request, the fact that the server does not remember previous calls, the role of the access key, rate limits and cutting the answer at `max_tokens`. The running example is a support chat client that talks to a local server stub. It builds on [module 01](../01-how-llms-work/basics.en.md) (tokens and the context window) and [module 02](../02-prompt-engineering/basics.en.md) (messages and roles); the HTTP client and Python streams are from the [Python track](../../../python/modules/11-files-and-io/basics.en.md).

By the end of the module the reader can:

- compose a request to a messages API and read the answer and `usage`;
- explain why the client keeps the dialogue history itself;
- treat an access key as a secret;
- retry a request on `429` and `5xx` and not retry on `401`;
- recognize a truncated answer by `stop_reason`.

## Request shape

| Field | Meaning |
|---|---|
| `model` | the model identifier |
| `messages` | history: roles `user` and `assistant` |
| system message | permanent rules (differs by provider) |
| `max_tokens` | the limit of the answer length |
| `temperature` etc. | sampling parameters ([module 01](../01-how-llms-work/basics.en.md#sampling-and-temperature)) |

A comparison of two styles (the model identifier is a placeholder):

```python
import json

def anthropic_style(model, system, user, max_tokens):
    # system is a top-level field; max_tokens is required
    return {"model": model, "max_tokens": max_tokens, "system": system,
            "messages": [{"role": "user", "content": user}]}

def openai_style(model, system, user):
    # system is just the first message
    return {"model": model,
            "messages": [{"role": "system", "content": system},
                         {"role": "user", "content": user}]}

a = anthropic_style("<model>", "Be brief.", "Hi", 256)
o = openai_style("<model>", "Be brief.", "Hi")
print(json.dumps(a))
print(json.dumps(o))
print("same messages count:", len(a["messages"]), len(o["messages"]))
```

```text
{"model": "<model>", "max_tokens": 256, "system": "Be brief.", "messages": [{"role": "user", "content": "Hi"}]}
{"model": "<model>", "messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}]}
same messages count: 1 2
```

In the Anthropic Messages API style the system instruction is a separate top-level field and `max_tokens` is mandatory; in the OpenAI Chat Completions style the system is the first message. Check the exact fields against the documentation ([Claude](../../../claude/modules/02-messages-api/overview.en.md)).

## Stateless

The server does not remember previous requests: you send the whole history again and add the assistant's answer to it yourself. That is why a long dialogue gets more expensive ([token economics](../01-how-llms-work/advanced.en.md#token-economics)).

## Keys and security

- A key is a secret: an environment variable or a secrets manager, not code and not the repository.
- Do not send a key to the browser: call the API from a server.
- Limit the key's rights and budget.

## An SDK or raw HTTP

A provider's SDK takes care of authentication, retries, types and streaming. Raw HTTP is for understanding and rare cases.

## Common beginner mistakes

- ❌ A key in code → ✅ an environment variable.
- ❌ Expecting the server to remember the dialogue → ✅ send the history.
- ❌ Not setting an answer limit → ✅ set `max_tokens` consciously.
- ❌ Calling a real API in tests → ✅ a stub.

## An analogy: a call to a help desk

An API call is a call to a help desk where the operator does not remember previous calls: each time you must give your name (the key) and retell the whole point of the conversation (the message history). If the line is busy (`429`) call back after a pause. If you gave a wrong number (`401`) repeating is pointless. And you can tell the operator "answer in no more than three words" (`max_tokens`) and if the answer did not fit they will cut it off mid-sentence — a `max_tokens` note will say so.

```mermaid
sequenceDiagram
    participant C as Chat client
    participant S as API server
    C->>S: POST messages (key + full history)
    S-->>C: 429 Retry-After
    C->>S: the same POST again
    S-->>C: 200 text + stop_reason + usage
    C->>C: append the answer to the history
    C->>S: POST messages (history + new question)
    S-->>C: 200
```

## A scenario: a chat client with a retry on `429`

A local server in a thread imitates the shape of a messages endpoint: it checks the key header, answers `429` once, counts "tokens" as words and cuts the answer at `max_tokens`. The class `Chat` keeps the history, sends the request through `urllib` and repeats it on `429`, `500` and `503`. This is not a real provider but a stub of the same shape: the code runs without a network and a key and the client takes the key from an environment variable. The script `client.py` (Python 3.13):

```python
import json
import os
import threading
import time
import urllib.error
import urllib.request
from http.server import BaseHTTPRequestHandler, HTTPServer

API_KEY = "test-key-123"          # the fake server's expected key; the client reads its own from the environment
state = {"requests": 0}


class FakeApi(BaseHTTPRequestHandler):
    """A tiny fake of a messages endpoint. It is NOT a real provider: it only mimics the shape."""

    def do_POST(self):
        state["requests"] += 1
        body = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        if self.headers.get("x-api-key") != API_KEY:
            return self.reply(401, {"error": "invalid api key"})
        if state["requests"] == 2:                      # the second call is rate limited once
            return self.reply(429, {"error": "rate limited"}, {"Retry-After": "0"})
        words = sum(len(m["content"].split()) for m in body["messages"])
        text = f"I see {len(body['messages'])} message(s) in this request."
        out_tokens = len(text.split())
        stop = "end_turn"
        if out_tokens > body["max_tokens"]:
            text, out_tokens, stop = " ".join(text.split()[: body["max_tokens"]]), body["max_tokens"], "max_tokens"
        self.reply(200, {"content": [{"type": "text", "text": text}], "stop_reason": stop,
                         "usage": {"input_tokens": words, "output_tokens": out_tokens}})

    def reply(self, status, payload, headers=None):
        data = json.dumps(payload).encode()
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        for k, v in (headers or {}).items():
            self.send_header(k, v)
        self.end_headers()
        self.wfile.write(data)

    def log_message(self, *args):                       # keep the output clean
        pass


class Chat:
    def __init__(self, url, key, max_tokens=64):
        self.url, self.key, self.max_tokens = url, key, max_tokens
        self.history = []                               # the server is stateless: we keep the history

    def send(self, user_text):
        self.history.append({"role": "user", "content": user_text})
        payload = {"model": "<model>", "max_tokens": self.max_tokens, "messages": self.history}
        for attempt in range(1, 4):
            req = urllib.request.Request(self.url, json.dumps(payload).encode(),
                                         {"x-api-key": self.key, "Content-Type": "application/json"})
            try:
                with urllib.request.urlopen(req) as resp:
                    data = json.load(resp)
                break
            except urllib.error.HTTPError as e:
                if e.code in (429, 500, 503) and attempt < 3:
                    print(f"  attempt {attempt}: HTTP {e.code}, retrying")
                    time.sleep(float(e.headers.get("Retry-After", "0")))
                    continue
                raise
        text = data["content"][0]["text"]
        self.history.append({"role": "assistant", "content": text})
        return text, data["stop_reason"], data["usage"]


server = HTTPServer(("127.0.0.1", 0), FakeApi)
threading.Thread(target=server.serve_forever, daemon=True).start()
url = f"http://127.0.0.1:{server.server_port}/v1/messages"

os.environ["SHOP_LLM_KEY"] = API_KEY                    # in real life the key is set outside the program
chat = Chat(url, os.environ["SHOP_LLM_KEY"])

print("wrong key:", end=" ")
try:
    Chat(url, "oops").send("Hi")
except urllib.error.HTTPError as e:
    print("HTTP", e.code)

print(chat.send("Where is my order 1042?"))             # this is the 2nd server request: 429, then a retry
print(chat.send("And can I change the address?"))
print("history length:", len(chat.history))
print(Chat(url, API_KEY, max_tokens=3).send("Hello there"))
server.shutdown()
```

```text
wrong key: HTTP 401
  attempt 1: HTTP 429, retrying
('I see 1 message(s) in this request.', 'end_turn', {'input_tokens': 5, 'output_tokens': 7})
('I see 3 message(s) in this request.', 'end_turn', {'input_tokens': 18, 'output_tokens': 7})
history length: 4
('I see 1', 'max_tokens', {'input_tokens': 2, 'output_tokens': 3})
```

### Walkthrough

- The first output line `wrong key: HTTP 401` — the server rejected a wrong key. Repeating makes no sense in this case so the client rethrows the error (`raise`): only temporary errors are retried. In a real program the key is read from the environment (`os.environ[...]`), does not lie in the code and does not get into the repository; here it is set in the script only because the server is local too.
- The line `attempt 1: HTTP 429, retrying` — the second request to the server got `429`. The client waited the time from the `Retry-After` header and repeated the request; the second attempt passed and the first answer returned `I see 1 message(s)`. Such a loop with a limited number of attempts is needed for `429` and `5xx` and in real programs the pause is made growing (exponential backoff with a small random spread) so that clients do not repeat requests simultaneously ([module 15 "Production"](../15-production/basics.en.md)).
- The second call returned `I see 3 message(s)`: the server remembers nothing and the client itself sent the whole history — a question, an answer and a new question. In `usage` the number of input tokens grew from 5 to 18 although the new question is short: each turn is paid again together with the whole history. So a long dialogue gets more expensive faster than it grows and the history has to be compressed ([module 12](../12-context-engineering/basics.en.md)). If the assistant's answer is not added to the history (checked in "Try it yourself") the model "forgets" its own words.
- In the last line `max_tokens=3`: the answer is cut at the third word (`I see 1`) and `stop_reason` equals `max_tokens` and not `end_turn`. A program must check this note: a truncated answer looks complete but may break off in the middle of JSON or a phrase. So `max_tokens` is chosen with a margin for the expected answer length and the truncation case is handled.
- Request shapes differ between providers (where the system message lies, whether `max_tokens` is mandatory, what fields in the response are called) so real programs use the provider's SDK: it takes care of authentication, retries, types and streaming. Raw HTTP, as here, is useful for understanding what happens under the SDK and for rare cases.

## When to use what

| Task | Solution | Note |
|---|---|---|
| a dialogue of several turns | the client keeps and sends the history | the server is stateless |
| an access key | an environment variable, a secrets manager | not in code, not in a browser |
| `429`, `5xx` | a retry with a pause and an attempt limit | respect `Retry-After` |
| `401`, `400` | do not retry | fix the request or the key |
| the answer is cut off | check `stop_reason` | increase `max_tokens` |
| cost | `usage` in the response | input and output tokens separately |
| the answer as it is generated | streaming | lower latency to the first token |
| tests | a server or client stub | without a network and a key |

Comparison: calling an LLM is like any external HTTP service (a payment gateway, a mail API): a key, rate limits, retries, timeouts ([Python: HTTP clients](../../../python/modules/19-web-fastapi/basics.en.md)). The specifics of an LLM are payment by tokens, long answers (hence streaming), nondeterminism and that an answer may be incomplete yet "successful" by status code. An alternative to a cloud API is a local model ([module 11](../11-local-models/basics.en.md)): no payment per token and no data sent outside but resources and maintenance are needed.

## Try it yourself

1. Do not add the assistant answer to `self.history` and send two questions in a row. What does the server report about the number of messages in the second request?
2. Make the client not retry on `429`. How does the run end?
3. Set `max_tokens=64` instead of `3` in the last request. What changes in `stop_reason`?

<details>
<summary>Answers</summary>

1. The server sees 2 messages (`I see 2 message(s)`) instead of 3: both are user questions, the assistant's answer is not in the history and the model does not know what it said before.
2. The exception `urllib.error.HTTPError: HTTP Error 429: Too Many Requests`: a temporary error turns into a program failure. So `429` and `5xx` are retried a limited number of times.
3. `stop_reason` becomes `end_turn` and the answer complete (`I see 1 message(s) in this request.`).

</details>

## Summary

- A request contains a model, messages and limits; the response — text, the stop reason and `usage`.
- The server is stateless: the history is kept and sent by the client so each turn is paid again.
- A key is a secret: the environment or a secrets manager, not code and not a browser.
- Temporary errors (`429`, `5xx`) are retried with a pause and others are not.
- An answer with `stop_reason = max_tokens` is truncated and needs handling.

**Next:** so far the answer was free text and a program would have to parse it itself. How to require an answer by a schema from a model and check it reliably is in the module [Structured output](../04-structured-output/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)

## Sources

- [Messages API — Anthropic](https://docs.anthropic.com/en/api/messages)
- [Chat Completions — OpenAI API reference](https://platform.openai.com/docs/api-reference/chat)
