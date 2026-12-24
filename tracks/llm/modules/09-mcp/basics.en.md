---
title: "MCP: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-24
---

# MCP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 05](../05-tool-use/overview.en.md). The examples show message shapes; SDKs and real servers were not run. The code was run on Python 3.15. Check exact specification versions and methods against the [official documentation](https://modelcontextprotocol.io/specification).

## What this module is about

A tool for orders written for one application cannot be connected to another without rewriting: each has its own format of description and call. MCP (Model Context Protocol) is an open protocol by which an application with a model talks to a server with tools, data and templates. The module shows the roles of host, client and server, three kinds of server capabilities, the exchange of JSON-RPC messages and the difference between a protocol error and a tool error. The running example is an orders server with one tool `get_order_status`. It builds on [module 05](../05-tool-use/basics.en.md) (a tool description and the call loop), [module 08](../08-agents/basics.en.md) (an agent chooses tools) and [module 04](../04-structured-output/basics.en.md) (a JSON schema of arguments).

By the end of the module the reader can:

- name the roles of host, client and server and the three kinds of server capabilities;
- read a JSON-RPC request and response: `id`, `method`, `result`, `error`;
- tell a protocol error from a tool error (`isError`);
- explain how a host turns server descriptions into model tools;
- name the risks of connecting a third-party server.

## Roles

| Role | What it does |
|---|---|
| Host | the application where the model runs |
| Client | a part of the host, holds a connection to one server |
| Server | provides tools, resources and prompts |

## Server capabilities

| Capability | What it is | Who controls |
|---|---|---|
| Tools | actions the model calls | the model |
| Resources | data for the context (files, records) | the application |
| Prompts | ready message templates | the user |

## Messages

A request contains `jsonrpc`, `id`, `method` and `params`; a response has the same `id` and either `result` or `error`:

```python
import json

TOOLS = [{"name": "add", "description": "Add two numbers",
          "inputSchema": {"type": "object",
                          "properties": {"a": {"type": "number"}, "b": {"type": "number"}},
                          "required": ["a", "b"]}}]

def handle(req):
    method, rid = req.get("method"), req.get("id")
    if method == "tools/list":
        return {"jsonrpc": "2.0", "id": rid, "result": {"tools": TOOLS}}
    if method == "tools/call":
        p = req["params"]
        if p["name"] != "add":
            return {"jsonrpc": "2.0", "id": rid, "error": {"code": -32602, "message": "unknown tool"}}
        try:
            total = p["arguments"]["a"] + p["arguments"]["b"]
            result = {"content": [{"type": "text", "text": str(total)}], "isError": False}
        except KeyError as e:
            # tool-level failures are results with isError, not protocol errors
            result = {"content": [{"type": "text", "text": f"missing argument {e}"}], "isError": True}
        return {"jsonrpc": "2.0", "id": rid, "result": result}
    return {"jsonrpc": "2.0", "id": rid, "error": {"code": -32601, "message": "method not found"}}

for req in [
    {"jsonrpc": "2.0", "id": 1, "method": "tools/list"},
    {"jsonrpc": "2.0", "id": 2, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 2, "b": 3}}},
    {"jsonrpc": "2.0", "id": 3, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 2}}},
    {"jsonrpc": "2.0", "id": 4, "method": "tools/call", "params": {"name": "nope", "arguments": {}}},
    {"jsonrpc": "2.0", "id": 5, "method": "ping2"},
]:
    print(json.dumps(handle(req)))
```

```text
{"jsonrpc": "2.0", "id": 1, "result": {"tools": [{"name": "add", "description": "Add two numbers", "inputSchema": {"type": "object", "properties": {"a": {"type": "number"}, "b": {"type": "number"}}, "required": ["a", "b"]}}]}}
{"jsonrpc": "2.0", "id": 2, "result": {"content": [{"type": "text", "text": "5"}], "isError": false}}
{"jsonrpc": "2.0", "id": 3, "result": {"content": [{"type": "text", "text": "missing argument 'b'"}], "isError": true}}
{"jsonrpc": "2.0", "id": 4, "error": {"code": -32602, "message": "unknown tool"}}
{"jsonrpc": "2.0", "id": 5, "error": {"code": -32601, "message": "method not found"}}
```

- `tools/list` returns descriptions with `inputSchema` (JSON Schema).
- `tools/call` returns `content` (a list of blocks) and `isError`.
- A tool execution error is a result with `isError: true`; a protocol error (an unknown method, wrong parameters) is the `error` field.

## The client side

The client requests the tool list and converts it into the model API's format; a model call is turned back into `tools/call`:

