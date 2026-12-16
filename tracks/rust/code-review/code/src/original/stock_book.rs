use std::collections::HashMap;

#[derive(Default)]
pub struct Ledger {
    items: HashMap<String, u32>,
}

impl Ledger {
    pub fn receive(&mut self, sku: &str, qty: u32) {
        self.items.insert(sku.to_string(), qty);
    }

    pub fn ship(&mut self, sku: &str, qty: u32) -> bool {
        let left = self.items.get_mut(sku).unwrap();
        *left -= qty;
        true
    }

    pub fn stock(&self, sku: &str) -> u32 {
        self.items[sku]
    }

    pub fn report(&self) -> Vec<String> {
        self.items
            .iter()
            .map(|(sku, qty)| format!("{sku}={qty}"))
            .collect()
    }
}
