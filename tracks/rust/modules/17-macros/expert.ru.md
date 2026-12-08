---
title: "17 · Макросы: экспертная теория"
lang: ru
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

# 17 · Макросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Процедурный derive

Процедурный макрос живёт в крейте с `proc-macro = true` и выполняется внутри компилятора.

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

## Функциональные макросы и атрибуты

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

Разбор токенов вручную хрупок: этот `logged` не учитывает многие формы функций.

## syn и quote

На практике `syn` разбирает токены в синтаксическое дерево, а `quote!` строит код.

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

Ошибку следует возвращать как `compile_error!` с позицией, а не паниковать:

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

## Справочник по фрагментам

| Спецификатор | Совпадает с |
|---|---|
| `expr`, `expr_2021` | выражением; в edition 2024 `expr` включает `_` и `const { }` |
| `ident` | идентификатором или ключевым словом |
| `ty`, `path` | типом, путём |
| `pat`, `pat_param` | образцом; `pat_param` без верхнеуровневого `\|` |
| `stmt`, `block`, `item` | оператором, блоком, элементом |
| `literal` | литералом, в том числе с минусом |
| `lifetime`, `vis`, `meta` | временем жизни, видимостью (может быть пустой), содержимым атрибута |
| `tt` | любым одним деревом токенов |

За `expr` и `stmt` могут идти только `=>`, `,`, `;`. Фрагмент, переданный дальше в другой макрос, для него непрозрачен (кроме `tt`, `ident`, `lifetime`). Глубина раскрытия ограничена атрибутом `recursion_limit`, по умолчанию 128.

> ⚠️ Проверить: 

## Подвохи

- Процедурный макрос выполняет произвольный код при сборке: это часть доверия к зависимости, как и `build.rs`.
- Процедурные макросы не гигиеничны: порождённые пути пишут полностью, например `::std::option::Option`.
- Тяжёлые макросы и `syn` увеличивают время компиляции.
- Ошибки внутри раскрытия труднее читать; раскрытый код показывает сторонний `cargo expand`.
- Глубокая рекурсия по `tt` квадратична по длине входа.
- `$crate` нужен только в `macro_rules!`; в процедурных макросах его нет.
- Макрос с телом из нескольких операторов в позиции выражения нужно обернуть в `{{ … }}`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Как выбирается ветвь макроса?</summary>

Первая подошедшая сверху.

→ [основы](basics.ru.md#правила-и-ветви)

</details>

<details><summary>2. Что значит `$(,)?`?</summary>

Необязательная запятая.

→ [основы](basics.ru.md#повторения)

</details>

<details><summary>3. Что такое спецификатор фрагмента?</summary>

Вид синтаксиса, который ждёт шаблон.

→ [основы](basics.ru.md#типы-фрагментов)

</details>

<details><summary>4. Почему аргумент может выполниться дважды?</summary>

Он подставлен дважды.

→ [продвинутая](advanced.ru.md#выражение-вычисляется-при-каждой-подстановке)

</details>

<details><summary>5. Что такое гигиена?</summary>

Имена макроса и вызывающего не смешиваются.

→ [продвинутая](advanced.ru.md#гигиена)

</details>

<details><summary>6. Зачем внутренние правила с `@`?</summary>

Скрыть вспомогательные шаги.

→ [продвинутая](advanced.ru.md#рекурсия-и-внутренние-правила)

</details>

<details><summary>7. Зачем `$crate`?</summary>

Чтобы путь работал из другого крейта.

→ [продвинутая](advanced.ru.md#порядок-объявления-и-экспорт)

</details>

<details><summary>8. Где объявляют процедурный макрос?</summary>

В крейте с `proc-macro = true`.

→ [эксперт](expert.ru.md#процедурный-derive)

</details>

<details><summary>9. Какие бывают процедурные макросы?</summary>

derive, атрибутные, функциональные.

→ [эксперт](expert.ru.md#функциональные-макросы-и-атрибуты)

</details>

<details><summary>10. Как сообщить об ошибке из макроса?</summary>

`compile_error!` с позицией.

→ [эксперт](expert.ru.md#syn-и-quote)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Рефлексия и source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)

## Источники

- [Reference: macros by example](https://doc.rust-lang.org/reference/macros-by-example.html)
- [Reference: procedural macros](https://doc.rust-lang.org/reference/procedural-macros.html)
- [The Book: macros](https://doc.rust-lang.org/book/ch20-05-macros.html)
- [syn](https://docs.rs/syn/3.0.10/syn/)
- [quote](https://docs.rs/quote/1.0.47/quote/)
- [proc_macro](https://doc.rust-lang.org/proc_macro/)
