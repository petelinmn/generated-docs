use std::collections::HashMap;
use std::sync::RwLock;

#[derive(Default)]
pub struct Cache {
    rates: RwLock<HashMap<String, f64>>,
}

impl Cache {
    pub fn get(&self, key: &str, load: impl Fn(&str) -> Option<f64>) -> Option<f64> {
        if let Some(rate) = self.rates.read().unwrap().get(key) {
            Some(*rate)
        } else {
            let mut rates = self.rates.write().unwrap();
            let rate = load(key).unwrap_or(0.0);
            rates.insert(key.to_string(), rate);
            Some(rate)
        }
    }
}
