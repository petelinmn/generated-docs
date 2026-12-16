// Task 09: each problem is shown on the original code and checked on the fixed one.
use review::fixed::rate_cache as new;
use review::original::rate_cache as old;
use std::panic::{AssertUnwindSafe, catch_unwind};
use std::sync::atomic::{AtomicUsize, Ordering};
use std::sync::{Arc, mpsc};
use std::thread;
use std::time::Duration;

#[test]
fn concurrent_misses_load_twice() {
    // both threads have to pass the read check before either writes, so repeat until they do
    let twice = (0..500).any(|_| {
        let cache = old::Cache::default();
        let calls = AtomicUsize::new(0);
        let barrier = std::sync::Barrier::new(8);
        thread::scope(|s| {
            for _ in 0..8 {
                s.spawn(|| {
                    barrier.wait();
                    cache.get("usd", |_| {
                        calls.fetch_add(1, Ordering::SeqCst);
                        Some(1.0)
                    })
                });
            }
        });
        calls.load(Ordering::SeqCst) > 1
    });
    assert!(twice);

    let calls = AtomicUsize::new(0);
    let load = |_: &str| {
        calls.fetch_add(1, Ordering::SeqCst);
        thread::sleep(Duration::from_millis(30));
        Some(1.0)
    };
    let cache = new::Cache::default();
    thread::scope(|s| {
        for _ in 0..4 {
            s.spawn(|| cache.get("usd", load));
        }
    });
    assert_eq!(calls.load(Ordering::SeqCst), 1);
}

#[test]
fn a_failure_is_cached_as_zero() {
    let (a, b) = (old::Cache::default(), new::Cache::default());
    assert_eq!(a.get("eur", |_| None), Some(0.0));
    assert_eq!(a.get("eur", |_| Some(2.0)), Some(0.0));
    assert_eq!(b.get("eur", |_| None), None);
    assert_eq!(b.get("eur", |_| Some(2.0)), Some(2.0));
}

#[test]
fn a_slow_key_blocks_the_others() {
    fn blocked(get: impl Fn(&str, fn(&str) -> Option<f64>) + Send + Sync + 'static) -> bool {
        let get = Arc::new(get);
        let slow = get.clone();
        thread::spawn(move || {
            slow("slow", |_| {
                thread::sleep(Duration::from_millis(400));
                Some(1.0)
            })
        });
        thread::sleep(Duration::from_millis(50));
        let (done, reply) = mpsc::channel();
        thread::spawn(move || {
            get("fast", |_| Some(1.0));
            done.send(())
        });
        reply.recv_timeout(Duration::from_millis(150)).is_err()
    }
    let a = old::Cache::default();
    assert!(blocked(move |k, load| {
        a.get(k, load);
    }));
    let b = new::Cache::default();
    assert!(!blocked(move |k, load| {
        b.get(k, load);
    }));
}

#[test]
fn a_panic_poisons_the_cache() {
    let a = old::Cache::default();
    let boom = |_: &str| -> Option<f64> { panic!("source is down") };
    assert!(catch_unwind(AssertUnwindSafe(|| a.get("x", boom))).is_err());
    assert!(catch_unwind(AssertUnwindSafe(|| a.get("y", |_| Some(1.0)))).is_err());

    let b = new::Cache::default();
    assert!(catch_unwind(AssertUnwindSafe(|| b.get("x", boom))).is_err());
    assert_eq!(b.get("x", |_| Some(1.0)), Some(1.0));
}
