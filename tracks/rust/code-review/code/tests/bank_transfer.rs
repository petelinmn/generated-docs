// Task 10: each problem is shown on the original code and checked on the fixed one.
use review::fixed::bank_transfer as new;
use review::original::bank_transfer as old;
use std::sync::{Arc, Mutex, mpsc};
use std::thread;
use std::time::Duration;

fn finishes(call: impl FnOnce() + Send + 'static) -> bool {
    let (done, reply) = mpsc::channel();
    thread::spawn(move || {
        call();
        done.send(())
    });
    reply.recv_timeout(Duration::from_millis(500)).is_ok()
}

fn old_account(id: u32, balance: i64) -> Arc<old::Account> {
    Arc::new(old::Account {
        id,
        balance: Mutex::new(balance),
    })
}

fn new_account(id: u32, balance: i64) -> Arc<new::Account> {
    Arc::new(new::Account {
        id,
        balance: Mutex::new(balance),
    })
}

#[test]
fn the_check_is_stale() {
    let (a, b) = (old_account(1, 100), old_account(2, 0));
    thread::scope(|s| {
        for _ in 0..2 {
            s.spawn(|| old::transfer(&a, &b, 100));
        }
    });
    assert_eq!(*a.balance.lock().unwrap(), -100);

    let (a, b) = (new_account(1, 100), new_account(2, 0));
    thread::scope(|s| {
        for _ in 0..2 {
            s.spawn(|| new::transfer(&a, &b, 100));
        }
    });
    assert_eq!(*a.balance.lock().unwrap(), 0);
}

#[test]
fn a_negative_amount_steals() {
    let (a, b) = (old_account(1, 0), old_account(2, 50));
    assert!(old::transfer(&a, &b, -50));
    assert_eq!(*b.balance.lock().unwrap(), 0);
    let (a, b) = (new_account(1, 0), new_account(2, 50));
    assert!(!new::transfer(&a, &b, -50));
}

#[test]
fn a_transfer_to_oneself_hangs() {
    let a = old_account(1, 100);
    assert!(!finishes(move || {
        old::transfer(&a, &a, 1);
    }));
    let a = new_account(1, 100);
    assert!(finishes(move || {
        new::transfer(&a, &a, 1);
    }));
}

#[test]
fn opposite_transfers_deadlock() {
    let (a, b) = (old_account(1, 100), old_account(2, 100));
    assert!(!finishes(move || {
        thread::scope(|s| {
            s.spawn(|| old::transfer(&a, &b, 1));
            s.spawn(|| old::transfer(&b, &a, 1));
        });
    }));
    let (a, b) = (new_account(1, 100), new_account(2, 100));
    assert!(finishes(move || {
        thread::scope(|s| {
            s.spawn(|| new::transfer(&a, &b, 1));
            s.spawn(|| new::transfer(&b, &a, 1));
        });
    }));
}
