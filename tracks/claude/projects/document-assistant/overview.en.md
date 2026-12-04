---
title: "Project: a document assistant"
lang: en
track: claude
kind: project
doc: overview
slug: document-assistant
part: 2
tags: [claude-api, citations, pdf, evals, long-context]
status: draft
updated: 2026-12-04
---

# Project: a document assistant

🌐 [Русский](overview.ru.md) · **English**

> We build an assistant that answers questions about a PDF with references to sources and checks answer quality with sets of test questions. It reinforces documents and citations, long context and evals.

**Uses modules:** [06 · Documents and citations](../../modules/06-documents-and-citations/overview.en.md), [13 · Long context](../../modules/13-long-context/overview.en.md), [14 · Evals](../../modules/14-evals/overview.en.md), [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)  
**Helpful materials:** [Anthropic SDK](../../libraries/anthropic-sdk/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- A command `ask <file.pdf> "question"`: an answer with a list of citations (page, fragment).
- The document is passed to the model as a document block; answers rely only on it; if the answer is not in the document, the assistant says so.
- A set of 10–20 questions with reference answers and an evaluation script: the share of correct answers and of answers with a correct citation.
- Evaluation results are saved to a file so prompt versions can be compared.
- The API key comes from the environment; the evaluation runs on a stub by default and against the live API with a separate command.

### Extra

- Prompt caching for repeated questions about one document.
- Grading answers with another model (LLM-as-judge), checked manually on a sample.
- Several documents in one request.

## Architecture

```mermaid
flowchart LR
    Q[Question] --> A[Assistant]
    D[(PDF)] --> A
    A --> R[Answer + citations]
    G[(Golden questions)] --> E[Evaluator]
    A --> E
    E --> S[(Scores per prompt version)]
```

Evaluation is a separate script over the same function that answers the user, so what is measured is what actually runs.

## Stages

1. О
2. т
3. в
4. е
5. т
6.  
7. б
8. е
9. з
10.  
11. ц
12. и
13. т
14. а
15. т
16. .

## Definition of done

- Н
- а
-  
- в
- о
- п
- р
- о
- с
-  
- в
- н
- е
-  
- д
- о
- к
- у
- м
- е
- н
- т
- а
-  
- а
- с
- с
- и
- с
- т
- е
- н
- т
-  
- н
- е
-  
- в
- ы
- д
- у
- м
- ы
- в
- а
- е
- т
-  
- о
- т
- в
- е
- т
- .

## Hints

<details><summary>Stuck on evaluation</summary>

Start with checking for reference keywords rather than a judge model: it is simpler, deterministic and reveals the main failures ([14 · Evals](../../modules/14-evals/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
