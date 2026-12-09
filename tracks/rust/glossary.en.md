---
title: "Glossary: Rust"
lang: en
track: rust
kind: track
doc: glossary
slug: rust
tags: [rust, glossary]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-09
---

# Glossary: Rust

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Cargo

<!-- match: Cargo, cargo -->

Rust's package manager and build system. [More](modules/01-basics-and-cargo/basics.en.md)

## Crate

<!-- match: crate, crates -->

A compilation unit: a library or an executable. [More](modules/06-modules-and-crates/basics.en.md)

## Edition

<!-- match: edition, editions -->

A set of language rules (2021, 2024) that lets Rust evolve without breaking old code. [More](modules/01-basics-and-cargo/basics.en.md)

## Ownership

<!-- match: ownership, owner -->

A value has one owner; when the owner goes out of scope, the value is dropped. [More](modules/02-ownership-and-borrowing/basics.en.md)

## Borrowing

<!-- match: borrow, borrows, borrowing -->

Access by reference without taking ownership: many `&T` or one `&mut T`. [More](modules/02-ownership-and-borrowing/basics.en.md)

## Borrow checker

<!-- match: borrow checker, проверка заимствований, проверки заимствований -->

The compiler part that enforces the ownership and borrowing rules. [More](modules/02-ownership-and-borrowing/basics.en.md)

## Move

<!-- match: move, moved, `move` -->

Transferring ownership: the source variable can no longer be used. [More](modules/02-ownership-and-borrowing/basics.en.md)

## Copy and Clone

<!-- match: `Copy`, `Clone`, `.clone()`, `clone` -->

`Copy` duplicates a value implicitly bit by bit; `Clone` does it by an explicit, possibly costly call. [More](modules/02-ownership-and-borrowing/basics.en.md)

## Lifetime

<!-- match: lifetime, lifetimes -->

The region in which a reference is valid, written `'a`. [More](modules/09-lifetimes/basics.en.md)

## Option

<!-- match: `Option` -->

A value may be present (`Some`) or absent (`None`); it replaces `null`. [More](modules/03-structs-enums-and-patterns/basics.en.md)

## Result

<!-- match: `Result` -->

Success (`Ok`) or failure (`Err`) in the return type. [More](modules/05-error-handling/basics.en.md)

## The ? operator

<!-- match: `?` -->

Returns early on `Err` or `None`, otherwise unwraps the value. [More](modules/05-error-handling/basics.en.md)

## panic

<!-- match: `panic!`, panic, panics -->

Aborting a thread on an error that is not meant to be handled. [More](modules/05-error-handling/basics.en.md)

## Enum

<!-- match: `enum`, enum, enums -->

A type with several variants, each of which may carry data. [More](modules/03-structs-enums-and-patterns/basics.en.md)

## Pattern matching

<!-- match: `match`, pattern matching -->

`match` takes a value apart by patterns and requires all cases to be covered. [More](modules/03-structs-enums-and-patterns/basics.en.md)

## Trait

<!-- match: trait, traits, `trait` -->

A set of methods a type can implement, similar to an interface. [More](modules/08-traits-and-generics/basics.en.md)

## Generics

<!-- match: generics, generic -->

Code with type parameters; the compiler makes a copy for every type. [More](modules/08-traits-and-generics/basics.en.md)

## Monomorphization

<!-- match: monomorphization -->

Generating a separate version of generic code for every concrete type. [More](modules/08-traits-and-generics/basics.en.md)

## Trait object

<!-- match: trait object, trait objects, `dyn` -->

`dyn Trait`: the type is known only at run time and calls go through a method table. [More](modules/08-traits-and-generics/basics.en.md)

## Closure

<!-- match: closure, closures -->

An anonymous function capturing variables by reference or by value. [More](modules/10-closures-and-iterators/basics.en.md)

## Iterator

<!-- match: iterator, iterators, `Iterator` -->

A type yielding elements through `next()`; adapters are lazy until the result is consumed. [More](modules/10-closures-and-iterators/basics.en.md)

## Smart pointer

<!-- match: smart pointer, smart pointers -->

A type that acts like a pointer and manages a resource. [More](modules/11-smart-pointers/basics.en.md)

## Box

<!-- match: `Box` -->

A heap value with a single owner. [More](modules/11-smart-pointers/basics.en.md)

## Rc and Arc

<!-- match: `Rc`, `Arc` -->

Shared ownership by reference counting; `Arc` is thread-safe. [More](modules/11-smart-pointers/basics.en.md)

## RefCell

<!-- match: `RefCell`, `Cell`, interior mutability -->

Mutation through a shared reference, with borrow rules checked at run time. [More](modules/11-smart-pointers/basics.en.md)

## Deref and Drop

<!-- match: `Deref`, `Drop` -->

`Deref` lets a type be dereferenced; `Drop` runs code when it is freed. [More](modules/11-smart-pointers/basics.en.md)

## Mutex

<!-- match: `Mutex`, mutex, `RwLock` -->

A lock that owns the data it protects: access only through locking. [More](modules/12-concurrency/basics.en.md)

## Send and Sync

<!-- match: `=Send`, `Sync` -->

Markers: a type may be moved to another thread (`Send`) or shared by reference (`Sync`). [More](modules/12-concurrency/basics.en.md)

## Future

<!-- match: `Future`, future, futures -->

The value of an asynchronous computation; it does nothing until polled. [More](modules/13-async-and-tokio/basics.en.md)

## Tokio

<!-- match: Tokio, tokio -->

The most widely used asynchronous runtime for Rust. [More](modules/13-async-and-tokio/basics.en.md)

## Pin

<!-- match: =Pin, `Pin` -->

Guarantees a value will not move in memory, needed for self-referential futures. [More](modules/13-async-and-tokio/basics.en.md)

## Serde

<!-- match: serde, Serde -->

The serialization and deserialization library. [More](modules/14-io-and-serde/basics.en.md)

## Macro

<!-- match: macro, macros, `macro_rules!` -->

Code that generates code at compile time. [More](modules/17-macros/basics.en.md)

## unsafe

<!-- match: `unsafe` -->

A block allowing operations the compiler cannot verify; their correctness is your responsibility. [More](modules/18-unsafe-and-ffi/basics.en.md)

## FFI

<!-- match: FFI -->

Calling functions of other languages and being called by them. [More](modules/18-unsafe-and-ffi/basics.en.md)

## Undefined behaviour

<!-- match: undefined behavior, UB -->

Breaking the language rules, after which the program may do anything. [More](modules/18-unsafe-and-ffi/basics.en.md)

## Zero-cost abstraction

<!-- match: zero-cost, абстракции без накладных расходов -->

An abstraction that compiles to code no slower than a hand-written version. [More](modules/19-performance-and-memory/basics.en.md)

## PhantomData

<!-- match: PhantomData -->

A zero-sized field telling the compiler the type logically holds a parameter. [More](modules/16-advanced-types/basics.en.md)

## Newtype

<!-- match: newtype -->

A single-field struct that gives a value a distinct type. [More](modules/20-design-and-idioms/basics.en.md)