```python
import json

def make_request(rid, method, params=None):
    msg = {"jsonrpc": "2.0", "id": rid, "method": method}
    if params is not None:
        msg["params"] = params
    return msg

def tool_to_llm_format(mcp_tool):
    # an MCP client adapts server tool definitions to the model API's tool format
    return {"name": mcp_tool["name"], "description": mcp_tool["description"],
            "parameters": mcp_tool["inputSchema"]}

print(json.dumps(make_request(7, "tools/call", {"name": "add", "arguments": {"a": 1, "b": 2}})))
print(tool_to_llm_format({"name": "add", "description": "Add two numbers",
                          "inputSchema": {"type": "object"}}))
```

```text
{"jsonrpc": "2.0", "id": 7, "method": "tools/call", "params": {"name": "add", "arguments": {"a": 1, "b": 2}}}
{'name': 'add', 'description': 'Add two numbers', 'parameters': {'type': 'object'}}
```

## Common beginner mistakes

- ❌ Confusing a protocol error with a tool error → ✅ different channels.
- ❌ Connecting a third-party server unchecked → ✅ check trust.
- ❌ Treating MCP as a replacement for tool use → ✅ it is a way to supply tools.

## An analogy: a USB socket

Before USB every device had its own connector and each computer had to be adapted to a device. MCP is the same common connector: an orders server implements the protocol once and can be connected to any host that understands MCP. The host is the computer, the client is the port, the server is the device. As with USB the convenience has a price: an unknown device can be plugged into a port so only trusted servers should be connected.

```mermaid
sequenceDiagram
    participant H as Host (client part)
    participant S as MCP server
    H->>S: initialize (protocolVersion, clientInfo)
    S-->>H: result (capabilities, serverInfo)
    H-)S: notifications/initialized
    H->>S: tools/list
    S-->>H: tools with inputSchema
    H->>S: tools/call
    S-->>H: content + isError
```

## A scenario: an orders server and a client

