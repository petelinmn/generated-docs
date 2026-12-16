use std::sync::mpsc;
use std::thread;

pub fn run(jobs: Vec<u64>, workers: usize, work: fn(u64) -> u64) -> Result<Vec<u64>, String> {
    let (sender, receiver) = mpsc::channel();
    for job in jobs {
        let sender = sender.clone();
        thread::spawn(move || {
            sender.send(work(job)).unwrap();
        });
    }
    Ok(receiver.iter().collect())
}
