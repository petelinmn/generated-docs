---
title: "Deployment and production: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 17-production
part: 3
tags: [claude, deployment, production, retries, bedrock, vertex-ai, foundry]
versions: "Claude 5.5 family; anthropic 2.14.0; Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Deployment and production: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md), [14 · Batch, evals and reliability](../14-evals/overview.en.md)

## What this module is about

A model that answers well in a notebook is not yet ready to work with users: a platform to run it on must be chosen, retries and timeouts configured and readiness checked. Claude is available through the Anthropic API and through the clouds of AWS, Google Cloud and Microsoft Foundry with different clients and model identifiers. The module gives an overview of platforms, one code path for several platforms, client settings and a list of checks before launch; the through scenario in Python models the choice of a client and retries. It builds on the whole track: the client and errors ([module 02](../02-messages-api/basics.en.md)), keys and rights ([module 16](../16-security/basics.en.md)), the request log ([module 15](../15-observability/basics.en.md)) and evals ([module 14](../14-evals/basics.en.md)).

By the end of the module the reader can:

- choose a platform by contract, data and required features;
- write one code path for several platforms;
- name the client settings: retries, timeout, streaming;
- go through the checklist before launch.

## How this was checked

The `anthropic` 2.14.0 clients for the platforms in the table below (except `AnthropicGoogleCloud`) ran against a local server with fake keys: URLs, paths, request bodies, retries and errors were checked. Claude Code 2.1.332 ran in Foundry, Bedrock (mantle) and Claude Platform on AWS modes against a local stand-in. **No request reached a real cloud or API**: model availability, prices, quotas and regions come from the documentation as of 25 November 2026.

## Where Claude can run

| Platform | Operated by | Python client | Model ID |
|---|---|---|---|
| Claude API | Anthropic | `Anthropic` | `claude-opus-5-5` |
| Claude Platform on AWS | Anthropic, billed through AWS | `AnthropicAWS` | `claude-opus-5-5` |
| Claude in Amazon Bedrock | AWS | `AnthropicBedrockMantle` | `anthropic.claude-opus-5-5` |
| Google Cloud (Google managed, Vertex AI) | Google | `AnthropicVertex` | `claude-opus-5-5` |
| Google Cloud (Anthropic managed) | Anthropic | `AnthropicGoogleCloud` | `claude-opus-5-5` |
| Microsoft Foundry | Anthropic, on Azure or its own infrastructure | `AnthropicFoundry` | your deployment name |

Contracts and infrastructure usually decide: where billing and IAM already exist, where data must be processed, which features you need.

## One code path, several platforms

```python
# platforms.py
import os

import anthropic

MODEL = "claude-opus-5-5"


def make_client(platform=None, **options):
    """Return (client, model_id). Credentials and regions come from the environment."""
    platform = platform or os.environ.get("CLAUDE_PLATFORM", "anthropic")
    if platform == "anthropic":
        return anthropic.Anthropic(**options), MODEL
    if platform == "aws":                       # Claude Platform on AWS
        return anthropic.AnthropicAWS(**options), MODEL
    if platform == "bedrock":                   # Claude in Amazon Bedrock
        return anthropic.AnthropicBedrockMantle(**options), f"anthropic.{MODEL}"
    if platform == "vertex":                    # Claude on Google Cloud
        return anthropic.AnthropicVertex(**options), MODEL
    if platform == "foundry":                   # the request names your deployment
        return anthropic.AnthropicFoundry(**options), os.environ.get("CLAUDE_DEPLOYMENT", MODEL)
    raise ValueError(f"unknown platform: {platform}")
```

SDK extras: `pip install "anthropic[bedrock,vertex,aws]"`. Environment variables the clients picked up in the check:

| Client | Variables |
|---|---|
| `AnthropicAWS` | `AWS_REGION`, `ANTHROPIC_AWS_WORKSPACE_ID`, `ANTHROPIC_AWS_API_KEY` or ordinary AWS credentials |
| `AnthropicBedrockMantle` | `AWS_REGION`, `AWS_BEARER_TOKEN_BEDROCK` or AWS credentials |
| `AnthropicVertex` | `CLOUD_ML_REGION`, `ANTHROPIC_VERTEX_PROJECT_ID`, Google credentials |
| `AnthropicFoundry` | `ANTHROPIC_FOUNDRY_API_KEY`, `ANTHROPIC_FOUNDRY_RESOURCE` |

