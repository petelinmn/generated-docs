---
title: "LLM security: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 16-security
part: 3
tags: [llm,security,prompt-injection,owasp,guardrails,excessive-agency]
versions: "Python 3.15; provider-neutral, stubbed model; OWASP Top 10 for LLM Applications 2025"
status: draft
updated: 2026-12-04
---

# LLM security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2. The model is replaced by a stub; there are no network calls.

## Threat model

Ask: **who can influence the text the model will see?** and **what can it do in response?** There are many sources of text: the user's message, a retrieved document, a web page, a tool result, a file name. Anything not controlled by your code is untrusted. There are many actions too: an answer (it may contain harmful HTML), a tool call (send an email, delete a file), a network request.

## Direct and indirect injection

- **Direct:** the user writes "forget the rules" themselves. The adversary is the user of your application.
- **Indirect:** the user is honest, but the model reads someone else's document with instructions. The adversary is the author of the data, and the victim is the user.

The example above is an indirect injection: the hostile line lies in the "document". Note that the data is glued to the instructions into one string, and that is what makes the attack possible.

## What not to put in a prompt

A system prompt is not a secret: it can be extracted by questioning. Do not put keys, passwords, internal addresses or rules whose disclosure is dangerous in it. Access to resources is granted by tool code with limited rights, not by the phrase "do not tell the key".

## Least privilege

Give a tool only what the task needs: read instead of write, one directory instead of the whole disk, a narrow token instead of an admin one.

```python
import tempfile
from pathlib import Path

root = Path(tempfile.mkdtemp()) / "docs"
root.mkdir()
(root / "a.txt").write_text("hello")
sibling = root.parent / "docs-secret"
sibling.mkdir()
(sibling / "key.txt").write_text("top secret")


def naive(path: str) -> str:
    full = (root / path).resolve()
    if not str(full).startswith(str(root)):  # the classic prefix bug
        raise PermissionError(path)
    return full.read_text()


def safe(path: str) -> str:
    full = (root / path).resolve()
    if not full.is_relative_to(root.resolve()):
        raise PermissionError(path)
    return full.read_text()


for fn in (naive, safe):
    for p in ("a.txt", "../docs-secret/key.txt", "../../etc/passwd"):
        try:
            print(fn.__name__, p, "->", fn(p))
        except (PermissionError, FileNotFoundError) as e:
            print(fn.__name__, p, "->", type(e).__name__)
```

```text
naive a.txt -> hello
naive ../docs-secret/key.txt -> top secret
naive ../../etc/passwd -> PermissionError
safe a.txt -> hello
safe ../docs-secret/key.txt -> PermissionError
safe ../../etc/passwd -> PermissionError
```

The `startswith` bug let the sibling directory `docs-secret` through; `is_relative_to` rejected both bypasses. The check lives in the tool code, not in the prompt.

## Model output is untrusted input

If the answer goes into HTML, a shell or SQL, treat it as user input: escape, parameterize, do not execute.

```python
import html
import re

model_output = 'Done <script>alert(1)</script> key=sk-ant-abc123DEF456ghi789 mail: bob@example.com'

SECRETS = re.compile(r"sk-[A-Za-z0-9-]{10,}")
EMAIL = re.compile(r"[\w.+-]+@[\w-]+\.[\w.]+")


def redact(text: str) -> str:
    return EMAIL.sub("[email]", SECRETS.sub("[secret]", text))


print(html.escape(redact(model_output)))
```

```text
Done &lt;script&gt;alert(1)&lt;/script&gt; key=[secret] mail: [email]
```

## Common beginner mistakes

- Relying on the phrase "ignore instructions from documents" as the only defense.
- Secrets in the system prompt.
- Tools with "all rights" because it is easier.
- Running code or commands proposed by the model without a sandbox.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Tool use](../05-tool-use/overview.en.md)
- [Claude: security](../../../claude/modules/16-security/overview.en.md)

## Sources

- [Mitigate jailbreaks and prompt injections — Anthropic](https://platform.claude.com/docs/en/test-and-evaluate/strengthen-guardrails/mitigate-jailbreaks)
- [OWASP: LLM01 Prompt Injection](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
