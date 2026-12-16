// Task 02: each problem is shown on the original code and checked on the fixed one.
use review::fixed::order_lines as new;
use review::original::order_lines as old;
use std::panic::catch_unwind;

#[test]
fn a_short_line_panics() {
    assert!(catch_unwind(|| old::total("tea;100")).is_err());
    assert_eq!(
        new::total("tea;100"),
        Err("line 1: expected name;price;qty".into())
    );
}

#[test]
fn a_bad_number_panics() {
    assert!(catch_unwind(|| old::total("tea;1.5;1")).is_err());
    assert_eq!(
        new::total("tea;1;1\nx;1.5;1"),
        Err("line 2: bad price".into())
    );
}

#[test]
fn a_negative_quantity_becomes_huge() {
    assert_eq!(old::total("tea;1;-1"), Ok(u64::MAX));
    assert_eq!(new::total("tea;1;-1"), Err("line 1: bad quantity".into()));
}

#[test]
fn overflow_is_not_checked() {
    // cargo test builds with overflow checks, so the original panics; a release build wraps silently
    let input = "tea;18446744073709551615;2";
    assert!(catch_unwind(|| old::total(input)).is_err());
    assert_eq!(new::total(input), Err("line 1: total is too large".into()));
}
