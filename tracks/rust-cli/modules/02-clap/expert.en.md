---
title: "02 · Parsing arguments with clap: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# 02 · Parsing arguments with clap: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## The builder: the same without macros

```rust
use clap::{Arg, ArgAction, Command, value_parser};

fn cli() -> Command {
    Command::new("shop")
        .about("Show prices")
        .arg(Arg::new("product").required(true))
        .arg(
            Arg::new("count")
                .short('c')
                .long("count")
                .value_parser(value_parser!(u32))
                .default_value("1"),
        )
        .arg(Arg::new("quiet").short('q').action(ArgAction::SetTrue))
}

fn main() {
    let matches = cli().get_matches();
    let product = matches.get_one::<String>("product").expect("required");
    let count = *matches.get_one::<u32>("count").expect("has a default");
    println!("{product} {count} {}", matches.get_flag("quiet"));
}
```

```text
$ shop tea -qc2
tea 2 true
```

derive creates exactly this kind of code. The builder is needed when the set of options is known only at run time (plugins, commands from a file). The price is names as strings: a typo in `get_one` becomes a panic. The approaches can be mixed: `Cli::command()` gives a `Command` that can be extended.

## A test of the description and the parsing

```rust
use clap::{CommandFactory, Parser, error::ErrorKind};

#[derive(Parser, Debug, PartialEq)]
#[command(name = "shop")]
struct Cli {
    product: String,
    #[arg(short, long, default_value_t = 1)]
    count: u32,
}

fn main() {
    println!("{:?}", Cli::parse());
}

#[test]
fn definition_is_valid() {
    Cli::command().debug_assert();
}

#[test]
fn parses() {
    let cli = Cli::try_parse_from(["shop", "tea", "-c3"]).unwrap();
    assert_eq!(cli, Cli { product: "tea".into(), count: 3 });
}

#[test]
fn rejects_a_wrong_count() {
    let error = Cli::try_parse_from(["shop", "tea", "-c", "x"]).unwrap_err();
    assert_eq!(error.kind(), ErrorKind::ValueValidation);
    assert_eq!(error.exit_code(), 2);
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`debug_assert` finds contradictions: a repeated `-p`, a reference to a missing option, a default value of a wrong type. Without a test they appear as a panic when a debug build is run:

```text
$ shop -p 5 2>&1 | head -n 3

thread 'main' (743) panicked at ~/.cargo/registry/clap_builder-4.6.10\src\builder\debug_asserts.rs:125:17:
Command rcllab: Short option names must be unique for each argument, but '-p' is in use by both 'price' and 'product'
```

`try_parse_from` returns a `Result` and does not end the process, the first element is the name of the program.

## A reference of attributes

| The `#[arg(…)]` attribute | Purpose |
|---|---|
| `short`, `long`, `alias`, `visible_alias` | names |
| `default_value`, `default_value_t`, `default_values_t` | the default value |
| `value_name`, `help`, `long_help`, `hide` | help |
| `num_args`, `value_delimiter`, `value_terminator` | the number of values |
| `last`, `trailing_var_arg`, `allow_hyphen_values` | arguments for another program |
| `action` | `Set`, `Append`, `SetTrue`, `Count` |
| `value_parser`, `value_enum` | parsing |
| `value_hint` | a hint for completion |

| The `#[command(…)]` attribute | Purpose |
|---|---|
| `name`, `version`, `about`, `author` | information |
| `subcommand`, `flatten` | on a field: nesting |
| `arg_required_else_help` | help instead of an error on an empty call |
| `propagate_version`, `disable_help_subcommand` | the behavior of subcommands |
| `after_help`, `next_help_heading` | examples and sections of the help |
| `args_conflicts_with_subcommands` | options or a subcommand |

## Gotchas of values