The AWS and Bedrock clients have no default region: without one the constructor raises `AnthropicError`.

## Client settings for production

| Setting | Default | What to do |
|---|---|---|
| `max_retries` | 2 (three attempts) | align with your queue's retries |
| `timeout` | 600 s read, 5 s connect | set from the caller's SLA |
| streaming | off | use for long replies |
| model ID | — | in configuration, not code |

The SDK itself rejects a non-streaming request with `max_tokens=128000` (`ValueError`) without sending it. Keep each reply's `request-id` (`response._request_id`) for support; on Foundry add `apim-request-id`.

## Before you ship

- Least-privilege keys and roles ([16 · Security](../16-security/basics.en.md)).
- Handling for errors, refusals and `max_tokens` ([14](../14-evals/advanced.en.md)).
- Usage and latency logging, a spend limit ([15](../15-observability/basics.en.md)).
- An eval that passes on the **platform and model** you ship.

## An analogy: one car, several filling stations

There is one car and several filling stations: each has its own hose, payment cards and fuel name. The driver chooses where they already have a card and which is convenient on the way. The same with platforms: the model is the same, the clients and model identifiers differ so the differences are collected in one place — the function that creates a client.

```mermaid
flowchart TD
  CFG[configuration: CLAUDE_PLATFORM, region, deployment] --> F[make_client]
  F --> A[Anthropic]
  F --> B[AnthropicAWS / BedrockMantle]
  F --> V[AnthropicVertex]
  F --> Z[AnthropicFoundry]
  A --> APP[application code: same calls]
  B --> APP
  V --> APP
  Z --> APP
```

## A scenario: choosing a client and retries

`PLATFORMS` maps a platform to a client name and the rule for building the model identifier by the table of the module; the real SDK classes are replaced by their names so the scenario works without the package, keys and network (the code with the real classes is in the module). `aws` and `bedrock` need a region: without it the constructor of a real client raises an error and the scenario reproduces this rule from the module. `call_with_retries` shows that `max_retries=2` gives three attempts. Google Cloud managed by Anthropic (`AnthropicGoogleCloud`) is not included in the scenario. The script `platforms.py` uses only the standard library (Python 3.13):

```python
"""Platform choice and retry settings, modelled with the table from the module (no SDK, no network)."""
import os

MODEL = "claude-opus-5-5"

# platform -> (client class name, model id builder)
PLATFORMS = {
    "anthropic": ("Anthropic", lambda m, env: m),
    "aws": ("AnthropicAWS", lambda m, env: m),
    "bedrock": ("AnthropicBedrockMantle", lambda m, env: f"anthropic.{m}"),
    "vertex": ("AnthropicVertex", lambda m, env: m),
    "foundry": ("AnthropicFoundry", lambda m, env: env.get("CLAUDE_DEPLOYMENT", m)),
}
NEEDS_REGION = {"aws", "bedrock"}      # no default region: the constructor raises AnthropicError

def make_client(platform=None, env=None):
    env = os.environ if env is None else env
    platform = platform or env.get("CLAUDE_PLATFORM", "anthropic")
    if platform not in PLATFORMS:
        raise ValueError(f"unknown platform: {platform}")
    if platform in NEEDS_REGION and "AWS_REGION" not in env:
        raise RuntimeError(f"{platform}: AWS_REGION is not set")
    cls, build = PLATFORMS[platform]
    return cls, build(MODEL, env)

def call_with_retries(fn, max_retries=2):
    """max_retries=2 means three attempts in total."""
    attempts = 0
    while True:
        attempts += 1
        try:
            return fn(), attempts
        except ConnectionError:
            if attempts > max_retries:
                raise

def flaky_factory(failures):
    state = {"left": failures}
    def fn():
        if state["left"] > 0:
            state["left"] -= 1
            raise ConnectionError("temporary")
        return "ok"
    return fn

for p in PLATFORMS:
    env = {"AWS_REGION": "us-east-1", "CLAUDE_DEPLOYMENT": "my-opus"}
    print(f"{p:10}", make_client(p, env))
for env in ({}, {"CLAUDE_PLATFORM": "vertex"}):
    try:
        print(make_client(env=env))
    except RuntimeError as e:
        print("error:", e)
try:
    make_client("bedrock", {})
except RuntimeError as e:
    print("error:", e)
print(call_with_retries(flaky_factory(2)))
try:
    call_with_retries(flaky_factory(3))
except ConnectionError:
    print("gave up after 3 attempts")
```

