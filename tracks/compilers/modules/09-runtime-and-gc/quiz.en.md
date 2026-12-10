---
title: "Runtime and Garbage Collection: Quiz"
lang: en
track: compilers
kind: module
doc: quiz
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Runtime and Garbage Collection: Quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz** · [exercises](exercises.en.md)

## Questions

### 1. 🟢 Which object does a tracing collector consider alive?

- A. One that has at least one reference to it
- B. One reachable by references from the roots
- C. One created recently
- D. One that has a finalizer

<details>
<summary>Answer</summary>

**B.** References from garbage do not count: a cycle of two unreachable objects is garbage even though each has a reference to it. See the [basics](basics.en.md#reachability-and-mark-and-sweep).

</details>

### 2. 🟢 What does this code print in CPython?

```python
class R:
    def __del__(self):
        print("freed")

r = R()
print("a")
r = None
print("b")
```

- A. `a`, `b`, `freed`
- B. `a`, `freed`, `b`
- C. `freed`, `a`, `b`
- D. `a`, `b`, and `freed` only on `gc.collect()`

<details>
<summary>Answer</summary>

**B.** Assigning `None` removes the last reference, the count drops to zero, and CPython calls `__del__` immediately. The cycle collector is not needed for that. See the [basics](basics.en.md#reference-counting).

</details>

### 3. 🟢 Why does reference counting not free the cycle `a ↔ b` after `del a, b`?

- A. Both objects' counts stay above zero: they reference each other
- B. CPython forbids cycles
- C. `del` does not decrement counts
- D. Objects in a cycle are always reachable from the roots

<details>
<summary>Answer</summary>

**A.** Each object keeps the other's count at one or more. The objects are unreachable (D is wrong), but reference counting cannot see that. See the [basics](basics.en.md#cycles).

</details>

### 4. 🟢 What does a CPython object header contain? (multiple answers)

- A. The reference count
- B. A pointer to the type
- C. The name of the variable that references it
- D. The line number where it was created

<details>
<summary>Answer</summary>

**A, B.** That is why an empty `object()` takes 16 bytes on a 64-bit platform. An object does not know which variables reference it. See the [basics](basics.en.md#what-an-object-looks-like-in-memory).

</details>

### 5. 🟢 Where are a function's local variables stored, and where are the objects that outlive its call?

- A. Both on the heap
- B. Locals in the stack frame, objects that outlive the call on the heap
- C. Both on the stack
- D. Locals on the heap, objects on the stack

<details>
<summary>Answer</summary>

**B.** The stack frame disappears on return, so objects that are returned or stored live on the heap. Escape analysis sometimes moves an object to the stack when it proves the object does not escape. See the [basics](basics.en.md#stack-and-heap).

</details>

### 6. 🟡 What is the cost of a copying collection proportional to?

- A. The size of the whole heap
- B. The amount of garbage
- C. The amount of live data
- D. The number of threads

<details>
<summary>Answer</summary>

**C.** Only reachable objects are copied; dead ones are not even looked at. That is why copying suits the young generation, where almost everything is dead. See [advanced theory](advanced.en.md#copying-collector).

</details>

### 7. 🟡 Why does a generational collector need a write barrier?

- A. To speed up allocation
- B. To record references from the old generation to the young one: a minor collection does not scan the old generation
- C. To forbid writes to old objects
- D. To count references

<details>
<summary>Answer</summary>

**B.** Without a barrier a live young object referenced only by an old one gets collected. See [advanced theory](advanced.en.md#generations).

</details>

### 8. 🟡 What does this code print?

```python
import weakref

class Obj:
    pass

r = weakref.ref(Obj())
print(r() is None)
```

- A. `True`
- B. `False`
- C. `TypeError`
- D. It depends on `gc.collect()`

<details>
<summary>Answer</summary>

**A.** The temporary `Obj()` has no strong references: the weak one does not keep it alive, and CPython frees the object right after the reference is created. See [advanced theory](advanced.en.md#weak-references).

</details>

### 9. 🟡 Why do pre-forking servers call `gc.freeze()` before `fork()`?

- A. To speed up `fork()`
- B. So that the collector does not write to the headers of old objects and break copy-on-write
- C. To disable garbage collection in the children
- D. To free memory before `fork()`

<details>
<summary>Answer</summary>

**B.** The collector does not scan frozen objects, so the shared memory pages are not copied. Garbage collection keeps working in the children for new objects. See [advanced theory](advanced.en.md#cpythons-cycle-collector).

</details>

### 10. 🟡 Which statement about weak references is true?

- A. A weak reference keeps an object alive while something refers to the weak reference
- B. `WeakValueDictionary` suits a cache that must not keep objects alive
- C. A weak reference increments the reference count
- D. Weak references exist only in Python

<details>
<summary>Answer</summary>

**B.** An entry disappears when its object is collected. Counterparts exist in .NET, JavaScript, Swift and Rust. See [advanced theory](advanced.en.md#weak-references).

</details>

### 11. 🔴 Incremental marking without barriers: `A` is black, `B` is gray, `C` is white, `B → C`. The program executes `A.f = C` and `B.g = None`. What happens?

- A. `C` stays alive: `A` points to it
- B. `C` is collected even though `A` points to it
- C. The collector loops forever
- D. `A` turns gray again

<details>
<summary>Answer</summary>

**B.** Black `A` is no longer scanned, and the path through gray `B` was deleted. The invariant "black never points to white" is broken. A Dijkstra barrier (color the new target) or a Yuasa barrier (color the old one) prevents this. See [expert theory](expert.en.md#tri-color-marking).

</details>

### 12. 🔴 A finalizer stored `self` in a global list, and then the list was cleared. How many times does CPython call `__del__`?

- A. Once
- B. Twice
- C. Never
- D. Forever

<details>
<summary>Answer</summary>

**A.** Per PEP 442 a finalizer runs at most once: on the second death the object is freed silently. See [expert theory](expert.en.md#resurrection-in-a-finalizer).

</details>

### 13. 🔴 Which collector does not move objects?

- A. V8's young-generation collector
- B. ZGC
- C. Go's collector
- D. Cheney's copying collector

<details>
<summary>Answer</summary>

**C.** Go uses a concurrent non-moving mark-sweep, so pointers are stable. V8 copies the young generation, and ZGC relocates objects concurrently with load barriers. See [expert theory](expert.en.md#reference-collectors-in-runtimes).

</details>
