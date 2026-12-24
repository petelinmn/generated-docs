---
title: "MCP and connectors: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 08-mcp
part: 2
tags: [claude, mcp, mcp-connector, tool-use, claude-code]
versions: "MCP specification 2026-07-28; Python SDK mcp 2.3.0; anthropic 2.14.0; anthropic-beta mcp-client-2025-11-20"
status: draft
updated: 2026-12-24
---

# MCP and connectors: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Tool use](../07-tool-use/overview.en.md)

## What this module is about

A tool from [module 07](../07-tool-use/basics.en.md) lives inside one application: another client has to describe it again. The Model Context Protocol (MCP) moves tools into a separate server with a standard protocol and one server serves Claude Code, an IDE and your own code. The module explains the roles of a host, a client and a server, three kinds of server capabilities (tools, resources, prompt templates) and how a tool schema is obtained from type hints and a docstring; the through scenario in Python reproduces this idea with a small server without network dependencies. It builds on [module 07](../07-tool-use/basics.en.md): the name, description and input schema of a tool, `is_error`; the general picture of the protocol is in the [LLM](../../../llm/modules/09-mcp/basics.en.md) track.

By the end of the module the reader can:

- tell a host, a client and a server apart;
- name three kinds of server capabilities and who decides to use them;
- explain why type hints and a docstring are an interface for the model;
- return a tool error so that the model can use it.

## How the code was checked

The MCP server and client ran for real: the Python `mcp` 2.3.0 package over stdio and Streamable HTTP on a local machine. There is no API key: the Claude part ran against a local Messages API stand-in, so request shapes were checked, not model decisions.

## Why MCP

A [tool use](../07-tool-use/overview.en.md) tool lives inside your application. The **Model Context Protocol (MCP)** moves tools into a separate server speaking a standard protocol, so one server serves many applications: Claude Code, IDEs, your own code.

| Party | Role |
|---|---|
| host | the application with the model |
| client | the application's connection to one server |
| server | offers capabilities |

| What a server offers | What it is | Who decides to use it |
|---|---|---|
| tools | actions | the model |
| resources | data addressed by URI | the application |
| prompts | message templates | the user |

## A server

```bash
pip install "mcp==2.3.0"
```

```python
# server.py
from mcp.server.mcpserver import MCPServer
from mcp.server.mcpserver.exceptions import ToolError

mcp = MCPServer("shop", instructions="Look up orders of a demo shop.")
ORDERS = {"A-1": "shipped", "A-2": "pending"}


@mcp.tool()
def order_status(order_id: str) -> str:
    """Return the status of an order by its id, for example A-1."""
    if order_id not in ORDERS:
        raise ToolError(f"unknown order {order_id}; ids look like A-1")
    return ORDERS[order_id]


@mcp.resource("shop://orders/{order_id}")
def order_resource(order_id: str) -> str:
    """One order as text."""
    return f"{order_id}: {ORDERS.get(order_id, 'unknown')}"


@mcp.prompt()
def support_reply(order_id: str) -> str:
    """Draft a reply about an order."""
    return f"Write a short reply about order {order_id}."


if __name__ == "__main__":
    mcp.run()  # stdio by default
```

Type hints and the docstring become the tool's schema and description: that is what the model sees.

## A client

```python
# client.py
import asyncio
import sys

from mcp import Client, StdioServerParameters


async def main():
    params = StdioServerParameters(command=sys.executable, args=["server.py"])
    async with Client(params) as client:
        print(client.protocol_version, client.server_info.name)
        tools = (await client.list_tools()).tools
        print([t.name for t in tools])
        for order_id in ("A-1", "Z"):
            r = await client.call_tool("order_status", {"order_id": order_id})
            print(r.is_error, r.content[0].text)
        print((await client.read_resource("shop://orders/A-2")).contents[0].text)
        print((await client.get_prompt("support_reply", {"order_id": "A-1"})).messages[0].content.text)


asyncio.run(main())
```

```text
2026-07-28 shop
['order_status']
False shipped
True Error executing tool order_status: unknown order Z; ids look like A-1
A-2: pending
Write a short reply about order A-1.
```

A tool failure arrives as an ordinary result with `isError`, so the model can read it and recover.

## Transports

| Transport | How they connect | When |
|---|---|---|
| stdio | the client starts the server as a process; messages go over stdin/stdout | local tools |
| Streamable HTTP | HTTP requests to one endpoint | a shared remote server |

The older HTTP+SSE transport is deprecated.

## Common beginner mistakes

- `print` to stdout in a stdio server: stdout is for the protocol only. Write to stderr.
- Vague docstrings: the model cannot tell when to call.
- Connecting a stranger's server blindly: it receives arguments and returns text the model reads.

## An analogy: a universal socket

Before a standard each appliance had its own plug and adapter. A standard socket allows connecting any device without redesign: an appliance (a client) once gets one plug and a workshop (a server) makes one type of socket for all. So it is with MCP: one server for Claude Code, an IDE and your code.

```mermaid
flowchart LR
  H[host: app with the model] --> C1[client 1]
  H --> C2[client 2]
  C1 --> S1[server: shop]
  C2 --> S2[server: files]
  S1 --> T[tools: model decides]
  S1 --> R[resources: app decides]
  S1 --> P[prompts: user decides]
```

## A scenario: a small server with three kinds of capabilities

`MiniServer` is a simplified model of an MCP server: the decorator `tool` builds the description and the input schema from a docstring and type hints, `resource` registers data by an address and `prompt` a message template. The error `ToolError` turns into a result with `is_error`. This is not an implementation of the protocol (no JSON-RPC and no transport) but a model of the idea; a real server on the package `mcp` is shown above in the module. The script `mini_mcp.py` uses only the standard library (Python 3.13):

