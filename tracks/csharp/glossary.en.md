---
title: "Glossary: C# / .NET"
lang: en
track: csharp
kind: track
doc: glossary
slug: csharp
tags: [csharp, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-20
---

# Glossary: C# / .NET

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## CLR

<!-- match: CLR -->

Common Language Runtime, the .NET execution engine: it loads assemblies, compiles IL to machine code and manages memory and exceptions. [More](modules/01-dotnet-platform/basics.en.md)

## IL

<!-- match: =IL, Intermediate Language -->

The intermediate language C# compiles to; the runtime or an AOT compiler turns it into machine code. [More](modules/01-dotnet-platform/basics.en.md)

## JIT

<!-- match: JIT, JIT compilation, JIT compiler -->

Compiling IL to machine code at run time, before a method is first called. [More](modules/01-dotnet-platform/basics.en.md)

## Tiered compilation

<!-- match: tiered compilation -->

The JIT first compiles a method quickly without optimizations and later recompiles frequently called methods with them. [More](modules/19-performance/basics.en.md)

## Native AOT

<!-- match: Native AOT, AOT -->

Compiling to native code ahead of time: fast startup and a single file, but no JIT and limited reflection. [More](modules/01-dotnet-platform/basics.en.md)

## Trimming

<!-- match: trimming -->

Removing unused code at publish time. Code reached only through reflection may be removed by mistake. [More](modules/20-reflection-and-source-generators/basics.en.md)

## Assembly

<!-- match: assembly, assemblies -->

A compiled `.dll` or `.exe` unit: IL, type metadata and resources. [More](modules/01-dotnet-platform/basics.en.md)

## SDK

<!-- match: SDK -->

The development kit: the compiler, the `dotnet` CLI, MSBuild and the runtimes. [More](modules/01-dotnet-platform/basics.en.md)

## NuGet

<!-- match: NuGet -->

The .NET package manager and public library repository. [More](modules/01-dotnet-platform/basics.en.md)

## MSBuild

<!-- match: MSBuild -->

The .NET build system: it reads project files (`.csproj`) and runs build targets. [More](modules/01-dotnet-platform/basics.en.md)

## File-based app

<!-- match: file-based app, file-based apps -->

A program in a single `.cs` file run with `dotnet run` without a project file. [More](modules/01-dotnet-platform/basics.en.md)

## Value type

<!-- match: value type, value types -->

A type whose variable holds the value itself: `int`, `bool`, `struct`, `enum`. Assignment copies it. [More](modules/02-types-and-variables/basics.en.md)

## Reference type

<!-- match: reference type, reference types -->

A type whose variable holds a reference to an object: classes, arrays, strings, delegates. Assignment copies the reference. [More](modules/02-types-and-variables/basics.en.md)

## Stack

<!-- match: =stack -->

The memory of a thread for call frames and local variables; it is released when a method returns. [More](modules/12-memory-and-gc/basics.en.md)

## Heap

<!-- match: heap, managed heap -->

The memory area for objects, reclaimed by the garbage collector. [More](modules/12-memory-and-gc/basics.en.md)

## Boxing

<!-- match: boxing, unboxing -->

Copying a value into a new heap object when a value type is used as `object` or an interface. Unboxing extracts it back. [More](modules/02-types-and-variables/basics.en.md)

## Nullable reference types

<!-- match: nullable reference types, NRT -->

A compiler check: `string` should not be `null`, `string?` may be. It does not change run-time behaviour. [More](modules/02-types-and-variables/basics.en.md)

## Immutability

<!-- match: immutable, immutability -->

An object cannot be changed after creation: you create a new one instead. [More](modules/02-types-and-variables/basics.en.md)

## ref, out, in

<!-- match: `=ref`, `=out`, `=in` -->

Passing an argument by reference: `ref` to read and write, `out` must be assigned by the method, `in` is read-only. [More](modules/03-control-flow-and-methods/basics.en.md)

## Overloading

<!-- match: overload, overloads, overloading -->

Several methods with one name and different parameters; the compiler picks one. [More](modules/03-control-flow-and-methods/basics.en.md)

## Closure

<!-- match: closure, closures -->

A lambda or local function together with the variables it captures. It captures the variable itself, not a copy of its value. [More](modules/09-delegates-events-lambdas/basics.en.md)

## Pattern matching

<!-- match: pattern matching -->

Testing the shape of a value (type, properties, ranges, list elements) while extracting its parts. [More](modules/11-modern-csharp/basics.en.md)

## Switch expression

<!-- match: switch expression, switch expressions -->

A form of `switch` that returns a value: a list of `pattern => result` arms. [More](modules/03-control-flow-and-methods/basics.en.md)

## Encapsulation

<!-- match: encapsulation -->

Hiding internal state behind methods and properties so that an object guards its own validity. [More](modules/04-oop-basics/basics.en.md)

## Inheritance

<!-- match: inheritance -->

A class receives the members of a base class and may extend or override them. [More](modules/04-oop-basics/basics.en.md)

## Polymorphism

<!-- match: polymorphism -->

One call runs different code depending on the actual type of the object. [More](modules/04-oop-basics/basics.en.md)

## virtual and override

<!-- match: `virtual`, `override` -->

`virtual` allows a method to be overridden; `override` replaces it so that calls follow the object's actual type. [More](modules/04-oop-basics/basics.en.md)

## Abstract class

<!-- match: abstract class, abstract classes -->

A class that cannot be instantiated; it may contain both working code and methods without bodies. [More](modules/05-interfaces-structs-records/basics.en.md)

## Interface

<!-- match: interface, interfaces -->

A contract: a set of members that a class or struct implements. A type may implement several interfaces. [More](modules/05-interfaces-structs-records/basics.en.md)

## Struct

<!-- match: struct, structs -->

A user-defined value type: copied on assignment, suited to small immutable values. [More](modules/05-interfaces-structs-records/basics.en.md)

## Record

<!-- match: record, records, `record struct` -->

A type for which the compiler generates value equality, `ToString` and copying with `with`. [More](modules/05-interfaces-structs-records/basics.en.md)

## with expression

<!-- match: `=with`, with expression -->

Creates a copy of an object with the listed properties changed; the copy is shallow. [More](modules/05-interfaces-structs-records/basics.en.md)

## Value equality

<!-- match: value equality -->

Objects are equal when their data is equal, not only when they are the same object. [More](modules/05-interfaces-structs-records/basics.en.md)

## GetHashCode

<!-- match: GetHashCode, hash code, hash codes -->

A number used for lookup in hash tables. Equal objects must return equal hashes. [More](modules/05-interfaces-structs-records/basics.en.md)

## Generics

<!-- match: generics, generic -->

Types and methods with a type parameter (`List<T>`): one code for many types without casts or boxing. [More](modules/06-collections-and-generics/basics.en.md)

## Constraints

<!-- match: type constraint, type constraints -->

Requirements on a type parameter: a base class, an interface, `class`, `struct`, `new()` and others. [More](modules/06-collections-and-generics/basics.en.md)

## Variance

<!-- match: covariance, contravariance, variance -->

Being able to assign `IEnumerable<string>` to `IEnumerable<object>` (covariance), or the reverse direction for inputs (contravariance). [More](modules/06-collections-and-generics/basics.en.md)

## IEnumerable

<!-- match: IEnumerable -->

The interface of a sequence you can walk with `foreach`. [More](modules/06-collections-and-generics/basics.en.md)

## Collection expression

<!-- match: collection expression, collection expressions -->

The `[1, 2, .. other]` syntax for creating arrays, lists and other collections. [More](modules/11-modern-csharp/basics.en.md)

## Iterator

<!-- match: iterator, iterators, `yield`, `yield return` -->

A method with `yield return`: elements are produced one at a time as they are requested. [More](modules/07-linq/basics.en.md)

## LINQ

<!-- match: LINQ -->

Querying collections and data sources from the language: `Where`, `Select`, `GroupBy` and so on. [More](modules/07-linq/basics.en.md)

## Deferred execution

<!-- match: deferred execution -->

A query runs not when declared but when its result is enumerated, and again on every enumeration. [More](modules/07-linq/basics.en.md)

## Expression tree

<!-- match: expression tree, expression trees -->

A lambda's code represented as data: it can be inspected and, for example, translated to SQL. [More](modules/07-linq/basics.en.md)

## IQueryable

<!-- match: IQueryable -->

A query held as an expression tree and executed by a provider, for example in a database. [More](modules/07-linq/basics.en.md)

## Exception

<!-- match: exception, exceptions -->

An object describing an error that interrupts execution and travels up the stack until it is caught. [More](modules/08-exceptions/basics.en.md)

## Exception filter

<!-- match: exception filter, exception filters -->

The `catch … when (…)` condition: the block runs only if it holds, and the stack is not unwound to evaluate it. [More](modules/08-exceptions/basics.en.md)

## Delegate

<!-- match: delegate, delegates -->

A type that references a method of a given signature; it may hold several methods. [More](modules/09-delegates-events-lambdas/basics.en.md)

## Func and Action

<!-- match: `=Func`, `=Action` -->

Built-in delegates: `Action` returns nothing, `Func` returns a value. [More](modules/09-delegates-events-lambdas/basics.en.md)

## Lambda

<!-- match: lambda, lambdas -->

A short anonymous function, `x => x + 1`. [More](modules/09-delegates-events-lambdas/basics.en.md)

## Event

<!-- match: `=event` -->

A delegate-based member to which outside code can only subscribe and unsubscribe. [More](modules/09-delegates-events-lambdas/basics.en.md)

## DateTimeOffset

<!-- match: DateTimeOffset -->

A date and time with an offset from UTC, so it denotes an unambiguous instant. [More](modules/09a-date-and-time/basics.en.md)

## TimeProvider

<!-- match: TimeProvider -->

An abstraction of the clock and timers that tests replace with a controllable one. [More](modules/09a-date-and-time/basics.en.md)

## async and await

<!-- match: `async`, `await`, async/await -->

They let asynchronous code read sequentially: at `await` the method releases the thread and resumes when the operation completes. [More](modules/10-async-await/basics.en.md)

## Task

<!-- match: `Task` -->

An object representing an asynchronous operation: its completion, result or exception. [More](modules/10-async-await/basics.en.md)

## ValueTask

<!-- match: ValueTask -->

A lighter alternative to `Task` for operations that often complete synchronously. Await it only once. [More](modules/10-async-await/basics.en.md)

## CancellationToken

<!-- match: CancellationToken -->

A cancellation signal passed into operations, which observe it and stop cooperatively. [More](modules/10-async-await/basics.en.md)

## ConfigureAwait

<!-- match: ConfigureAwait, ConfigureAwait(false) -->

With `false`, the continuation after `await` need not return to the original synchronization context. [More](modules/10-async-await/basics.en.md)

## SynchronizationContext

<!-- match: SynchronizationContext, synchronization context -->

Decides where a continuation runs, for example on the UI thread. ASP.NET Core has none. [More](modules/10-async-await/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Participants wait for each other and none of them can proceed. [More](modules/18-concurrency/basics.en.md)

## Async streams

<!-- match: IAsyncEnumerable, `await foreach`, async streams -->

A sequence whose elements arrive asynchronously and are read with `await foreach`. [More](modules/10-async-await/basics.en.md)

## Thread pool

<!-- match: thread pool, ThreadPool -->

A shared set of worker threads that run tasks and continuations. [More](modules/18-concurrency/basics.en.md)

## Primary constructor

<!-- match: primary constructor, primary constructors -->

Constructor parameters written in the type declaration: `class Foo(ILogger log)`. [More](modules/11-modern-csharp/basics.en.md)

## required

<!-- match: `required` -->

A member that must be set when the object is created. [More](modules/11-modern-csharp/basics.en.md)

## Extension members

<!-- match: extension method, extension methods, extension members -->

Methods and properties declared outside a type but called as if they belonged to it. [More](modules/11-modern-csharp/basics.en.md)

## Union types

<!-- match: union types, union type, `=union` -->

A C# 15 type whose value is one of the listed types; the compiler checks that all cases are handled. [More](modules/11-modern-csharp/basics.en.md)

## Closed hierarchies

<!-- match: closed hierarchy, closed hierarchies, closed class, `=closed` -->

A C# 15 class marked `closed`: derived classes are allowed only in its assembly, so `switch` over its descendants is checked for exhaustiveness. [More](modules/11-modern-csharp/expert.en.md#closed-hierarchies-c-15)

## GC

<!-- match: GC, garbage collector, garbage collection -->

The garbage collector: it finds objects no longer reachable from the roots and reclaims their memory. [More](modules/12-memory-and-gc/basics.en.md)

## GC generations

<!-- match: generations, generation, gen0, gen1, gen2 -->

Objects are split into gen0, gen1 and gen2 by the collections they survived; young ones are collected more often. [More](modules/12-memory-and-gc/basics.en.md)

## LOH

<!-- match: LOH, Large Object Heap -->

The Large Object Heap for objects of 85,000 bytes and more; it is not compacted by default. [More](modules/12-memory-and-gc/basics.en.md)

## Server GC

<!-- match: Server GC, Workstation GC -->

Collector modes: Server uses several heaps and threads for throughput, Workstation saves resources. [More](modules/12-memory-and-gc/basics.en.md)

## IDisposable

<!-- match: IDisposable, `Dispose`, IAsyncDisposable -->

The interface for releasing resources (files, connections) explicitly; `using` calls it. [More](modules/12-memory-and-gc/basics.en.md)

## Finalizer

<!-- match: finalizer, finalizers -->

A method the GC runs before reclaiming an object; when it happens is not guaranteed. [More](modules/12-memory-and-gc/basics.en.md)

## SafeHandle

<!-- match: SafeHandle -->

A wrapper around an unmanaged handle that releases it reliably. [More](modules/12-memory-and-gc/basics.en.md)

## Memory leak

<!-- match: memory leak, memory leaks -->

In .NET, objects no longer needed but still reachable (a cache, an event subscription). [More](modules/12-memory-and-gc/basics.en.md)

## Pinning

<!-- match: pinning, pinned -->

Fixing an object in place so that the GC does not move it while unmanaged code uses its address. [More](modules/12-memory-and-gc/basics.en.md)

## Allocation

<!-- match: allocation, allocations -->

Allocating memory on the heap. Many allocations mean more work for the garbage collector. [More](modules/19-performance/basics.en.md)

## Span

<!-- match: =Span, `Span`, `ReadOnlySpan`, =ReadOnlySpan -->

`Span<T>` is a window onto contiguous memory without copying; it can live only on the stack. [More](modules/12a-span-and-memory/basics.en.md)

## Memory

<!-- match: `Memory`, `ReadOnlyMemory` -->

`Memory<T>` is like `Span<T>` but can be stored on the heap and survive an `await`. [More](modules/12a-span-and-memory/basics.en.md)

## ref struct

<!-- match: ref struct -->

A struct that can never end up on the heap: it cannot be boxed or be a field of a class. [More](modules/12a-span-and-memory/basics.en.md)

## stackalloc

<!-- match: stackalloc -->

Allocates an array on the stack without the GC; for small sizes only. [More](modules/12a-span-and-memory/basics.en.md)

## ArrayPool

<!-- match: ArrayPool -->

A pool of arrays: you rent one and return it instead of allocating. [More](modules/12a-span-and-memory/basics.en.md)

## System.IO.Pipelines

<!-- match: Pipelines, PipeReader, PipeWriter -->

Buffered byte transfer between reading and parsing with minimal copying. [More](modules/12a-span-and-memory/basics.en.md)

## Stream

<!-- match: `Stream`, FileStream, MemoryStream -->

An abstraction of a byte sequence: a file, the network, memory. It is read and written in chunks. [More](modules/12b-files-and-streams/basics.en.md)

## Serialization

<!-- match: serialization, deserialization -->

Turning an object into text or bytes (JSON, for instance); deserialization goes back. [More](modules/12c-system-text-json/basics.en.md)

## Source generator

<!-- match: source generator, source generators -->

A compilation component that produces extra C# code; it replaces run-time reflection. [More](modules/20-reflection-and-source-generators/basics.en.md)

## Interceptor

<!-- match: interceptor, interceptors, `InterceptsLocation` -->

A method that the compiler calls instead of a specific call in the source; it is emitted by a source generator and enabled with `<InterceptorsNamespaces>`. [More](modules/20-reflection-and-source-generators/expert.en.md#interceptors)

## UnsafeAccessor

<!-- match: `UnsafeAccessor`, ~UnsafeAccessor -->

An attribute (.NET 8) that binds an `extern` method directly to a private field, method or constructor: access without reflection, compatible with Native AOT. [More](modules/20-reflection-and-source-generators/expert.en.md#fast-and-direct-access-methodinvoker-and-unsafeaccessor)

## Reflection

<!-- match: reflection -->

Inspecting types and invoking their members at run time through metadata. [More](modules/20-reflection-and-source-generators/basics.en.md)

## Attribute

<!-- match: attribute, attributes -->

Metadata in square brackets read by the compiler, frameworks or your code. [More](modules/20-reflection-and-source-generators/basics.en.md)

## Dependency injection

<!-- match: dependency injection, =DI -->

An object receives its dependencies from outside (usually through the constructor) instead of creating them. [More](modules/13-di-config-logging/basics.en.md)

## Service lifetime

<!-- match: singleton, scoped, transient -->

`Singleton`: one per application; `Scoped`: one per scope (per request on the web); `Transient`: a new one every time. [More](modules/13-di-config-logging/basics.en.md)

## Captive dependency

<!-- match: captive dependency -->

A DI mistake: a long-lived service holds a short-lived dependency and extends its life. [More](modules/13-di-config-logging/basics.en.md)

## Options pattern

<!-- match: options pattern, IOptions, IOptionsSnapshot, IOptionsMonitor -->

Binding settings to typed classes and receiving them through DI. [More](modules/13-di-config-logging/basics.en.md)

## Generic Host

<!-- match: Generic Host -->

The application skeleton of .NET: DI, configuration, logging, startup and shutdown. [More](modules/13-di-config-logging/basics.en.md)

## Middleware

<!-- match: middleware -->

A link in the HTTP request pipeline: it can act before and after the next links or cut the chain short. [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## Minimal API

<!-- match: Minimal API, Minimal APIs -->

The ASP.NET Core style that declares endpoints with `MapGet` and `MapPost` without controllers. [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## Endpoint

<!-- match: endpoint, endpoints -->

A handler bound to an HTTP method and a path pattern. [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## Routing

<!-- match: routing -->

Choosing the endpoint by the request path and method. [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## ProblemDetails

<!-- match: ProblemDetails, Problem Details -->

The standard JSON format for HTTP API errors (RFC 9457). [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## OpenAPI

<!-- match: OpenAPI -->

A machine-readable description of an HTTP API used for documentation and clients. [More](modules/14-aspnet-core-minimal-api/basics.en.md)

## ORM

<!-- match: ORM -->

A library that maps database tables to objects. [More](modules/15-ef-core/basics.en.md)

## DbContext

<!-- match: DbContext -->

A database session in EF Core: queries, change tracking and saving. It is not thread-safe. [More](modules/15-ef-core/basics.en.md)

## Change tracker

<!-- match: change tracker, change tracking, ChangeTracker -->

The part of EF Core that remembers loaded entities and builds the commands on `SaveChanges`. [More](modules/15-ef-core/basics.en.md)

## Migration

<!-- match: migration, migrations -->

A versioned database schema change generated from changes of the model. [More](modules/15-ef-core/basics.en.md)

## N+1

<!-- match: N+1 -->

One query for a list plus one more per element instead of a single combined one. [More](modules/15-ef-core/basics.en.md)

## Optimistic concurrency

<!-- match: optimistic concurrency, concurrency token -->

No locks: on save it is checked whether someone else has changed the row. [More](modules/15-ef-core/basics.en.md)

## Transaction

<!-- match: transaction, transactions -->

A group of changes applied entirely or not at all. [More](modules/15-ef-core/basics.en.md)

## Unit test

<!-- match: unit test, unit tests -->

A fast test of one unit of behaviour without external systems. [More](modules/16-testing-unit/basics.en.md)

## Mock

<!-- match: mock, mocks, mocking -->

A stand-in object instead of a real dependency; you set its answers and verify the calls. [More](modules/16-testing-unit/basics.en.md)

## Fixture

<!-- match: fixture, fixtures -->

Shared setup and cleanup of resources for several tests. [More](modules/16-testing-unit/basics.en.md)

## Integration test

<!-- match: integration test, integration tests -->

Checks several parts together with real dependencies: a database, the HTTP pipeline. [More](modules/17-testing-integration/basics.en.md)

## WebApplicationFactory

<!-- match: WebApplicationFactory -->

Starts an ASP.NET Core application in memory for tests and gives an `HttpClient` for it. [More](modules/17-testing-integration/basics.en.md)

## Testcontainers

<!-- match: Testcontainers -->

A library that starts real databases and brokers in Docker for the duration of tests. [More](libraries/testcontainers/basics.en.md)

## Race condition

<!-- match: race condition, race conditions, data race -->

The result depends on the order in which threads access shared data. [More](modules/18-concurrency/basics.en.md)

## lock

<!-- match: `=lock`, `=Monitor` -->

Mutual exclusion: only one thread at a time runs the body of the block. [More](modules/18-concurrency/basics.en.md)

## Interlocked

<!-- match: Interlocked -->

Atomic operations on a variable: increment, exchange, compare-and-swap. [More](modules/18-concurrency/basics.en.md)

## SemaphoreSlim

<!-- match: SemaphoreSlim, semaphore, semaphores -->

Lets at most a given number of callers in at once; it supports `WaitAsync`. [More](modules/18a-synchronization-primitives/basics.en.md)

## Mutex

<!-- match: Mutex -->

An operating system level lock; a named mutex works across processes. [More](modules/18a-synchronization-primitives/basics.en.md)

## ReaderWriterLockSlim

<!-- match: ReaderWriterLockSlim -->

A lock allowing many readers at once but only one writer. [More](modules/18a-synchronization-primitives/basics.en.md)

## Channel

<!-- match: `Channel`, System.Threading.Channels, Channels -->

A thread-safe producer/consumer queue with asynchronous reading and writing. [More](modules/18-concurrency/basics.en.md)

## volatile and the memory model

<!-- match: `volatile`, memory model -->

The rules for the order in which threads see each other's writes. `volatile` limits reordering but does not make operations atomic. [More](modules/18-concurrency/basics.en.md)

## SIMD

<!-- match: SIMD -->

One processor instruction handles several values at once. [More](modules/19-performance/basics.en.md)

## Benchmark

<!-- match: benchmark, benchmarks -->

Measuring speed and allocations; in .NET usually with BenchmarkDotNet. [More](libraries/benchmarkdotnet/basics.en.md)

## Clean Architecture

<!-- match: Clean Architecture, hexagonal -->

Dependencies point inwards: business logic knows nothing of the database, the web or frameworks. [More](modules/21-architecture/basics.en.md)

## DDD

<!-- match: DDD, Domain-Driven Design -->

Design around a model of the domain and a language shared with its experts. [More](modules/21-architecture/basics.en.md)

## Aggregate

<!-- match: ~aggregate, ~aggregates -->
<!-- in: modules/21-architecture -->

A group of related objects changed only through its root, which enforces the rules. [More](modules/21-architecture/basics.en.md)

## CQRS

<!-- match: CQRS -->

Separating changes (commands) from reads (queries) into different models. [More](modules/21-architecture/basics.en.md)

## Vertical slices

<!-- match: vertical slice, vertical slices -->

Code is grouped by whole use cases rather than technical layers. [More](modules/21-architecture/basics.en.md)

## OpenTelemetry

<!-- match: OpenTelemetry, OTel -->

An open standard and libraries for traces, metrics and logs. [More](modules/22-observability/basics.en.md)

## Trace and span

<!-- match: trace, traces, ~=span -->
<!-- in: modules/22-observability -->

A trace is the path of one request through services; a span is one segment of it (`Activity` in .NET). [More](modules/22-observability/basics.en.md)

## Health check

<!-- match: health check, health checks -->

An endpoint by which an external system checks that a service is alive and ready. [More](modules/22-observability/basics.en.md)

## Idempotency

<!-- match: idempotent, idempotency -->

Doing an operation again has the same effect as doing it once. [More](recipes/http-client-resilience/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker -->

Temporarily stops calling a failing dependency, sparing it and failing fast. [More](recipes/http-client-resilience/basics.en.md)

## JWT

<!-- match: JWT -->

JSON Web Token: a signed set of claims about a user. The signature prevents tampering but does not hide the contents. [More](recipes/jwt-auth/basics.en.md)

## Rate limiting

<!-- match: rate limiting, rate limiter -->

Limiting the number of requests per time interval. [More](recipes/rate-limiting/basics.en.md)

## gRPC

<!-- match: gRPC -->

RPC over HTTP/2 with contracts in Protocol Buffers. [More](recipes/grpc-service/basics.en.md)

## SignalR

<!-- match: SignalR -->

The ASP.NET Core library for real-time messaging, most often over WebSocket. [More](recipes/signalr-realtime/basics.en.md)

## Cache stampede

<!-- match: cache stampede, stampede -->

Many requests miss the same cache entry at once and all hit the source together. [More](recipes/caching/basics.en.md)

## PriorityQueue

<!-- match: PriorityQueue, priority queue, priority queues -->

`PriorityQueue<TElement, TPriority>` is a queue from which the item with the smallest priority comes out first; inside it is a 4-ary heap in an array, and the order of equal priorities is not guaranteed. [More](modules/06a-collections-catalog/basics.en.md)

## OrderedDictionary

<!-- match: OrderedDictionary -->

`OrderedDictionary<TKey, TValue>` (.NET 9) is a dictionary that remembers insertion order and gives access by position (`GetAt`); its indexer still looks up by key. [More](modules/06a-collections-catalog/basics.en.md)

## Immutable collections

<!-- match: ImmutableArray, ImmutableList, ImmutableDictionary, ImmutableHashSet, immutable collections, immutable collection -->

Collections from `System.Collections.Immutable`: a "change" returns a new version and the old one stays the same; versions share common structure. [More](modules/06a-collections-catalog/basics.en.md)

## Frozen collections

<!-- match: FrozenDictionary, FrozenSet, frozen collections, frozen collection -->

`FrozenDictionary` and `FrozenSet` (.NET 8) are read-only collections: at creation they analyse the keys and choose the implementation fastest for lookups. [More](modules/06a-collections-catalog/basics.en.md)

## ConcurrentDictionary

<!-- match: ConcurrentDictionary -->

A thread-safe dictionary: reads take no locks, writes take one of several locks; the `GetOrAdd` factory may run more than once. [More](modules/06a-collections-catalog/advanced.en.md)

## ObservableCollection

<!-- match: ObservableCollection -->

A list that reports every change with a `CollectionChanged` event; the basis of data binding in WPF, MAUI, Avalonia. [More](modules/06a-collections-catalog/basics.en.md)

## CollectionsMarshal

<!-- match: CollectionsMarshal -->

A class with unsafe fast access to collection internals: a `Span<T>` over the array of a `List<T>`, a `ref` to a value in a dictionary. While you hold the span or the `ref`, the collection must not change. [More](modules/06a-collections-catalog/advanced.en.md)

## Ring buffer

<!-- match: ring buffer, ring buffers, circular buffer -->

An array in which the start and end of a queue move in a circle: on reaching the end the index wraps to the start, and items are not shifted. That is how `Queue<T>` works. [More](modules/06a-collections-catalog/expert.en.md)

## Amortized complexity

<!-- match: amortized complexity, amortized -->

The average cost of an operation over a long sequence: a single `List<T>.Add` costs O(n) when the array grows, but O(1) on average. [More](modules/06a-collections-catalog/advanced.en.md)

## System.Threading.Lock

<!-- match: `=Lock`, System.Threading.Lock -->

A dedicated lock type (.NET 9): `lock` on a field of type `Lock` is faster than `lock (object)` and does not depend on the object header. Converting it to `object` falls back to `Monitor` — warning CS9216. [More](modules/18b-synchronization-catalog/basics.en.md)

## SpinLock

<!-- match: SpinLock, SpinWait -->

A lock with busy waiting: the thread spins in a loop instead of sleeping. A mutable struct — the field must not be `readonly`; not reentrant. [More](modules/18b-synchronization-catalog/expert.en.md)

## Synchronization events

<!-- match: ManualResetEventSlim, ManualResetEvent, AutoResetEvent, EventWaitHandle -->

A flag that threads wait for: `ManualResetEvent*` is a gate for everyone until `Reset`, `AutoResetEvent` lets one through and closes. Signals are not counted. [More](modules/18b-synchronization-catalog/basics.en.md)

## CountdownEvent

<!-- match: CountdownEvent -->

An event that opens when its counter reaches zero: wait until N workers have called `Signal`. [More](modules/18b-synchronization-catalog/basics.en.md)

## Barrier

<!-- match: `=Barrier` -->

A meeting point of N participants: each calls `SignalAndWait` at the end of a phase, and everyone moves on when the last one arrives. [More](modules/18b-synchronization-catalog/advanced.en.md)

## ThreadLocal and AsyncLocal

<!-- match: ThreadLocal, AsyncLocal, ThreadStatic -->

Data without synchronization: `ThreadLocal<T>` and `[ThreadStatic]` give each thread its own value, `AsyncLocal<T>` gives one to each logical flow of execution and passes through `await`. [More](modules/18b-synchronization-catalog/advanced.en.md)

## TaskCompletionSource

<!-- match: TaskCompletionSource -->

A source of a task completed by hand (`SetResult`, `SetException`): it turns a callback or a signal into a `Task`. Create it with `RunContinuationsAsynchronously`. [More](modules/18b-synchronization-catalog/advanced.en.md)

## Lazy

<!-- match: `=Lazy`, LazyInitializer, lazy initialization -->

`Lazy<T>` computes the value on the first access to `Value`, by default exactly once and thread-safely; a factory exception is cached as well. [More](modules/18b-synchronization-catalog/advanced.en.md)

## CAS

<!-- match: =CAS, compare-and-swap, CompareExchange, CAS loop, CAS loops -->

Compare-and-swap: write a new value only if the variable still holds the expected one. In .NET it is `Interlocked.CompareExchange`; a loop around it makes any operation atomic. [More](modules/18b-synchronization-catalog/advanced.en.md)

## Kernel object

<!-- match: kernel object, kernel objects -->

An operating system synchronization object (`Mutex`, `Semaphore`, `EventWaitHandle`): every operation is a system call, about 20 times more expensive than the *Slim* primitives, but when named it is visible to other processes. [More](modules/18b-synchronization-catalog/expert.en.md)

## StringBuilder

<!-- match: `StringBuilder` -->

A mutable buffer for building a string: a linked list of chunks, `Append` does not copy what has accumulated, `ToString()` creates the string once. The replacement for `+=` in a loop. [More](modules/02a-strings-and-text/basics.en.md)

## Ordinal comparison

<!-- match: ordinal comparison, ordinal, `Ordinal`, `OrdinalIgnoreCase` -->

String comparison by the numeric codes of `char`s, without language rules: fast and the same on every machine. For keys, identifiers, paths and protocols. [More](modules/02a-strings-and-text/basics.en.md)

## Linguistic comparison

<!-- match: linguistic comparison, linguistic -->

String comparison by culture rules: letter order, ignorable characters, case. It goes through ICU, costs 10–20 times more than ordinal comparison and depends on the OS. [More](modules/02a-strings-and-text/advanced.en.md)

## String interning

<!-- match: interning, intern pool, interned, string interning, `string.Intern` -->

Keeping identical strings as one object: literals enter the pool automatically, run-time strings via `string.Intern`. The pool is not cleared until the process ends. [More](modules/02a-strings-and-text/expert.en.md)

## Surrogate pair

<!-- match: surrogate pair, surrogate pairs, surrogate, surrogates -->

Two UTF-16 `char`s that encode a character outside the Basic Multilingual Plane (emoji, rare ideographs). A cut pair turns into U+FFFD. [More](modules/02a-strings-and-text/advanced.en.md)

## Rune

<!-- match: `Rune`, =Rune -->

A Unicode scalar value — a code point other than a surrogate, 1 or 2 `char`s. Walk a string by them with `EnumerateRunes()`. [More](modules/02a-strings-and-text/advanced.en.md)

## Grapheme

<!-- match: grapheme, graphemes, grapheme cluster, text element -->

What a person sees as one character: a letter with a diacritic, an emoji with a skin tone; it can consist of several `Rune`s. Counted with `StringInfo`. [More](modules/02a-strings-and-text/basics.en.md)

## BOM

<!-- match: =BOM, byte order mark -->

Byte order mark: `EF BB BF` at the start of a UTF-8 file. `File` methods without an encoding do not write it, the `Encoding.UTF8` property does. [More](modules/02a-strings-and-text/advanced.en.md)

## Unicode normalization

<!-- match: Unicode normalization, NFC, NFD, NFKC, `Normalize` -->

Bringing text to a single form: `é` can be one character U+00E9 or `e` + U+0301. `Normalize()` produces form NFC by default. [More](modules/02a-strings-and-text/advanced.en.md)

## SearchValues

<!-- match: `SearchValues` -->

A precomputed set of characters or strings to search for (.NET 8/9): it picks a vectorized algorithm for the set. Create it once in a `static readonly` field. [More](modules/02a-strings-and-text/advanced.en.md)

## ReDoS

<!-- match: =ReDoS, catastrophic backtracking -->

Denial of service through a regular expression: a backtracking engine on a pattern like `(\w+\s?)*` tries exponentially many alternatives. Protection: a timeout and `RegexOptions.NonBacktracking`. [More](modules/02a-strings-and-text/advanced.en.md)

## ICU

<!-- match: =ICU -->

International Components for Unicode — the library .NET uses for linguistic operations on Linux, macOS and Windows 10+. Results depend on its version. [More](modules/02a-strings-and-text/expert.en.md)

## PeriodicTimer

<!-- match: PeriodicTimer -->

A timer for periodic async work: `await timer.WaitForNextTickAsync(ct)` in a loop. The body never overlaps itself, and missed ticks do not accumulate. [More](modules/10a-async-catalog/basics.en.md)

## FakeTimeProvider

<!-- match: FakeTimeProvider -->

A replacement `TimeProvider` for tests from the `Microsoft.Extensions.TimeProvider.Testing` package: `Advance` moves time by hand and runs timers. [More](modules/10a-async-catalog/advanced.en.md)

## Async state machine

<!-- match: state machine, state machines, IAsyncStateMachine -->
<!-- in: modules/10-async-await, modules/10a-async-catalog -->

The type the compiler turns an async method into: a state field, the builder, awaiters and live locals. In Release it is a struct, boxed into the task at the first real wait. [More](modules/10a-async-catalog/expert.en.md)

## IValueTaskSource

<!-- match: IValueTaskSource, ManualResetValueTaskSourceCore -->

The interface of a reusable result source for `ValueTask`: one operation completes, and the same object serves the next one, with no allocations. [More](modules/10a-async-catalog/expert.en.md)

## Task combinators

<!-- match: `WhenAll`, `WhenAny`, `WhenEach`, `WaitAsync` -->

`Task` methods that wait for several tasks: `WhenAll` for all, `WhenAny` for the first, `WhenEach` as they complete; `WaitAsync` bounds the waiting for one task. [More](modules/10a-async-catalog/basics.en.md)

## Keyed services

<!-- match: keyed service, keyed services, `AddKeyedSingleton`, `FromKeyedServices` -->

Several implementations of one interface under keys: requested by key or with the `[FromKeyedServices]` attribute. [More](modules/13a-di-options-configuration-catalog/advanced.en.md)

## Configuration provider

<!-- match: configuration provider, configuration providers, `ConfigurationProvider` -->

A source of settings (a file, the environment, the command line, your own class) that yields key-value pairs; a later provider wins. [More](modules/13a-di-options-configuration-catalog/expert.en.md)

## IOptionsMonitor

<!-- match: IOptionsMonitor, IOptionsSnapshot -->

Interfaces for changing settings: `IOptionsSnapshot` is recomputed in every scope, `IOptionsMonitor` is a singleton with change notifications. [More](modules/13a-di-options-configuration-catalog/basics.en.md)

## ValidateOnStart

<!-- match: ValidateOnStart -->

Validating options when the host starts: an error brings the application down at once, not on the first request. [More](modules/13a-di-options-configuration-catalog/advanced.en.md)

## IChangeToken

<!-- match: IChangeToken, `ChangeToken` -->

A "something changed" signal object: configuration and `IOptionsMonitor` use it to report a reload. [More](modules/13a-di-options-configuration-catalog/expert.en.md)

## Integer overflow

<!-- match: integer overflow, `checked`, `unchecked`, `OverflowException` -->

The result does not fit into the type. By default the value wraps around, and in `checked` an exception is thrown. [More](modules/02b-numeric-types-and-math/basics.en.md)

## IEEE 754

<!-- match: IEEE 754 -->

The standard for binary floating-point numbers: `float` and `double` follow it, including `NaN` and infinities. [More](modules/02b-numeric-types-and-math/expert.en.md)

## BigInteger

<!-- match: `BigInteger` -->

An integer of arbitrary size: it does not overflow, is limited by memory and is immutable. [More](modules/02b-numeric-types-and-math/advanced.en.md)

## Generic math

<!-- match: generic math, `INumber` -->

Interfaces such as `INumber<T>` with static abstract members: one algorithm for all numeric types. [More](modules/02b-numeric-types-and-math/advanced.en.md)

## Buffering operator

<!-- match: buffering operator, buffering operators, buffering ones -->

A LINQ operator that reads the whole sequence before the first result, such as `OrderBy` and `GroupBy`. [More](modules/07a-linq-operators-catalog/expert.en.md)

## Outer join

<!-- match: outer join, outer joins, `LeftJoin`, `RightJoin`, `FullJoin` -->

A join that keeps elements without a pair: the missing side is `null`. [More](modules/07a-linq-operators-catalog/advanced.en.md)

## FirstChanceException

<!-- match: FirstChanceException, first-chance, first chance -->

The `AppDomain.FirstChanceException` event: it fires on every throw, before the search for a handler, including exceptions that will be caught later. [More](modules/08a-exceptions-catalog/expert.en.md#first-chance-firstchanceexception)

## ExceptionDispatchInfo

<!-- match: ExceptionDispatchInfo -->

A class that captures an exception together with its stack and lets you throw it later or elsewhere without losing the stack. [More](modules/08a-exceptions-catalog/advanced.en.md#rethrowing)

## TypeInitializationException

<!-- match: TypeInitializationException -->

The exception thrown on every access to a type whose static constructor failed; the original error is in `InnerException`. [More](modules/08a-exceptions-catalog/expert.en.md#a-failing-static-constructor)

## Try pattern

<!-- match: Try pattern, TryXxx pattern -->

A method of the form `bool TryXxx(…, out T result)`: an expected failure is returned as a value, not as an exception. [More](modules/08a-exceptions-catalog/advanced.en.md#the-try-pattern)

## Invariant culture

<!-- match: invariant culture, `InvariantCulture` -->

A culture independent of machine settings; for data read by programs. [More](modules/09b-globalization-and-localization/basics.en.md)

## P/Invoke

<!-- match: P/Invoke -->

Calling a function of a native library from managed code. [More](modules/20a-interop-and-unsafe/basics.en.md)

## Marshalling

<!-- match: marshalling -->

Converting data at the boundary of managed and native code. [More](modules/20a-interop-and-unsafe/basics.en.md)
