---
title: "Agent frameworks: advanced"
lang: en
track: llm
kind: library
doc: advanced
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Agent frameworks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The mechanisms that justify a framework, built by hand.

## Pause and resume

```python
import json
from pathlib import Path
from stub import TOOLS, model

NEEDS_APPROVAL = {"multiply"}


def advance(path, approved=False):
    """One run: continue from the saved state until the answer or a pause."""
    state = json.loads(path.read_text()) if path.exists() else {"messages": [{"role": "user", "content": "3 pens?"}]}
    for _ in range(10):
        reply = state.pop("pending", None) or model(state["messages"])
        if "answer" in reply:
            return reply["answer"]
        if reply["tool"] in NEEDS_APPROVAL and not approved:
            state["pending"] = reply
            path.write_text(json.dumps(state))
            return f"paused: approve {reply['tool']}{reply['args']}"
        approved = False
        result = TOOLS[reply["tool"]](**reply["args"])
        state["messages"].append({"role": "tool", "name": reply["tool"], "content": result})
        path.write_text(json.dumps(state))


path = Path("state.json")
print(advance(path))
print(advance(path, approved=True))     # could be another process, hours later
```

```text
paused: approve multiply{'a': 2, 'b': 3}
3 pens cost 6
```

State in a file lets the run stop before a dangerous action and continue later. Frameworks do this with a database and state versions.

## A graph instead of free choice

```python
def classify(state):
    state["kind"] = "refund" if "money" in state["text"] else "other"
    return "refund" if state["kind"] == "refund" else "fallback"


def refund(state):
    state["answer"] = "Refund request created."
    return None


def fallback(state):
    state["answer"] = "A person will reply."
    return None


NODES = {"classify": classify, "refund": refund, "fallback": fallback}


def run(text):
    state, node, trace = {"text": text}, "classify", []
    while node:
        trace.append(node)
        node = NODES[node](state)
    return trace, state["answer"]


print(run("I want my money back"))
print(run("hello"))
```

```text
(['classify', 'refund'], 'Refund request created.')
(['classify', 'fallback'], 'A person will reply.')
```

Transitions are fixed in code: the model (here a rule) decides only inside a node. Such a path is easy to test.

## Several agents

```python
def billing(task):
    return f"billing agent handles: {task}"


def support(task):
    return f"support agent handles: {task}"


def route(task):          # a real router would ask a model for the agent name
    agent = billing if "invoice" in task else support
    return agent(task)


print(route("invoice is wrong"))
print(route("app crashes"))
```

```text
billing agent handles: invoice is wrong
support agent handles: app crashes
```

Patterns: a router, an orchestrator with workers, a chain, a handoff. Every agent adds model calls and points of failure.

## Related materials

- [Expert theory](expert.en.md)
- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [An agent with tools](../../recipes/agent-with-tools/overview.en.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.en.md)

## Sources

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview)
- [Pydantic AI](https://ai.pydantic.dev/)
- [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)
- [Claude Agent SDK](https://platform.claude.com/docs/en/agent-sdk/overview)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)