```text
anthropic  ('Anthropic', 'claude-opus-5-5')
aws        ('AnthropicAWS', 'claude-opus-5-5')
bedrock    ('AnthropicBedrockMantle', 'anthropic.claude-opus-5-5')
vertex     ('AnthropicVertex', 'claude-opus-5-5')
foundry    ('AnthropicFoundry', 'my-opus')
('Anthropic', 'claude-opus-5-5')
('AnthropicVertex', 'claude-opus-5-5')
error: bedrock: AWS_REGION is not set
('ok', 3)
gave up after 3 attempts
```

### Walkthrough

- Bedrock adds the prefix `anthropic.` to the identifier, Foundry takes the name of your deployment (`my-opus`) and the other platforms use `claude-opus-5-5`. The rest of the application code does not depend on the platform.
- Without `CLAUDE_PLATFORM` `Anthropic` is chosen, with the value `vertex` `AnthropicVertex`; `bedrock` without a region is refused with a clear error before any request. The retry function succeeds on the third attempt (`('ok', 3)`) and with three failures in a row gives up: two retries and that is all.

## When to use what

| Platform | Suits | Does not suit, better |
|---|---|---|
| Claude API | all new features at once, simple start | if billing and access are already in a cloud |
| Amazon Bedrock or Claude Platform on AWS | AWS billing and IAM | the full set of API features is needed: check availability |
| Google Cloud | Vertex AI and Google billing | the same: check the feature set |
| Microsoft Foundry | Azure contracts | the same: check the feature set |

Comparison: hosting the application in Kubernetes ([Kubernetes](../../../kubernetes/overview.en.md)) and choosing a cloud for the model are independent decisions. For the application itself [CI/CD](../../../cicd/overview.en.md) and [observability](../15-observability/basics.en.md) are useful.

## Try it yourself

1. What does `make_client("foundry", {})` return?
2. Call `call_with_retries(flaky_factory(2), max_retries=0)`. What happens?
3. Why are the platform and deployment taken from environment variables and not from code?

<details>
<summary>Answers</summary>

1. `('AnthropicFoundry', 'claude-opus-5-5')`: there is no `CLAUDE_DEPLOYMENT` so the default is used. In a real Foundry the request names your deployment so the variable is set.
2. The first `ConnectionError` is raised outward: there are no retries and one attempt.
3. The model identifier and platform change without editing and rebuilding code and secrets do not get into git.

</details>

## Summary

- Claude is available through the Anthropic API and the clouds of AWS, Google Cloud and Foundry; the choice is made by contracts, data and features.
- Differences of clients and identifiers are collected in one function creating a client.
- Retries (two by default), timeout, streaming and the model identifier are configured explicitly.
- Before launch: least privilege, error handling, a log and a spend limit, an eval on the platform and model that go to production.

**Next:** the basics of the track are complete; next are the [advanced level](advanced.en.md) of this module and the quizzes of the modules.

## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Security](../16-security/basics.en.md)

## Sources

- [Claude in Amazon Bedrock](https://platform.claude.com/docs/en/build-with-claude/claude-in-amazon-bedrock)
- [Claude Platform on AWS](https://platform.claude.com/docs/en/build-with-claude/claude-platform-on-aws)
- [Claude on Google Cloud](https://platform.claude.com/docs/en/build-with-claude/claude-on-vertex-ai)
- [Claude in Microsoft Foundry](https://platform.claude.com/docs/en/build-with-claude/claude-in-microsoft-foundry)