The script assembles both a server and a client in one process. `handle` is the server: it takes one request and returns a response (for a notification without `id` there is no response). `Client` numbers requests and exchanges JSON strings with the server through the function `transport`; in real MCP a stdio or HTTP channel stands in its place. `to_llm_tool` shows how a host turns a server description into a model tool format. This is a model of the protocol for explanation and not real SDKs and servers: method names and fields must be checked against the [specification](https://modelcontextprotocol.io/specification). The script `mcp.py` uses only the standard library (Python 3.13):

```python
import json

ORDERS = {"A-100": "shipped", "A-101": "new"}

TOOLS = [{"name": "get_order_status", "description": "Status of an order by id",
          "inputSchema": {"type": "object", "properties": {"order_id": {"type": "string"}},
                          "required": ["order_id"]}}]

def reply(rid, **body):
    return {"jsonrpc": "2.0", "id": rid, **body}

def handle(req):
    """A tiny MCP-style server: one request in, one response out (None for notifications)."""
    method, rid = req.get("method"), req.get("id")
    if rid is None:                       # a notification: no id, no response
        return None
    if method == "initialize":
        return reply(rid, result={"protocolVersion": req["params"]["protocolVersion"],
                                  "capabilities": {"tools": {}},
                                  "serverInfo": {"name": "orders-demo", "version": "0.1"}})
    if method == "tools/list":
        return reply(rid, result={"tools": TOOLS})
    if method == "tools/call":
        p = req["params"]
        if p["name"] != "get_order_status":
            return reply(rid, error={"code": -32602, "message": f"unknown tool: {p['name']}"})
        oid = p.get("arguments", {}).get("order_id")
        if oid not in ORDERS:             # a tool failure is a result with isError, not a protocol error
            return reply(rid, result={"content": [{"type": "text", "text": f"no order {oid}"}], "isError": True})
        return reply(rid, result={"content": [{"type": "text", "text": ORDERS[oid]}], "isError": False})
    return reply(rid, error={"code": -32601, "message": "method not found"})

class Client:
    """Talks to a server through a transport: here, JSON text lines to the handler."""
    def __init__(self, transport):
        self.transport, self.next_id = transport, 0
    def request(self, method, params=None):
        self.next_id += 1
        msg = {"jsonrpc": "2.0", "id": self.next_id, "method": method}
        if params is not None:
            msg["params"] = params
        return json.loads(self.transport(json.dumps(msg)))
    def notify(self, method):
        self.transport(json.dumps({"jsonrpc": "2.0", "method": method}))

def transport(line):
    out = handle(json.loads(line))
    return json.dumps(out) if out is not None else ""

def to_llm_tool(t):
    # the host adapts server tool definitions to the model API's own format
    return {"name": t["name"], "description": t["description"], "parameters": t["inputSchema"]}

c = Client(transport)
init = c.request("initialize", {"protocolVersion": "2025-06-18", "capabilities": {},
                                "clientInfo": {"name": "demo-host", "version": "0.1"}})
print("server:", init["result"]["serverInfo"], "| capabilities:", list(init["result"]["capabilities"]))
c.notify("notifications/initialized")
tools = c.request("tools/list")["result"]["tools"]
print("for the model:", [to_llm_tool(t)["name"] for t in tools])

for args in [{"order_id": "A-100"}, {"order_id": "A-999"}]:
    r = c.request("tools/call", {"name": "get_order_status", "arguments": args})
    print("call", args, "->", r["result"]["content"][0]["text"], "| isError:", r["result"]["isError"])
print("unknown tool ->", c.request("tools/call", {"name": "drop_table", "arguments": {}})["error"])
print("unknown method ->", c.request("resources/list")["error"])
```

```text
server: {'name': 'orders-demo', 'version': '0.1'} | capabilities: ['tools']
for the model: ['get_order_status']
call {'order_id': 'A-100'} -> shipped | isError: False
call {'order_id': 'A-999'} -> no order A-999 | isError: True
unknown tool -> {'code': -32602, 'message': 'unknown tool: drop_table'}
unknown method -> {'code': -32601, 'message': 'method not found'}
```

### Walkthrough

- The first output line is the handshake. The client sent `initialize` with its protocol version and information about itself, the server answered with its information and a list of capabilities (`tools`). Then the client sent the notification `notifications/initialized`: it has no `id` so there is no response (`transport` returned an empty string). Only after that does the work begin.
- `tools/list` returned the tool description with `inputSchema` and `to_llm_tool` moved it into the model format (`parameters`). This is how a host learns about a server's abilities without its own code for each tool — that is the point of the protocol.
- The call for `A-100` gave `shipped` and `isError: False`. For the nonexistent `A-999` the result is also an ordinary response but with `isError: True` and the text "no order A-999": a tool error is content that the model must see in order to correct itself (as in [module 05](../05-tool-use/basics.en.md)).
- An unknown tool and an unknown method are protocol errors: the response has no `result` but has an `error` field with a code (`-32602`, `-32601`, standard JSON-RPC codes). These errors concern the client and not the model: the host handles them itself. The two channels must not be mixed: otherwise a model gets technical messages and the program will not notice a real failure.
- Requests are numbered: a response carries the same `id` as the request so a client can keep several requests in flight. Besides tools a server can provide resources (data for the context) and prompt templates; in the example the server declared only `tools`.

## When to use what

| Way | Suits | Does not suit |
|---|---|---|
| an MCP server | one set of tools for different hosts and models | a single application and one or two tools |
| functions right in the application ([module 05](../05-tool-use/basics.en.md)) | simplicity, full control | tools are needed in several applications |
| a plain REST API | a service already exists for people and programs | a model must discover and describe tools itself |
| a plugin of a specific host | deep integration in one application | portability |

Comparison: MCP relates to tool use as a driver to a device: by itself it can do nothing but it spares each host from writing a separate integration. Everything connected through it gets the rights of your host so an external server is trusted code and its tool descriptions are a potential channel of command injection ([module 16](../16-security/basics.en.md)).

## Try it yourself

1. Call `get_order_status` without arguments. What is the response and in which field?
2. Pass the notification `notifications/initialized` straight to `transport`. What is returned?
3. What `id` does the second request of a new client have?

<details>
<summary>Answers</summary>

1. The response is in `result` with `isError: True` and the text `no order None`: a missing argument is a tool error and not a protocol error. A model can be expected to correct itself only if the text is clear: arguments should be checked and meaningful messages written.
2. An empty string: a notification has no `id` and the server does not respond.
3. `2`: numbering starts at one and grows with each request; notifications take no numbers.

</details>

## Summary

- MCP is a common protocol between a host (an application with a model) and servers of tools, data and templates.
- The exchange is JSON-RPC messages; it starts with the `initialize` handshake.
- Tool descriptions come from a server and the host translates them into a model's format.
- A protocol error (`error`) and a tool error (`isError`) are different channels.
- An external server is trusted code: it is connected deliberately.

**Next:** the agent and tools now work but how to know that the answers are good and that the next prompt change did not worsen them? That is the job of evaluation — in the module [Evals](../10-evals/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Agents](../08-agents/overview.en.md)

## Sources

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [JSON-RPC 2.0 Specification](https://www.jsonrpc.org/specification)
