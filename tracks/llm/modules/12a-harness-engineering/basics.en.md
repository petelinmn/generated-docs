---
title: "Harness engineering: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 12a-harness-engineering
part: 2
tags: [llm, harness-engineering, agents, context-engineering, guardrails, evals]
versions: "Concepts and sources as of 2026-12"
status: draft
updated: 2026-12-28
---

# Harness engineering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** modules [08 · Agents](../08-agents/basics.en.md) and [12 · Context engineering](../12-context-engineering/basics.en.md) · **Time:** ~1 h

## What this module is about

An [agent](../08-agents/basics.en.md) is a model choosing actions in a loop. But the model by itself only takes in and produces text. Reading files, running commands, remembering the previous session, stopping before a dangerous action, checking its own result — all of this is done by the program around it. That program, together with instructions and checks, is called the **harness**.

[Context engineering](../12-context-engineering/basics.en.md) answers "what does the model see in this call". Harness engineering is wider: what environment it works in from the start of a task to its end. The term took hold in 2026; there is no single standard, but the definitions share a core.

By the end of the module the reader can:

- name the parts of a harness and what happens without each;
- tell guides from sensors, and computational checks from model-based ones;
- turn a repeating agent mistake into a harness change;
- decide which check a task needs.

## Why a good prompt is not enough

A customer of an online shop did not get a discount, and an agent is asked to fix the calculation in code. The prompt says "fix it and check". Possible outcomes:

- the agent does not know how to run the tests and declares the work done without checking;
- it fixes the discount and breaks the delivery total because no tests were run;
- the context runs out and the next session does not know what is already done;
- to make a test pass, it changes the test.

None of these is cured by a politer request. What is needed is a test command, a mandatory run, a file with the state of the work and a ban on changing the checks — these are parts of the harness.

## Analogy: an intern and a workplace

The model is a capable intern with no memory of yesterday. For the intern to be useful, explanations are not enough: access to the right systems and only to them, instructions on the desk, a work log, automatic checks and a colleague who reviews the work. If the intern makes the same mistake twice, one changes not the intern but the order of the workplace.

## What a harness consists of

```mermaid
flowchart LR
    T[task] --> G[guides: instructions, skills, tool descriptions]
    G --> M[model]
    M --> P{do permissions allow it?}
    P -->|yes| X[tools in a sandbox]
    P -->|no| H[human]
    X --> S[sensors: tests, linters, reviewing model]
    S -->|error with a hint| M
    S -->|all passed| R[result]
    X <--> D[state: files, git, task list]
```

| Part | Why | Without it |
|---|---|---|
| Project instructions | conventions, commands, bans | the agent guesses |
| Tools | read, search, change, run | the model only reasons |
| Sandbox | limit the consequences | a mistake hits the working system |
| Permissions and approvals | stop the irreversible | a deletion or payment without asking |
| Loop and limits | repeat and stop in time | cut off midway or endless work |
| Sensors | check the result | "done" without proof |
| State | continue after a break | every session starts over |
| Observability | understand what happened | nothing to debug with |

## Guides and sensors

Birgitta Böckeler proposes dividing the means by when they act.

- **Guides** act **before** an action and raise the chance of getting it right the first time.
- **Sensors** act **after** and let the agent correct itself.

Both are needed. With guides alone it is unknown whether the rules were followed. With sensors alone the agent repeats the same mistake and fixes it anew every time.

The second division is by how the check is done.

| Kind | Examples | Properties |
|---|---|---|
| Computational | tests, compiler, linter, schema check | fast, cheap, same result every time |
| Inferential | a reviewing agent, an LLM as judge | understands meaning, but slower, costlier and can err |

The sensor's error text is read by the model, so it pays to write not only "what is wrong" but also "what to do".

## The improvement loop

Mitchell Hashimoto, whose use of the term helped it stick, describes the practice like this: on noticing an agent mistake, change the environment so that it does not happen again. The steps:

1. Read the trace and find where it went wrong.
2. Work out what was missing: information, a tool, a restriction or a check.
3. Choose the most reliable means: a check by code beats a check by a model, a check beats a request.
4. Run the same scenario again.

## Scenario: fixing the discount

One task in two harnesses.

```text
task: the loyal-customer discount is not applied

harness A: the model + a file editing tool
  edit discount rule
  answer "done"                      <- nothing was run

harness B: instructions + test runner + protected tests + progress file
  read instructions                  -> how to run tests
  run tests                          -> 1 failing: discount
  edit discount rule
  run tests                          -> 1 failing: delivery total
  edit discount rule                 -> delivery is calculated before discount
  run tests                          -> all pass
  write progress file, commit
  answer "done" + test output
```

### Walk-through

- The model could be the same in both runs: only the environment differs.
- In run B the first test run reproduced the problem before the change: the agent fixes what it sees.
- The second run caught a side breakage of delivery. In run A it would have reached customers.
- The tests are protected from changes, so "fixing the test" was not an option.
- The progress file and the commit allow continuing in a new session and rolling the change back.

## When to use

| Approach | Fits | Does not fit |
|---|---|---|
| prompt ([module 02](../02-prompt-engineering/basics.en.md)) | one answer, a mistake is cheap | multi-step actions |
| context engineering ([module 12](../12-context-engineering/basics.en.md)) | the model lacks the needed information | actions must be checked and limited |
| harness engineering | the agent acts and works for long | a one-off task |
| a chain in code without an agent ([module 08](../08-agents/basics.en.md)) | the steps are known in advance | the path depends on results |
| fine-tuning ([module 14](../14-fine-tuning/basics.en.md)) | a stable style or format over many similar requests | facts about the environment and checks of actions are needed |

## Try it yourself

1. An agent twice deleted needed files together with temporary ones. Which guide and sensor help? What will the sensor not do?
2. The rule "do not commit secrets" is written in the instructions. Is that enough?
3. The project has no tests. Where do you start the harness?

<details>
<summary>Answers</summary>

1. Guide: a rule about which paths may be deleted. Sensor: a check that the needed files are present. The sensor finds the loss only after deletion, so the irreversible needs permissions: a ban or an approval.
2. No: an instruction lowers the probability but guarantees nothing. A pre-commit check is needed, and no secrets in the environment the agent can reach.
3. With a build and run command so the agent can see the result, then tests for the most important scenarios.

</details>

## Beginner mistakes

- ❌ One huge instruction file → ✅ a short table-of-contents file with details behind links.
- ❌ Asking instead of forbidding → ✅ permissions and checks in code.
- ❌ Adding everything at once → ✅ start from observed mistakes.
- ❌ Trusting the word "done" → ✅ require proof: test output.

## Summary

- The harness is everything in an agent except the model.
- Guides act before a step, sensors after it; both are needed.
- A check by code is cheaper and more reliable than a check by a model, but does not catch everything.
- A repeating mistake turns into a harness change.
- Permissions limit what a check after the action can no longer repair.

**Next:** what to do when a task does not fit into one session, and why a separate reviewing agent — in [advanced theory](advanced.en.md).

## Related materials

- Earlier: [08 · Agents](../08-agents/basics.en.md), [12 · Context engineering](../12-context-engineering/basics.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Harness engineering for coding agent users — Birgitta Böckeler](https://martinfowler.com/articles/harness-engineering.html)
- [The Anatomy of an Agent Harness — LangChain](https://www.langchain.com/blog/the-anatomy-of-an-agent-harness)
- [My AI Adoption Journey — Mitchell Hashimoto](https://mitchellh.com/writing/my-ai-adoption-journey)
