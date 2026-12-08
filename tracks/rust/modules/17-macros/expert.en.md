---
title: "17 · Macros: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 17-macros
part: 3
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-08
---

# 17 · Macros: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Procedural macros, reference and pitfalls.

## A procedural derive

A procedural macro lives in a crate with `proc-macro = true` and runs inside the compiler.

`derive/Cargo.toml`:

```toml
[package]
name = "learn_derive"
version = "0.1.0"
edition = "2024"

[lib]
proc-macro = true
```

`derive/src/lib.rs`:

```rust
use proc_macro::{TokenStream, TokenTree};

#[proc_macro_derive(TypeName)]
pub fn type_name(input: TokenStream) -> TokenStream {
    let mut tokens = input.into_iter();
    tokens
        .find(|t| matches!(t, TokenTree::Ident(i) if i.to_string() == "struct"))
        .expect("only structs are supported");
    let name = tokens.next().expect("a struct name");
    format!("impl {name} {{ fn type_name() -> &'static str {{ \"{name}\" }} }}")
        .parse()
        .unwrap()
}
```

`src/main.rs`:

```rust
use learn_derive::TypeName;

#[derive(TypeName)]
struct Invoice;

fn main() {
    println!("{}", Invoice::type_name());
}
```

```console
$ cargo run -q
Invoice
```

## Function-like and attribute macros

`derive/Cargo.toml`:

```toml
[package]
name = "learn_derive"
version = "0.1.0"
edition = "2024"

[lib]
proc-macro = true
```

`derive/src/lib.rs`:

```rust
use proc_macro::{Delimiter, Group, TokenStream, TokenTree};

// Function-like: `shout!(...)`
#[proc_macro]
pub fn shout(input: TokenStream) -> TokenStream {
    format!("{:?}", input.to_string().to_uppercase())
        .parse()
        .unwrap()
}

// Attribute: receives the whole item and returns its replacement.
#[proc_macro_attribute]
pub fn logged(_args: TokenStream, item: TokenStream) -> TokenStream {
    let mut tokens: Vec<TokenTree> = item.into_iter().collect();
    let name = tokens
        .windows(2)
        .find_map(|w| (w[0].to_string() == "fn").then(|| w[1].to_string()))
        .expect("a function");
    let Some(TokenTree::Group(body)) = tokens.pop() else {
        panic!("a function body");
    };
    let mut new_body: TokenStream = format!("println!(\"enter {name}\");").parse().unwrap();
    new_body.extend(body.stream());
    tokens.push(TokenTree::Group(Group::new(Delimiter::Brace, new_body)));
    tokens.into_iter().collect()
}
```

`src/main.rs`:

```rust
use learn_derive::{logged, shout};

#[logged]
fn add(a: u32, b: u32) -> u32 {
    a + b
}

fn main() {
    println!("{}", add(2, 3));
    println!("{}", shout!(quiet words));
}
```

```console
$ cargo run -q
enter add
5
QUIET WORDS
```

Parsing tokens by hand is fragile: this `logged` ignores many shapes of function.

## syn and quote

In practice `syn` parses tokens into a syntax tree and `quote!` builds code.

`derive/Cargo.toml`:

```toml
[package]
name = "learn_derive"
version = "0.1.0"
edition = "2024"

[lib]
proc-macro = true

[dependencies]
syn = "=3.0.10"
quote = "=1.0.47"
```

`derive/src/lib.rs`:

```rust
use proc_macro::TokenStream;
use quote::quote;
use syn::{Data, DeriveInput, Error, Fields, parse_macro_input};

#[proc_macro_derive(FieldNames)]
pub fn field_names(input: TokenStream) -> TokenStream {
    let input = parse_macro_input!(input as DeriveInput);
    let name = &input.ident;
    let (impl_generics, type_generics, where_clause) = input.generics.split_for_impl();

    let Data::Struct(data) = &input.data else {
        return Error::new_spanned(name, "FieldNames supports only structs")
            .to_compile_error()
            .into();
    };
    let Fields::Named(fields) = &data.fields else {
        return Error::new_spanned(name, "FieldNames needs named fields")
            .to_compile_error()
            .into();
    };
    let names = fields
        .named
        .iter()
        .filter_map(|f| f.ident.as_ref())
        .map(ToString::to_string);

    quote! {
        impl #impl_generics #name #type_generics #where_clause {
            pub const FIELDS: &'static [&'static str] = &[#(#names),*];
        }
    }
    .into()
}
```

`src/main.rs`:

```rust
use learn_derive::FieldNames;

#[derive(FieldNames)]
#[allow(dead_code)]
struct User<T> {
    id: u64,
    name: String,
    extra: T,
}

fn main() {
    println!("{:?}", User::<u8>::FIELDS);
}
```

```console
$ cargo run -q
["id", "name", "extra"]
```

An error should be returned as a spanned `compile_error!`, not raised as a panic:

