---
title: "Quiz: 04 · Rewriting code"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Rewriting code

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `root.ReplaceNode(a, b)` do?

- A) changes `root`
- B) returns a new tree, `root` is as before
- C) writes a file
- D) changes `a`

<details>
<summary>Answer</summary>

**B.** Trees are immutable. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What keeps the comment of a replaced expression?

- A) nothing
- B) `WithTriviaFrom(original)`
- C) `NormalizeWhitespace()`
- D) `ToFullString()`

<details>
<summary>Answer</summary>

**B.** The comment is trivia of the old node, it has to be passed to the new one. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 A rewriter changes only the outer comparison. What is forgotten?

- A) `WithTriviaFrom`
- B) `base.Visit…(node)`
- C) `ToFullString`
- D) the model

<details>
<summary>Answer</summary>

**B.** It traverses the nested nodes. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 The clearest way to get the node `a.Save(b)`?

- A) assemble it from tokens
- B) `SyntaxFactory.ParseExpression("a.Save(b)")`
- C) find it in another file
- D) reflection

<details>
<summary>Answer</summary>

**B.** Parsing a text reads like the code itself. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 A DTO always has to match a class. An edit of the tree or a generator?

<details>
<summary>Answer</summary>

A generator: it runs at every build. An edit is a one-off action, and the copy gets outdated. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 Ten nodes were replaced in a loop, one is changed in the file. Why?

- A) a bug in Roslyn
- B) after the first edit the other nodes belong to the old tree
- C) `Commit` is not called
- D) `async` is needed

<details>
<summary>Answer</summary>

**B.** `ReplaceNodes` or `TrackNodes` cure it. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A node from `SyntaxFactory` is printed as `publicdecimalPrice`. What to do?

- A) add `NormalizeWhitespace()` to this node
- B) call `NormalizeWhitespace()` on the whole file
- C) add spaces to the names
- D) nothing

<details>
<summary>Answer</summary>

**A.** B corrects this too but rewrites the layout of someone else's code. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which option deletes a field together with the comment above it?

- A) `KeepExteriorTrivia`
- B) `KeepNoTrivia`
- C) `KeepDirectives`
- D) `KeepEndOfLine`

<details>
<summary>Answer</summary>

**B.** → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Where in a rewriter should the model be asked about a symbol?

<details>
<summary>Answer</summary>

Before `base.Visit…`, about the original node: the changed node is not in the tree of the model. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A multiplication node is assembled from `a + b` and `c`. What is printed?

- A) `(a + b) * c`
- B) `a + b*c`
- C) an error
- D) `a * c + b * c`

<details>
<summary>Answer</summary>

**B.** Parentheses are a separate node, you add them yourself. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 An annotation on a node disappeared. Which step lost it?

- A) `ReplaceNode` of a neighbouring node
- B) `NormalizeWhitespace`
- C) writing to a string and parsing again
- D) `WithTriviaFrom`

<details>
<summary>Answer</summary>

**C.** There are no annotations in the text. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 How to find out the type of an expression in a changed tree?

<details>
<summary>Answer</summary>

Create a tree with `WithRootAndOptions`, replace it in the compilation with `ReplaceSyntaxTree` and take a new model. → [Expert theory](expert.en.md)

</details>
