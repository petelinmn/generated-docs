---
title: "Quiz: 02 · Syntax trees"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Syntax trees

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a token?

- A) any construct of the language
- B) a word, a sign or a literal: a leaf of the tree
- C) a space or a comment
- D) the type of a variable

<details>
<summary>Answer</summary>

**B.** A construct is a node, a space is trivia, and the tree does not know about types. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where is a comment kept?

- A) nowhere, it is lost
- B) in a separate node
- C) in the trivia of a neighbouring token
- D) in the diagnostics

<details>
<summary>Answer</summary>

**C.** The tree is complete, but a comment is not a node, it is a part of the layout. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to find all method calls?

- A) `OfType<MethodDeclarationSyntax>()`
- B) `OfType<InvocationExpressionSyntax>()`
- C) `OfType<MemberAccessExpressionSyntax>()`
- D) by searching for `(`

<details>
<summary>Answer</summary>

**B.** A is declarations, C is any access through a dot, including properties. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 A program reports line 0 for an error in the first line. Why?

<details>
<summary>Answer</summary>

`GetLineSpan()` counts lines from zero; 1 is added for display. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 Which question is beyond the tree?

- A) is the `catch` empty
- B) how many parameters a method has
- C) what type `var total = Sum();` has
- D) is there a `TODO` comment

<details>
<summary>Answer</summary>

**C.** The type follows from the declaration of `Sum`, possibly in another file. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 A walker finds `if` at the top level only. What is forgotten?

<details>
<summary>Answer</summary>

The call `base.VisitIfStatement(node)`: without it the traversal does not go inside. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A `)` is missing in the code. What about the tree?

- A) `null`
- B) an exception
- C) built, the bracket is a token with `IsMissing`
- D) built up to the place of the error

<details>
<summary>Answer</summary>

**C.** The parser recovers and continues. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A rule for classes misses a `record`. How to correct it?

- A) search for `class` in the text
- B) use `TypeDeclarationSyntax`
- C) search for tokens
- D) there is no way

<details>
<summary>Answer</summary>

**B.** It is the common ancestor of a class, a structure, a record and an interface. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What to highlight in a remark about a long method?

- A) the whole method
- B) the name of the method
- C) the file
- D) the last line

<details>
<summary>Answer</summary>

**B.** The place is clear and the text stays readable. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does a green node have no position?

- A) it was forgotten
- B) to reuse it in a new version of the file
- C) the position is secret
- D) for security

<details>
<summary>Answer</summary>

**B.** A shift of the text does not change the node, only the wrapper changes. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 A "no negative numbers" rule looks for a `LiteralExpressionSyntax` with a value below zero. What will it find?

<details>
<summary>Answer</summary>

Nothing: `-5` is a `UnaryMinusExpression` over the literal `5`. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 `a.ToString() == b.ToString()` for `x+1` and `x + 1` gives `false`. What to replace it with?

<details>
<summary>Answer</summary>

`SyntaxFactory.AreEquivalent(a, b)`: it compares the structure without trivia. → [Expert theory](expert.en.md)

</details>