`derive/Cargo.toml`:

```toml
[package]
name = "learn_derive"
version = "0.1.0"
edition = "2024"

[lib]
proc-macro = true

[dependencies]
syn = "=3.0.10"
quote = "=1.0.47"
```

`derive/src/lib.rs`:

```rust
use proc_macro::TokenStream;
use quote::quote;
use syn::{Data, DeriveInput, Error, Fields, parse_macro_input};

#[proc_macro_derive(FieldNames)]
pub fn field_names(input: TokenStream) -> TokenStream {
    let input = parse_macro_input!(input as DeriveInput);
    let name = &input.ident;
    let (impl_generics, type_generics, where_clause) = input.generics.split_for_impl();

    let Data::Struct(data) = &input.data else {
        return Error::new_spanned(name, "FieldNames supports only structs")
            .to_compile_error()
            .into();
    };
    let Fields::Named(fields) = &data.fields else {
        return Error::new_spanned(name, "FieldNames needs named fields")
            .to_compile_error()
            .into();
    };
    let names = fields
        .named
        .iter()
        .filter_map(|f| f.ident.as_ref())
        .map(ToString::to_string);

    quote! {
        impl #impl_generics #name #type_generics #where_clause {
            pub const FIELDS: &'static [&'static str] = &[#(#names),*];
        }
    }
    .into()
}
```

`src/main.rs`:

```rust
use learn_derive::FieldNames;

#[derive(FieldNames)]
enum Status {
    Active,
}

fn main() {}
```

```console
$ cargo build -q
error: FieldNames supports only structs
  |
4 | enum Status {
  |      ^^^^^^

error: could not compile `learn` (bin "learn") due to 1 previous error
```

## Fragment reference

| Specifier | Matches |
|---|---|
| `expr`, `expr_2021` | an expression; in edition 2024 `expr` includes `_` and `const { }` |
| `ident` | an identifier or keyword |
| `ty`, `path` | a type, a path |
| `pat`, `pat_param` | a pattern; `pat_param` has no top-level `\|` |
| `stmt`, `block`, `item` | a statement, a block, an item |
| `literal` | a literal, including a negative one |
| `lifetime`, `vis`, `meta` | a lifetime, a visibility (may be empty), attribute contents |
| `tt` | any single token tree |

`expr` and `stmt` may be followed only by `=>`, `,`, `;`. A fragment forwarded to another macro is opaque to it (except `tt`, `ident`, `lifetime`). Expansion depth is limited by the `recursion_limit` attribute, 128 by default.

> ⚠️ Check: The table comes from the Reference; only `expr`, `ident`, `literal`, `tt` and the follow restriction were run.

## Pitfalls

- A procedural macro runs arbitrary code at build time: trusting a dependency includes that, as with `build.rs`.
- Procedural macros are not hygienic: write generated paths in full, such as `::std::option::Option`.
- Heavy macros and `syn` lengthen compile times.
- Errors inside an expansion are harder to read; the third-party `cargo expand` shows the expanded code.
- Deep `tt` recursion is quadratic in the input length.
- `$crate` exists only in `macro_rules!`; procedural macros have none.
- A macro with several statements in expression position must be wrapped in `{{ … }}`.

> ⚠️ Check: These points come from the Reference; `cargo expand` was not run here.

## Interview questions

<details><summary>1. How is a macro arm chosen?</summary>

The first match from the top.

→ [basics](basics.en.md#rules-and-arms)

</details>

<details><summary>2. What does `$(,)?` mean?</summary>

An optional comma.

→ [basics](basics.en.md#repetitions)

</details>

<details><summary>3. What is a fragment specifier?</summary>

The kind of syntax the pattern expects.

→ [basics](basics.en.md#fragment-kinds)

</details>

<details><summary>4. Why may an argument run twice?</summary>

It is substituted twice.

→ [advanced](advanced.en.md#an-expression-runs-at-every-substitution)

</details>

<details><summary>5. What is hygiene?</summary>

Macro and caller names do not mix.

→ [advanced](advanced.en.md#hygiene)

</details>

<details><summary>6. Why internal `@` rules?</summary>

To hide helper steps.

→ [advanced](advanced.en.md#recursion-and-internal-rules)

</details>

<details><summary>7. Why `$crate`?</summary>

So the path works from another crate.

→ [advanced](advanced.en.md#declaration-order-and-export)

</details>

<details><summary>8. Where is a procedural macro declared?</summary>

In a crate with `proc-macro = true`.

→ [expert](expert.en.md#a-procedural-derive)

</details>

<details><summary>9. What kinds of procedural macros exist?</summary>

derive, attribute, function-like.

→ [expert](expert.en.md#function-like-and-attribute-macros)

</details>

<details><summary>10. How should a macro report an error?</summary>

A spanned `compile_error!`.

→ [expert](expert.en.md#syn-and-quote)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Traits and generics](../../modules/08-traits-and-generics/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
