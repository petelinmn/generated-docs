use std::collections::HashMap;
use std::sync::{Arc, Mutex, PoisonError};

type Slot = Arc<Mutex<Option<f64>>>;

#[derive(Default)]
pub struct Cache {
    slots: Mutex<HashMap<String, Slot>>,
}

impl Cache {
    pub fn get(&self, key: &str, load: impl Fn(&str) -> Option<f64>) -> Option<f64> {
        let slot = self
            .slots
            .lock()
            .unwrap_or_else(PoisonError::into_inner)
            .entry(key.to_string())
            .or_default()
            .clone();
        // only callers of this key wait here; a panic leaves the slot empty
        let mut rate = slot.lock().unwrap_or_else(PoisonError::into_inner);
        if rate.is_none() {
            *rate = load(key);
        }
        *rate
    }
}
