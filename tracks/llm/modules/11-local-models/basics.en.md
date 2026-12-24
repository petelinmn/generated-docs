---
title: "Local models: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-24
---

# Local models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/overview.en.md). Runtimes and models were not run: the code shows calculations and a request shape; it was run on Python 3.15. Check tool commands and ports against their documentation.

## What this module is about

A cloud API is convenient but it has a price per token, a dependence on the network and data that leaves the company. A local model runs on your own machine. To choose a model and hardware you need to estimate whether it fits in memory, and for the application not to depend on a vendor the client must differ from a cloud one only by an address. The module shows memory estimation (weights and the KV cache), the effect of quantization and context, a client for a server with a compatible route and behavior when the server is unavailable. The running example is the shop help desk that must work without sending requests outside. It builds on [module 03](../03-llm-apis/basics.en.md) (a request to a chat API and message history) and [module 01](../01-how-llms-work/basics.en.md) (parameters, tokens, the context window); the server on `http.server` is analogous to a web application from the [Python track](../../../python/modules/19-web-fastapi/basics.en.md).

By the end of the module the reader can:

- name the reasons to choose a local model and the reasons not to;
- estimate memory for weights and the KV cache;
- explain how quantization and context length change the requirements;
- write a client that switches between servers by changing the address;
- handle an unavailable server.

## Why

- Data does not leave the machine.
- No per-token fee, but there is the cost of hardware and electricity.
- Work without a network.
- Full control of the version: the model will not change "from outside".

## How much memory is needed

Weights take `parameters × bits / 8` bytes; on top come the KV cache and activations, growing with the context length:

```python
def weights_gb(params_billion, bits):
    # weights only; the KV cache and activations come on top
    return params_billion * 1e9 * bits / 8 / 1e9

for bits in (16, 8, 4):
    print(f"7B model at {bits}-bit: {weights_gb(7, bits):.1f} GB")
```

```text
7B model at 16-bit: 14.0 GB
7B model at 8-bit: 7.0 GB
7B model at 4-bit: 3.5 GB
```

This is an estimate of weights only: in practice a margin is needed.

## How they are run

- **Ollama** is a manager and server of local models: it downloads models and serves an API.
- **llama.cpp** is a C/C++ runtime for running models, including on an ordinary CPU; it uses the GGUF format.
- Other servers (vLLM and similar) focus on throughput.

## The client

Many local servers provide a route compatible with the format of cloud chat APIs; then only the address changes:

```python
import json

def chat_request(model, messages, base_url="http://localhost:11434"):
    # many local servers expose an OpenAI-compatible route; the host and port are configuration
    return {"url": f"{base_url}/v1/chat/completions",
            "body": {"model": model, "messages": messages}}

req = chat_request("<local-model>", [{"role": "user", "content": "Hi"}])
print(req["url"])
print(json.dumps(req["body"]))
print(chat_request("<local-model>", [], base_url="http://gpu-box:8000")["url"])
```

```text
http://localhost:11434/v1/chat/completions
{"model": "<local-model>", "messages": [{"role": "user", "content": "Hi"}]}
http://gpu-box:8000/v1/chat/completions
```

The port and path are the configuration of a particular server: check its documentation. The request here is only assembled, no network was called.

## Common beginner mistakes

- ❌ Counting only the weights → ✅ account for the KV cache.
- ❌ Picking the largest model that does not fit → ✅ the memory budget first.
- ❌ Not checking the license → ✅ read the terms.

## An analogy: a home kitchen and delivery

A cloud API is food delivery: quick to start, you pay per serving but the menu and prices are set by the service and it knows the address and the order. A local model is your own kitchen: a stove and a fridge (memory) are needed, a one-time investment and time, but you cook what you want and report nothing to anybody. The size of the fridge limits the menu: a large model does not fit into small memory and compression (quantization) is like freezing into small packages: less space, a slightly worse taste.

```mermaid
flowchart LR
    A[application] --> C[chat client]
    C -->|base_url| L[local server: Ollama, llama.cpp]
    C -->|base_url| K[cloud API]
    L --> W[weights + KV cache in memory]
```

## A scenario: does the model fit and how to call it

Part 1 computes memory for a hypothetical 8-billion-parameter model (the number of layers, key and value heads and the head size are assumptions for the calculation and not data of a specific model): `weights_gb` — the weights, `kv_cache_gb` — the cache of keys and values that grows with context, `fits` — comparison with a 12 GB budget with a 20% margin. Part 2 starts on free ports of `127.0.0.1` two servers of the same format ("local" and "cloud") and shows that the client `chat` distinguishes them only by `base_url`. Part 3 stops a server and shows the error. Real Ollama and llama.cpp were not run: addresses, ports and routes must be checked against their documentation. The script `local.py` uses only the standard library (Python 3.13):