```rust
use clap::Parser;

#[derive(Parser, Debug)]
struct Cli {
    /// Change of the price, may be negative
    #[arg(long, allow_negative_numbers = true)]
    change: Option<i32>,
    #[arg(long)]
    strict: Option<i32>,
    /// Tags through a comma
    #[arg(long, value_delimiter = ',')]
    tags: Vec<String>,
    /// Color: always when given without a value
    #[arg(long, num_args = 0..=1, default_missing_value = "always", require_equals = true)]
    color: Option<String>,
    /// Command to run
    #[arg(last = true)]
    command: Vec<String>,
}

fn main() {
    println!("{:?}", Cli::parse());
}
```

```text
$ shop --change -5 --tags new,sale --color
Cli { change: Some(-5), strict: None, tags: ["new", "sale"], color: Some("always"), command: [] }
$ shop --color=never -- ls -la
Cli { change: None, strict: None, tags: [], color: Some("never"), command: ["ls", "-la"] }
$ shop --strict -5
error: unexpected argument '-5' found

  tip: to pass '-5' as a value, use '-- -5'

Usage: shop [OPTIONS] [-- <COMMAND>...]

For more information, try '--help'.
```

- A negative number looks like a flag: `allow_negative_numbers` is needed.
- `--color` without a value is allowed by `num_args = 0..=1`; without `require_equals` it would swallow the next argument.
- `last = true` collects everything after `--`: wrappers like `cargo run` are written this way.
- `Vec<T>` of an option without `value_delimiter` requires repetition: `--tags a --tags b`. With `num_args = 1..` the option takes all the words in a row, including positional ones.

## Compatibility

The command line is a public interface. Adding an option is safe, renaming it or making it required is not. The old name is kept through `alias`, with a warning to stderr. The messages of clap change between versions: scripts should rely on the code, and snapshots of the help in tests are updated deliberately.

## Interview questions

<details>
<summary>How to make an argument optional?</summary>


`Option<T>` or a default value.


</details>

<details>
<summary>How does `default_value` differ from `default_value_t`?</summary>


The first is a string that goes through parsing; the second is a value of the type, and `Display` is needed.


</details>

<details>
<summary>How to forbid two options together?</summary>


`conflicts_with` or a group with `multiple = false`.


</details>

<details>
<summary>`parse` or `try_parse`?</summary>


`parse` prints the error itself and ends the process; `try_parse` returns a `Result`, for tests and your own messages.


</details>

<details>
<summary>How to reuse a set of options in several commands?</summary>


A struct with `#[derive(Args)]` and `#[command(flatten)]`.


</details>

<details>
<summary>Why is a mistake in the description of arguments not visible at compile time?</summary>


The macro checks the form, and links between names are checked when the `Command` is built. Hence the test with `debug_assert`.


</details>

<details>
<summary>How to pass arguments to a child program?</summary>


`#[arg(last = true)]` and a call with `--`, or `trailing_var_arg` with `allow_hyphen_values`.


</details>

<details>
<summary>Where to check that a file exists?</summary>


On opening: a check in advance guarantees nothing.


</details>

<details>
<summary>How to support environment variables?</summary>


`#[arg(env = "NAME")]`; the argument is more important than the variable.


</details>

<details>
<summary>What to choose for a small binary?</summary>


`lexopt` or `pico-args`: without help and macros but almost without dependencies.


</details>

## Code review checklist

- There is a `debug_assert` test.
- Limited sets are a `ValueEnum`.
- Every option has a description, the command has an example.
- Short names follow the conventions.
- Secrets are not shown in the help.
- A renaming kept the old name.
- The parsed struct does not go deep into the code as a whole.

## Related materials

- [01 · The first tool](../01-first-tool/overview.en.md)
- [Rust: macros](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [clap: Derive Reference](https://docs.rs/clap/latest/clap/_derive/index.html)
- [clap: Arg](https://docs.rs/clap/latest/clap/struct.Arg.html)
- [clap: Command](https://docs.rs/clap/latest/clap/struct.Command.html)
