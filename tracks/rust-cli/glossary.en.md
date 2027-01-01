---
title: "Glossary: Rust: command-line tools"
lang: en
track: rust-cli
kind: track
doc: glossary
slug: rust-cli
tags: [rust-cli, glossary]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Glossary: Rust: command-line tools

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Exit code

<!-- match: exit code, exit codes -->

The number a program ends with: 0 is success, anything else is a failure. [More](modules/01-first-tool/basics.en.md)

## stdout and stderr

<!-- match: stdout, stderr -->

Two output streams: for the result and for messages. The shell redirects them separately. [More](modules/01-first-tool/basics.en.md)

## BrokenPipe

<!-- match: `BrokenPipe` -->

The error of writing to a pipe that the reader has already closed. [More](modules/01-first-tool/advanced.en.md)

## OsString

<!-- match: `OsString`, `args_os` -->

A string of the operating system, not necessarily Unicode. [More](modules/01-first-tool/advanced.en.md)

## clap

<!-- match: clap -->

A crate that builds command line parsing, help and errors from the description of a struct. [More](modules/02-clap/basics.en.md)

## Subcommand

<!-- match: subcommand, subcommands -->

An action of a tool with its own arguments: `git commit`, `shop add`. [More](modules/02-clap/basics.en.md)

## ValueEnum

<!-- match: `ValueEnum` -->

An enum of clap: a list of allowed words for a value. [More](modules/02-clap/advanced.en.md)

## Builder (clap)

<!-- match: builder -->

Describing arguments with method calls instead of the derive macro. [More](modules/02-clap/expert.en.md)

## anyhow

<!-- match: anyhow -->

A crate for programs: accepts any error and adds context to it. [More](modules/04-errors/basics.en.md)

## thiserror

<!-- match: thiserror -->

A crate for describing your own kinds of errors with an enum. [More](modules/04-errors/advanced.en.md)

## Error context

<!-- match: error context, `with_context` -->

A layer of explanation over the original error: what the program did and with what. [More](modules/04-errors/basics.en.md)

## Chain of causes

<!-- match: chain of causes -->

An error, its cause, the cause of the cause, by the `source()` method. [More](modules/04-errors/basics.en.md)

## sysexits

<!-- match: sysexits -->

A BSD convention of exit codes 64–78 for different kinds of failures. [More](modules/04-errors/advanced.en.md)

## BufRead

<!-- match: `BufRead`, `BufReader` -->

Reading through a buffer: lets data be taken by lines and goes to the kernel less often. [More](modules/03-files-and-streams/basics.en.md)

## BufWriter

<!-- match: `BufWriter` -->

Writing through a buffer; `flush` is needed at the end, otherwise the error of the last write is lost. [More](modules/03-files-and-streams/basics.en.md)

## Atomic file replacement

<!-- match: atomic replacement, atomically -->

Writing to a temporary file and renaming it: a reader sees either the old or the new content. [More](modules/03-files-and-streams/advanced.en.md)

## BOM

<!-- match: =BOM -->

An invisible character at the start of a UTF-8 file from Windows; it prevents finding the first column. [More](modules/03-files-and-streams/expert.en.md)

## TOML

<!-- match: =TOML -->

A format of settings files: "key = value", sections in brackets, comments. [More](modules/05-configuration/basics.en.md)

## Layers of settings

<!-- match: layers of settings, order of layers -->

The argument beats the variable, the variable beats the file, the file beats the default. [More](modules/05-configuration/basics.en.md)

## XDG

<!-- match: =XDG, =XDG_CONFIG_HOME -->

A convention on folders of settings, data and cache in Linux. [More](modules/05-configuration/advanced.en.md)

## figment

<!-- match: figment -->

A crate that stacks settings from layers and remembers the source of every value. [More](modules/05-configuration/expert.en.md)

## Escape sequence

<!-- match: escape sequence, escape sequences, control codes -->

Bytes that a terminal executes: color, cursor movement, clearing. [More](modules/06-output/basics.en.md)

