---
title: "Glossary: Rust and WebAssembly"
lang: en
track: rust-wasm
kind: track
doc: glossary
slug: rust-wasm
tags: [rust-wasm, glossary]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# Glossary: Rust and WebAssembly

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## WebAssembly

<!-- match: WebAssembly, WASM -->

A portable binary format of code executed by browsers and separate runtimes. [More](modules/01-wasm-model/basics.en.md)

## Linear memory

<!-- match: linear memory -->

One array of bytes of a module that both it and the host see. [More](modules/01-wasm-model/basics.en.md)

## Module instance

<!-- match: instance, instances -->

A module with its own memory and state. [More](modules/01-wasm-model/basics.en.md)

## Trap

<!-- match: trap, traps -->

An emergency stop of a WASM call; seen in JavaScript as a `RuntimeError`. [More](modules/01-wasm-model/basics.en.md)

## WASM import

<!-- match: imports, import -->

A function that a module receives from the one who loads it. [More](modules/01-wasm-model/advanced.en.md)

## WAT

<!-- match: WAT -->

The text notation of WebAssembly. [More](modules/01-wasm-model/expert.en.md)

## cdylib

<!-- match: `cdylib` -->

A kind of a Rust build: a library loaded by another program; gives a `.wasm` file. [More](modules/02-first-module/basics.en.md)

## instantiateStreaming

<!-- match: `instantiateStreaming` -->

A browser function that compiles a module while it is being downloaded. [More](modules/02-first-module/basics.en.md)

## wasm-opt

<!-- match: `wasm-opt`, Binaryen -->

A program that optimises a ready `.wasm` file once more. [More](modules/02-first-module/advanced.en.md)

## wasm-bindgen

<!-- match: wasm-bindgen, `wasm_bindgen` -->

A tool that creates code translating types between Rust and JavaScript. [More](modules/03-wasm-bindgen/basics.en.md)

## JsValue

<!-- match: `JsValue` -->

Any JavaScript value referred to from Rust. [More](modules/03-wasm-bindgen/advanced.en.md)

## JsError

<!-- match: `JsError` -->

A Rust error that becomes an `Error` exception in JavaScript. [More](modules/03-wasm-bindgen/basics.en.md)

## web-sys

<!-- match: web-sys, `web_sys` -->

A crate with functions and types of a browser. [More](modules/04-web-apis/basics.en.md)

## js-sys

<!-- match: js-sys, `js_sys` -->

A crate with objects of JavaScript itself: `Date`, `Promise`, `Array`. [More](modules/04-web-apis/basics.en.md)

## Closure

<!-- match: `Closure` -->

A Rust closure that JavaScript can call; lives while the value is alive. [More](modules/04-web-apis/basics.en.md)

## JsFuture

<!-- match: `JsFuture` -->

A wrapper that lets one wait for a `Promise` with `.await`. [More](modules/04-web-apis/advanced.en.md)

## WASI

<!-- match: =WASI -->

Standard system interfaces of WebAssembly outside a browser: files, clocks, network. [More](modules/06-wasi/basics.en.md)

## Wasmtime

<!-- match: Wasmtime, `wasmtime` -->

A runtime that executes WebAssembly outside a browser: a program and a library. [More](modules/06-wasi/basics.en.md)

## capabilities

<!-- match: capabilities -->

A model of rights where a program can do only what it got a descriptor for. [More](modules/06-wasi/expert.en.md)

## signal

<!-- match: signal, signals, `RwSignal` -->

A value that remembers who read it and tells them about a change. [More](modules/05-frameworks/basics.en.md)

## Leptos

<!-- match: Leptos, `leptos` -->

A UI framework in Rust based on signals. [More](modules/05-frameworks/basics.en.md)

## Trunk

<!-- match: =Trunk, `trunk` -->

A bundler and development server for pages in Rust and WASM. [More](modules/05-frameworks/basics.en.md)

## hydration

<!-- match: hydration -->

Attaching handlers to HTML that came from a server. [More](modules/05-frameworks/advanced.en.md)

## component

<!-- match: component model -->

A WebAssembly standard by which parts in different languages exchange types and not only numbers. [More](modules/07-component-model/basics.en.md)

## WIT

<!-- match: =WIT, `wit` -->

A language describing the interfaces of components. [More](modules/07-component-model/basics.en.md)

## wit-bindgen

<!-- match: wit-bindgen, `wit_bindgen` -->

A generator of types and traits from a WIT description. [More](modules/07-component-model/basics.en.md)

## canonical ABI

<!-- match: canonical ABI -->

The rules by which WIT types are translated into numbers and memory. [More](modules/07-component-model/expert.en.md)

## twiggy

<!-- match: twiggy, `twiggy` -->

Shows which functions and data take space in a `.wasm`. [More](modules/09-size-and-performance/basics.en.md)

## LTO

<!-- match: =LTO, `lto` -->

Optimising all crates together during a build. [More](modules/09-size-and-performance/basics.en.md)

## simd128

<!-- match: `simd128`, `+simd128` -->

A WebAssembly feature for handling 16 bytes with one instruction. [More](modules/09-size-and-performance/advanced.en.md)

## Engine

<!-- match: `Engine` -->

The Wasmtime compiler with its settings; one per program. [More](modules/08-embedding/basics.en.md)

## Store

<!-- match: `Store` -->

The memory and state of one launch of a guest in Wasmtime. [More](modules/08-embedding/basics.en.md)

## Linker

<!-- match: `Linker` -->

The set of host functions that a guest gets. [More](modules/08-embedding/basics.en.md)

## fuel

<!-- match: fuel, `consume_fuel` -->

A counter of guest instructions: when it runs out, execution is interrupted. [More](modules/08-embedding/advanced.en.md)

## wasm-bindgen-test

<!-- match: wasm-bindgen-test, `wasm_bindgen_test` -->

Rust tests that run inside WebAssembly: in Node.js or a browser. [More](modules/10-testing-and-debugging/basics.en.md)

## panic hook

<!-- match: panic hook, panic handler, `console_error_panic_hook` -->

A function called at a panic that can print its text. [More](modules/10-testing-and-debugging/advanced.en.md)

## DWARF

<!-- match: =DWARF -->

Debug data that tie instructions to lines of source code. [More](modules/10-testing-and-debugging/expert.en.md)

## Web Worker

<!-- match: Web Worker, Worker, Workers -->

A separate browser thread without access to the page; communicates by messages. [More](modules/11-threads-and-limits/basics.en.md)

## SharedArrayBuffer

<!-- match: `SharedArrayBuffer` -->

Memory that several browser threads see at once. [More](modules/11-threads-and-limits/advanced.en.md)

## COOP and COEP

<!-- match: =COOP, =COEP -->

Response headers that isolate a page and allow shared memory. [More](modules/11-threads-and-limits/advanced.en.md)

## Rayon

<!-- match: =Rayon, `rayon` -->

A Rust library for parallel handling of collections. [More](modules/11-threads-and-limits/expert.en.md)
