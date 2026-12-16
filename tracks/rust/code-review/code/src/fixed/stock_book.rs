use std::collections::BTreeMap;

#[derive(Default)]
pub struct Ledger {
    items: BTreeMap<String, u32>,
}

impl Ledger {
    pub fn receive(&mut self, sku: &str, qty: u32) {
        let level = self.items.entry(sku.to_string()).or_default();
        *level = level.saturating_add(qty);
    }

    pub fn ship(&mut self, sku: &str, qty: u32) -> bool {
        let Some(level) = self.items.get_mut(sku) else {
            return false;
        };
        let Some(left) = level.checked_sub(qty) else {
            return false;
        };
        *level = left;
        true
    }

    pub fn stock(&self, sku: &str) -> u32 {
        self.items.get(sku).copied().unwrap_or(0)
    }

    pub fn report(&self) -> Vec<String> {
        self.items
            .iter()
            .map(|(sku, qty)| format!("{sku}={qty}"))
            .collect()
    }
}
