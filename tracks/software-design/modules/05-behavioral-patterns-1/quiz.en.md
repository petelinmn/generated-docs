---
title: "Quiz: behavioural patterns, part 1"
lang: en
track: software-design
kind: module
doc: quiz
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: behavioural patterns, part 1

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many behavioural patterns are in the GoF catalogue?

- A) Three
- B) Eleven
- C) Five
- D) Seven

<details><summary>Answer</summary>

**B.** Creational 5, structural 7, behavioural 11 (23 in total).
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is Strategy for?

- A) Copying an object
- B) Hiding a complex subsystem
- C) Swapping an algorithm by passing it to an object from outside
- D) Guaranteeing a single instance

<details><summary>Answer</summary>

**C.** The context receives a strategy as a dependency and does not know which one.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does Observer do?

- A) Turns a request into an object
- B) Changes an object's interface
- C) Chooses a sorting algorithm
- D) Notifies subscribers about a change without knowing who they are

<details><summary>Answer</summary>

**D.** In C# it is an `event`, in Python a list of callbacks.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does a command store to support Undo?

- A) The data needed for rollback (for example the previous value)
- B) A reference to the whole command log
- C) Only the name of the action
- D) A copy of the whole application

<details><summary>Answer</summary>

**A.** The history is a stack of commands; `Undo` takes the last one and rolls it back.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What does Template Method do?

- A) Copies a ready specimen
- B) Fixes the order of steps in the base class and leaves details to subclasses
- C) Creates an object step by step
- D) Swaps an algorithm at run time

<details><summary>Answer</summary>

**B.** The skeleton calls the subclass code — an inversion of control.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does State differ from Strategy?

- A) A strategy always changes more often than a state
- B) There is no difference: it is one pattern
- C) A state changes during the object's life and defines transitions itself; a strategy is chosen by the client
- D) A state does not use an interface

<details><summary>Answer</summary>

**C.** The structure is similar, the intent and who controls the replacement differ.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What happens in Python if a subscriber removes itself from the list while a live list is being traversed?

- A) All subscribers run once
- B) A `KeyError` is raised
- C) The dispatch restarts
- D) The next subscriber is skipped

<details><summary>Answer</summary>

**D.** The elements shift and the iterator steps over the neighbour. A copy of the list is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why does a forgotten event subscription in C# cause a leak?

- A) The source holds a strong reference to the subscriber
- B) The event copies the subscriber into memory
- C) A delegate is never released
- D) The garbage collector does not work with events

<details><summary>Answer</summary>

**A.** A long-lived source keeps a short-lived subscriber reachable.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When is Strategy better than Template Method?

- A) When a single instance is needed
- B) When the variant must change at run time or there are many variable steps
- C) When there are and will be no subclasses
- D) When the algorithm never changes

<details><summary>Answer</summary>

**B.** Composition is more flexible than inheritance.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What to choose for a state machine whose states differ only by allowed transitions?

- A) The Singleton pattern
- B) Inheriting from a common base class of states
- C) An `enum` and a transition table
- D) State classes with large methods

<details><summary>Answer</summary>

**C.** If the behaviour is the same, state classes are redundant.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does self-unsubscription during an event dispatch in C# not skip other subscribers?

- A) The event blocks `-=` during the dispatch
- B) Subscribers are stored in a `HashSet`
- C) You can unsubscribe only from another thread
- D) A multicast delegate is immutable: `-=` creates a new delegate while the dispatch goes over the previous snapshot

<details><summary>Answer</summary>

**D.** So in C# it is safe to unsubscribe in a handler; in Python you must copy the list.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What happens if one of the event subscribers in C# throws?

- A) The exception aborts the chain: the remaining subscribers do not get the event
- B) The exception will be ignored
- C) All subscribers will roll back automatically
- D) The event will be raised again

<details><summary>Answer</summary>

**A.** The policy (catch and log, or collect exceptions) must be decided in advance.
→ [Expert theory](expert.en.md)

</details>
