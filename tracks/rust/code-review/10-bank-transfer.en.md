---
title: "10 · A transfer between accounts"
lang: en
track: rust
kind: code-review
doc: task
slug: 10-bank-transfer
part: 3
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 10 · A transfer between accounts 🔴

🌐 [Русский](10-bank-transfer.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Accounts are used from many threads. Requirements:

- `transfer` moves an amount; with insufficient funds it returns `false` and no balance changes.
- A balance never goes negative; the total amount of money is preserved.
- Opposite transfers and a transfer to oneself do not hang.

## Code

`bank_transfer.rs`:

```rust
use std::sync::Mutex;
use std::thread;
use std::time::Duration;

pub struct Account {
    pub id: u32,
    pub balance: Mutex<i64>,
}

pub fn transfer(from: &Account, to: &Account, amount: i64) -> bool {
    if *from.balance.lock().unwrap() < amount {
        return false;
    }
    audit(from.id, to.id, amount);

    let mut source = from.balance.lock().unwrap();
    audit(from.id, to.id, amount);
    let mut target = to.balance.lock().unwrap();
    *source -= amount;
    *target += amount;
    true
}

// stands for a slow call, such as writing to an audit log
fn audit(_from: u32, _to: u32, _amount: i64) {
    thread::sleep(Duration::from_millis(20));
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 11 · blocker · the check and the debit use different locks**

The lock is released at the end of the condition and the debit takes it again. Two threads pass the check and both debit: a negative balance. Check under the same lock you modify under. A negative `amount` also passes and moves money the other way.

**PR comment:** "Blocker: TOCTOU and a negative amount"

</details>

<details><summary>Problem 2</summary>

**Line 17 · important · a slow call under the lock**

While the audit is written, the account is locked for everybody. Do it before locking or after releasing.

**PR comment:** "Do not call `audit` under the lock"

</details>

<details><summary>Problem 3</summary>

**Line 18 · blocker · locks are taken in argument order**

`transfer(a, b)` and `transfer(b, a)` each take one lock and wait for each other. And `transfer(a, a)` locks one `Mutex` twice and hangs at once. Lock in `id` order and reject `from.id == to.id`.

**PR comment:** "Blocker: deadlock"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** `i64` for money in minor units is the right choice, and so is a `Mutex` inside the struct. Switching to `AtomicI64` will not do: two values must change consistently.

</details>

<details><summary>Comments that do not count</summary>

`*target += amount` can overflow. A `bool` does not distinguish the reasons for refusal. An audit before the balance check also records a rejected transfer: decide what belongs in the log.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/bank_transfer.rs](code/src/fixed/bank_transfer.rs), [code/tests/bank_transfer.rs](code/tests/bank_transfer.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test bank_transfer
```

</details>

<details><summary>Related materials</summary>

- [12 · Concurrency](../modules/12-concurrency/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Mutex](https://doc.rust-lang.org/std/sync/struct.Mutex.html)
- [Shared-state concurrency](https://doc.rust-lang.org/book/ch16-03-shared-state.html)

</details>
