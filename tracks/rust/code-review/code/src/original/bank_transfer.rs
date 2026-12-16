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
