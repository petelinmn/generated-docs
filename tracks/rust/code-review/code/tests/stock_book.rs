// Task 04: each problem is shown on the original code and checked on the fixed one.
use review::fixed::stock_book as new;
use review::original::stock_book as old;
use std::panic::catch_unwind;

#[test]
fn receive_overwrites() {
    let (mut a, mut b) = (old::Ledger::default(), new::Ledger::default());
    for qty in [5, 3] {
        a.receive("tea", qty);
        b.receive("tea", qty);
    }
    assert_eq!((a.stock("tea"), b.stock("tea")), (3, 8));
}

#[test]
fn shipping_the_unknown_or_too_much_panics() {
    assert!(catch_unwind(|| old::Ledger::default().ship("x", 1)).is_err());
    assert!(
        catch_unwind(|| {
            let mut ledger = old::Ledger::default();
            ledger.receive("tea", 1);
            ledger.ship("tea", 2)
        })
        .is_err()
    );
    let mut ledger = new::Ledger::default();
    ledger.receive("tea", 1);
    assert!(!ledger.ship("x", 1) && !ledger.ship("tea", 2));
    assert_eq!(ledger.stock("tea"), 1);
}

#[test]
fn unknown_stock_panics() {
    assert!(catch_unwind(|| old::Ledger::default().stock("x")).is_err());
    assert_eq!(new::Ledger::default().stock("x"), 0);
}

#[test]
fn the_report_has_no_order() {
    let mut ledger = new::Ledger::default();
    for sku in ["c", "a", "b"] {
        ledger.receive(sku, 1);
    }
    assert_eq!(ledger.report(), ["a=1", "b=1", "c=1"]);

    // HashMap uses a random seed, so among many maps some come out unsorted
    let unsorted = (0..100).any(|_| {
        let mut ledger = old::Ledger::default();
        for sku in ["a", "b", "c", "d", "e"] {
            ledger.receive(sku, 1);
        }
        !ledger.report().is_sorted()
    });
    assert!(unsorted);
}
