use std::sync::Mutex;
use std::thread;
use std::time::Duration;

pub struct Account {
    pub id: u32,
    pub balance: Mutex<i64>,
}

pub fn transfer(from: &Account, to: &Account, amount: i64) -> bool {
    if amount <= 0 || from.id == to.id {
        return false;
    }
    audit(from.id, to.id, amount);

    // every thread locks the accounts in the same order
    let (first, second) = if from.id < to.id {
        (from, to)
    } else {
        (to, from)
    };
    let mut first_balance = first.balance.lock().unwrap();
    let mut second_balance = second.balance.lock().unwrap();
    let (source, target) = if from.id < to.id {
        (&mut *first_balance, &mut *second_balance)
    } else {
        (&mut *second_balance, &mut *first_balance)
    };
    if *source < amount {
        return false;
    }
    *source -= amount;
    *target += amount;
    true
}

// stands for a slow call, such as writing to an audit log
fn audit(_from: u32, _to: u32, _amount: i64) {
    thread::sleep(Duration::from_millis(20));
}
