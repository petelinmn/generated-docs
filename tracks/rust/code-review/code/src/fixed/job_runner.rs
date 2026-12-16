use std::sync::atomic::{AtomicUsize, Ordering};
use std::thread;

pub fn run(jobs: Vec<u64>, workers: usize, work: fn(u64) -> u64) -> Result<Vec<u64>, String> {
    let next = AtomicUsize::new(0);
    let worker = || {
        let mut done = Vec::new();
        loop {
            let i = next.fetch_add(1, Ordering::Relaxed);
            let Some(&job) = jobs.get(i) else {
                return done;
            };
            done.push((i, work(job)));
        }
    };
    let mut results = thread::scope(|scope| {
        let handles: Vec<_> = (0..workers.clamp(1, jobs.len().max(1)))
            .map(|_| scope.spawn(worker))
            .collect();
        let mut all = Vec::new();
        let mut panicked = false;
        for handle in handles {
            match handle.join() {
                Ok(done) => all.extend(done),
                Err(_) => panicked = true,
            }
        }
        if panicked {
            Err("a worker panicked".to_string())
        } else {
            Ok(all)
        }
    })?;
    results.sort_unstable_by_key(|&(i, _)| i);
    Ok(results.into_iter().map(|(_, result)| result).collect())
}
