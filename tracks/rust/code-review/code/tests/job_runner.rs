// Task 08: each problem is shown on the original code and checked on the fixed one.
use review::fixed::job_runner as new;
use review::original::job_runner as old;
use std::sync::mpsc;
use std::thread;
use std::time::Duration;

type Run = fn(Vec<u64>, usize, fn(u64) -> u64) -> Result<Vec<u64>, String>;

fn call(run: Run, jobs: Vec<u64>, work: fn(u64) -> u64) -> Option<Result<Vec<u64>, String>> {
    let (done, reply) = mpsc::channel();
    thread::spawn(move || done.send(run(jobs, 2, work)));
    reply.recv_timeout(Duration::from_millis(500)).ok()
}

fn slow_first(n: u64) -> u64 {
    if n == 1 {
        thread::sleep(Duration::from_millis(50));
    }
    n * n
}

#[test]
fn it_hangs_even_for_good_jobs() {
    assert_eq!(call(old::run, vec![1, 2], slow_first), None);
    assert_eq!(call(new::run, vec![1, 2], slow_first), Some(Ok(vec![1, 4])));
}

#[test]
fn a_panic_is_reported() {
    fn boom(n: u64) -> u64 {
        assert_ne!(n, 2, "boom");
        n
    }
    assert!(call(new::run, vec![1, 2, 3], boom).unwrap().is_err());
}

#[test]
fn threads_are_limited() {
    use std::collections::HashSet;
    use std::sync::{LazyLock, Mutex};
    static SEEN: LazyLock<Mutex<HashSet<thread::ThreadId>>> = LazyLock::new(Default::default);
    fn record(n: u64) -> u64 {
        SEEN.lock().unwrap().insert(thread::current().id());
        thread::sleep(Duration::from_millis(5));
        n
    }
    assert_eq!(new::run((0..20).collect(), 3, record).unwrap().len(), 20);
    assert!(SEEN.lock().unwrap().len() <= 3);
    SEEN.lock().unwrap().clear();
    // the original never returns, but all its threads have started
    let _ = call(old::run, (0..20).collect(), record);
    assert_eq!(SEEN.lock().unwrap().len(), 20);
}

#[test]
fn zero_workers_still_work() {
    assert_eq!(new::run(vec![3], 0, |n| n), Ok(vec![3]));
}