## NO_COLOR

<!-- match: =NO_COLOR -->

An environment variable: a nonempty value asks not to use color. [More](modules/06-output/basics.en.md)

## JSON Lines

<!-- match: JSON Lines -->

A JSON object per line: convenient for streams. [More](modules/06-output/basics.en.md)

## TSV

<!-- match: =TSV -->

Tab-separated fields, a record per line. [More](modules/06-output/basics.en.md)

## Child process

<!-- match: child process, child processes -->

A program started by another program; gives it the output and the exit code. [More](modules/07-processes-and-signals/basics.en.md)

## Signal

<!-- match: signal, signals, `SIGINT`, `SIGTERM` -->

A short message to a process from the system: interrupt, terminate, reread the settings. [More](modules/07-processes-and-signals/basics.en.md)

## tempfile

<!-- match: tempfile, `NamedTempFile` -->

A crate of temporary files: a unique name and deletion in the destructor. [More](modules/07-processes-and-signals/basics.en.md)

## Zombie

<!-- match: zombie, zombies -->

An ended process whose code the parent has not taken yet. [More](modules/07-processes-and-signals/advanced.en.md)

## Process group

<!-- match: process group, process groups -->

Processes that can be sent a signal with one call. [More](modules/07-processes-and-signals/expert.en.md)

## assert_cmd

<!-- match: assert_cmd -->

A crate for tests: runs the built tool and checks the code, stdout and stderr. [More](modules/08-testing/basics.en.md)

## Snapshot (tests)

<!-- match: snapshot, snapshots -->

Saved expected output that new output is compared with. [More](modules/08-testing/advanced.en.md)

## Property-based test

<!-- match: property-based test, property-based tests, proptest -->

A test that invents inputs itself and checks a general statement. [More](modules/08-testing/expert.en.md)

## TUI

<!-- match: =TUI -->

A program that takes the whole terminal and answers keys. [More](modules/09-tui/basics.en.md)

## ratatui

<!-- match: ratatui -->

A crate for drawing screens from widgets in a terminal. [More](modules/09-tui/basics.en.md)

## Raw mode

<!-- match: raw mode -->

A terminal mode: keys come at once, without Enter and without being printed. [More](modules/09-tui/basics.en.md)

## Alternate screen

<!-- match: alternate screen -->

The second screen of a terminal: the previous history is visible after the program exits. [More](modules/09-tui/basics.en.md)

## TestBackend

<!-- match: `TestBackend` -->

A terminal in memory for ratatui tests. [More](modules/09-tui/basics.en.md)

## Profiler

<!-- match: profiler, profilers, profiling -->

A tool that shows in which functions a program spends time. [More](modules/10-performance/expert.en.md)

## rayon

<!-- match: rayon -->

A crate of parallel iterators: divides independent work between cores. [More](modules/10-performance/advanced.en.md)

## System call

<!-- match: system call, system calls -->

A program's request to the OS kernel: read, write, open. [More](modules/10-performance/basics.en.md)

## LTO

<!-- match: =LTO -->

Optimization at link time, across crate borders. [More](modules/10-performance/expert.en.md)

## Build target

<!-- match: build target, build targets, `--target` -->

The platform a program is compiled for: a processor, an OS, a C library. [More](modules/11-distribution/basics.en.md)

## musl

<!-- match: musl -->

A C library that is convenient to put into the file: the result is a program without dependencies. [More](modules/11-distribution/basics.en.md)

## glibc

<!-- match: glibc -->

The main C library on Linux; a program needs a version no older than the one it was built with. [More](modules/11-distribution/basics.en.md)

## Shell completions

<!-- match: shell completions, shell completion -->

Suggestions of commands and values on the Tab key. [More](modules/11-distribution/advanced.en.md)

## SemVer

<!-- match: SemVer -->

A rule of version numbers: a break, a feature, a fix. [More](modules/11-distribution/basics.en.md)