```python
import inspect

PY_TO_JSON = {str: "string", int: "integer", float: "number", bool: "boolean"}

class ToolError(Exception):
    """An error the model should see (it becomes is_error=True)."""

class MiniServer:
    """A tiny model of an MCP server: tools (model decides), resources (app decides), prompts (user decides)."""
    def __init__(self, name):
        self.name, self.tools, self.resources, self.prompts = name, {}, {}, {}

    def tool(self, fn):
        sig = inspect.signature(fn)
        props = {p: {"type": PY_TO_JSON[prm.annotation]} for p, prm in sig.parameters.items()}
        self.tools[fn.__name__] = {"fn": fn, "description": inspect.getdoc(fn),
                                   "input_schema": {"type": "object", "properties": props, "required": list(props)}}
        return fn

    def resource(self, uri_prefix):
        def deco(fn): self.resources[uri_prefix] = fn; return fn
        return deco

    def prompt(self, fn):
        self.prompts[fn.__name__] = fn; return fn

    def list_tools(self):
        return [{"name": n, "description": t["description"], "input_schema": t["input_schema"]} for n, t in self.tools.items()]

    def call_tool(self, name, args):
        try:
            return {"is_error": False, "text": self.tools[name]["fn"](**args)}
        except ToolError as e:
            return {"is_error": True, "text": str(e)}

    def read_resource(self, uri):
        for prefix, fn in self.resources.items():
            if uri.startswith(prefix):
                return fn(uri[len(prefix):])
        raise KeyError(uri)

mcp = MiniServer("shop")
ORDERS = {"A-1": "shipped", "A-2": "pending"}

@mcp.tool
def order_status(order_id: str) -> str:
    """Return the status of an order by its id, for example A-1."""
    if order_id not in ORDERS:
        raise ToolError(f"unknown order {order_id}; ids look like A-1")
    return ORDERS[order_id]

@mcp.resource("shop://orders/")
def order_resource(order_id):
    return f"{order_id}: {ORDERS.get(order_id, 'unknown')}"

@mcp.prompt
def support_reply(order_id: str) -> str:
    return f"Write a short reply about order {order_id}."

print("tools:", mcp.list_tools())
for oid in ("A-1", "Z"):
    print("call", oid, "->", mcp.call_tool("order_status", {"order_id": oid}))
print("resource:", mcp.read_resource("shop://orders/A-2"))
print("prompt:", mcp.prompts["support_reply"]("A-1"))
```

```text
tools: [{'name': 'order_status', 'description': 'Return the status of an order by its id, for example A-1.', 'input_schema': {'type': 'object', 'properties': {'order_id': {'type': 'string'}}, 'required': ['order_id']}}]
call A-1 -> {'is_error': False, 'text': 'shipped'}
call Z -> {'is_error': True, 'text': 'unknown order Z; ids look like A-1'}
resource: A-2: pending
prompt: Write a short reply about order A-1.
```

### Walkthrough

- The schema: the function `order_status(order_id: str)` turned into a tool with a description from the docstring and the schema `{"order_id": {"type": "string"}}` where the field is required. This is exactly what the model sees so names, type hints and a docstring are written for it and not only for a developer.
- A call and an error: for `A-1` the result `shipped` was obtained and for `Z` — `is_error: True` with the message `unknown order Z; ids look like A-1` which hints at the format. The exception did not go outside and the model can repeat the call with a corrected argument.
- A resource and a prompt: the resource `shop://orders/A-2` gives data by an address (it is read by the application and not the model) and the prompt `support_reply` is a prepared message template chosen by the user. The three kinds of capabilities differ in who decides to use them.

## When to use what

| Decision | Suits | Does not suit, better |
|---|---|---|
| an MCP server | one set of tools for many clients | one tool inside one application: ordinary tool use |
| a tool | an action chosen by the model | static data: a resource |
| a resource | data by a URI for the application | an action with a side effect: a tool |
| a prompt | a typical template for the user | a dynamic decision of the model: a tool |

Comparison: function calls of models of different providers are described differently and MCP gives a common format for all. The price is an additional process or service and questions of trust: a foreign MCP server executes code with your rights ([security, module 16](../16-security/basics.en.md)).

## Try it yourself

1. Remove the docstring of `order_status`. What happens to the tool description?
2. Add a parameter `limit: int`. How does the schema change?
3. Why can a resource not be replaced by a tool without losses?

<details>
<summary>Answers</summary>

1. The description becomes `None`: the model will get a tool without an explanation of when to use it and will choose worse.
2. `limit` with the type `integer` will appear in `properties` and in this model it will become required; in real servers optional parameters are set by a default value.
3. A tool is chosen by the model and a resource is read by the application: if the data is always needed (for example a reference in context) it need not be made a call and cost a loop step.

</details>

## Summary

- MCP moves tools into a separate server with a standard protocol; a host uses clients to connect to servers.
- A server offers tools (the model decides), resources (the application decides) and prompts (the user decides).
- A tool schema is built from type hints and a docstring: this is an interface for the model.
- A foreign server is foreign code with your rights: it is connected deliberately.

**Next:** a server can also be connected to Claude Code; how the development agent itself works is in the module [Claude Code](../09-claude-code/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [07 · Tool use](../07-tool-use/basics.en.md)

## Sources

- [Architecture overview](https://modelcontextprotocol.io/docs/learn/architecture)
- [stdio transport](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports/stdio)
- [Tools](https://modelcontextprotocol.io/specification/2026-07-28/server/tools)