```python
import json
import threading
import urllib.request
from http.server import BaseHTTPRequestHandler, HTTPServer

# 1. Will it fit? Weights plus KV cache for a hypothetical 8B model
# (32 layers, 8 KV heads, head size 128 are assumed numbers).
def weights_gb(params_b, bits):
    return params_b * 1e9 * bits / 8 / 1e9

def kv_cache_gb(layers, kv_heads, head_dim, context, bytes_per=2):
    # 2 = keys and values; grows linearly with the context length
    return 2 * layers * kv_heads * head_dim * context * bytes_per / 1e9

def fits(budget_gb, params_b, bits, context, margin=1.2):
    need = (weights_gb(params_b, bits) + kv_cache_gb(32, 8, 128, context)) * margin
    return round(need, 1), need <= budget_gb

for bits in (16, 8, 4):
    for ctx in (4_096, 32_768):
        need, ok = fits(12, 8, bits, ctx)
        print(f"8B, {bits:2}-bit, context {ctx:6}: need ~{need:5} GB of 12 -> {'fits' if ok else 'too big'}")

# 2. One client, two servers: only the address is configuration.
class FakeServer(BaseHTTPRequestHandler):
    name = "local"
    def do_POST(self):
        body = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        reply = {"choices": [{"message": {"role": "assistant",
                 "content": f"[{self.server.label}] {body['model']} saw {len(body['messages'])} message(s)"}}]}
        data = json.dumps(reply).encode()
        self.send_response(200); self.send_header("Content-Length", str(len(data))); self.end_headers()
        self.wfile.write(data)
    def log_message(self, *a): pass

def start(label):
    srv = HTTPServer(("127.0.0.1", 0), FakeServer)
    srv.label = label
    threading.Thread(target=srv.serve_forever, daemon=True).start()
    return srv, f"http://127.0.0.1:{srv.server_port}"

def chat(base_url, model, messages):
    req = urllib.request.Request(f"{base_url}/v1/chat/completions",
                                 data=json.dumps({"model": model, "messages": messages}).encode(),
                                 headers={"Content-Type": "application/json"})
    with urllib.request.urlopen(req, timeout=5) as r:
        return json.load(r)["choices"][0]["message"]["content"]

local, local_url = start("local")
cloud, cloud_url = start("cloud")
msgs = [{"role": "user", "content": "Hi"}]
print(chat(local_url, "small-local", msgs))
print(chat(cloud_url, "big-cloud", msgs))

# 3. Nothing listening: the failure the application must handle.
local.shutdown(); local.server_close()
try:
    chat(local_url, "small-local", msgs)
except Exception as e:
    print("server down:", type(e).__name__)
cloud.shutdown(); cloud.server_close()
```

```text
8B, 16-bit, context   4096: need ~ 19.8 GB of 12 -> too big
8B, 16-bit, context  32768: need ~ 24.4 GB of 12 -> too big
8B,  8-bit, context   4096: need ~ 10.2 GB of 12 -> fits
8B,  8-bit, context  32768: need ~ 14.8 GB of 12 -> too big
8B,  4-bit, context   4096: need ~  5.4 GB of 12 -> fits
8B,  4-bit, context  32768: need ~ 10.0 GB of 12 -> fits
[local] small-local saw 1 message(s)
[cloud] big-cloud saw 1 message(s)
server down: URLError
```

### Walkthrough

- In 16-bit form an eight-billion-parameter model does not fit at any context: the 16 GB of weights exceed the budget before the cache. In 8-bit form it fits at context 4096 (about 10.2 GB) but not at 32,768 (14.8 GB): the KV cache grows. In 4-bit form it fits even with a long context (about 10 GB). Quantization is the main way to squeeze a model into memory but it lowers quality and this effect is measured by evaluation ([module 10](../10-evals/basics.en.md)).
- The KV cache grows linearly with context length: at 32,768 tokens it takes about 4.3 GB, at 65,536 about 8.6 GB (see "Try it yourself"). So a long context is "expensive" in memory even if the weights are small and this is one reason to limit context ([module 12](../12-context-engineering/basics.en.md)).
- Part 2: both servers answer in the same format, the client is called twice with different `base_url` and models and the answers are marked `[local]` and `[cloud]`. All the application code stays the same; the address in the configuration changes. This way one can keep a local model for sensitive data and a cloud one for difficult tasks. Compatibility concerns the route and format and not quality: identical requests to different models will give different answers.
- Part 3: after the server stops the client gets `URLError`. For a local server this is an ordinary situation — the process is not started or the model is still loading. The application handles it explicitly: a clear message, a retry or a switch to a fallback server (as in [module 03](../03-llm-apis/basics.en.md)).

## When to use what

| Option | Suits | Does not suit |
|---|---|---|
| a local model | data cannot be sent outside, offline, a fixed version | the best possible model is needed and there is no hardware |
| a cloud API | a quick start, strong models, few requests | strict data requirements, a very large volume of requests |
| a rented GPU server with your own model | your own data and a large model | no operations team |
| a small model on a CPU | simple classification and extraction | complex reasoning |

Comparison: the choice between a local model and an API resembles the choice between your own server and a cloud DBMS. Your own server gives control and predictability under a stable load but requires operations; the cloud pays off with a small or spiky load. The decision is made from data: the cost of requests per month against the cost of hardware and people and the result of a quality evaluation of both models on your own dataset.

## Try it yourself

1. Call `fits(12, 8, 4, 131_072)`. Will the 4-bit model fit at context 131,072?
2. Compare `kv_cache_gb(32, 8, 128, 32768)` and the same for 65,536.
3. What does `fits(8, 8, 8, 4096, margin=1.0)` return?

<details>
<summary>Answers</summary>

1. `(25.4, False)`: even in 4 bits the weights are small (4 GB) but the KV cache at such context takes about 17 GB — a long context outweighs.
2. 4.29 and 8.59 GB: the cache doubles together with the context.
3. `(8.5, False)`: 8 GB of weights plus about 0.5 GB of cache — even without a margin nobody runs this tight in practice.

</details>

## Summary

- A local model gives privacy, independence from the network and version control but requires hardware and operations.
- Memory is weights plus the KV cache; the cache grows with context length.
- Quantization reduces weights and worsens quality; the effect is measured on your own data.
- A compatible route lets you switch between servers by changing the address.
- Unavailability of a local server is handled explicitly.

**Next:** context is the most expensive resource both locally and in the cloud. What exactly to put in the window and how not to overflow it is in the module [Context engineering](../12-context-engineering/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [10 · Evals](../10-evals/overview.en.md)

## Sources

- [Ollama documentation](https://github.com/ollama/ollama/tree/main/docs)
- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
