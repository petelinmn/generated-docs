---
title: "Quiz: 03 · The semantic model"
lang: en
track: roslyn
kind: module
doc: quiz
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · The semantic model

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a symbol?

- A) a letter in the source text
- B) a type, a method or a variable as a thing
- C) a node of the tree
- D) a string with a name

<details>
<summary>Answer</summary>

**B.** All mentions of one method lead to one symbol. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which method tells what `Save(order)` calls?

- A) `GetDeclaredSymbol`
- B) `GetSymbolInfo`
- C) `GetTypeInfo`
- D) `ToString`

<details>
<summary>Answer</summary>

**B.** A call is a use. A is for a declaration, C returns the type of the result. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 A rule compares `symbol.Name == "Now"`. What is bad?

- A) it is slow
- B) it fires on any property named `Now`
- C) it does not compile
- D) it will not find `DateTime.Now`

<details>
<summary>Answer</summary>

**B.** The whole symbol has to be compared. → [Basic theory](basics.en.md)

</details>

## 4. 🟢 Does `List<T>.Add`, whose source is not in the project, have a symbol?

- A) no
- B) yes, it is read from the assembly
- C) only in debugging
- D) only with a PDB

<details>
<summary>Answer</summary>

**B.** That is what references are for. → [Basic theory](basics.en.md)

</details>

## 5. 🟢 `gift.GetMembers()` did not return a property of the ancestor. Why?

<details>
<summary>Answer</summary>

The method returns only what is declared in the type itself; the inherited part is collected by going up `BaseType`. → [Basic theory](basics.en.md)

</details>

## 6. 🟡 `double ratio = count / 2;` What does the model show for `count / 2`?

- A) `double` and `double`
- B) `Type` is `int`, `ConvertedType` is `double`
- C) `int` and `int`
- D) `null`

<details>
<summary>Answer</summary>

**B.** The division is an integer one, the conversion comes after it. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The rule "do not call `Count()` on a list" has to catch `Enumerable.Count(list)` too. What to choose?

- A) a regular expression
- B) `IInvocationOperation` and `TargetMethod`
- C) `MemberAccessExpressionSyntax`
- D) a walker

<details>
<summary>Answer</summary>

**B.** Both notations are one operation. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `DataFlowsOut` mean when a method is extracted?

<details>
<summary>Answer</summary>

Variables changed inside and needed after the section: they will have to be returned. → [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 `SymbolEqualityComparer.Default` for `string` and `string?` gives…

- A) `true`
- B) `false`
- C) an exception
- D) it depends on the language version

<details>
<summary>Answer</summary>

**A.** The `null` mark is not taken into account; `IncludeNullability` exists for it. → [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 The comparison of `List<int>.Add` with `List<T>.Add` is false. How to correct it?

- A) compare the names
- B) take `OriginalDefinition`
- C) take `ReducedFrom`
- D) take `ContainingType`

<details>
<summary>Answer</summary>

**B.** It returns the declaration without substituted types. `ReducedFrom` is for extension methods. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 `GetTypeByMetadataName("Shop.Cart.Line")` returned `null` for a nested class. Why?

<details>
<summary>Answer</summary>

In the metadata nesting is denoted by a plus: `Shop.Cart+Line`. → [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why must an `ISymbol` not be kept in a static dictionary?

<details>
<summary>Answer</summary>

A symbol holds the compilation in memory, and the symbols of a new compilation are not equal to the old ones. A string is kept: `ToDisplayString()` or the documentation identifier. → [Expert theory](expert.en.md)

</details>
