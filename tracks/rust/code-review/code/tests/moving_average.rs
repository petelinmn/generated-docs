// Task 03: each problem is shown on the original code and checked on the fixed one.
use review::fixed::moving_average as new;
use review::original::moving_average as old;
use std::panic::catch_unwind;

#[test]
fn the_last_window_is_lost() {
    assert_eq!(old::averages(vec![2, 4, 6], 2), [3.0]);
    assert_eq!(new::averages(&[2, 4, 6], 2), [3.0, 5.0]);
}

#[test]
fn a_large_window_underflows() {
    assert!(catch_unwind(|| old::averages(vec![1], 2)).is_err());
    assert!(new::averages(&[1], 2).is_empty());
}

#[test]
fn a_zero_window_panics() {
    assert!(catch_unwind(|| old::averages(vec![1], 0)).is_err());
    assert!(new::averages(&[1], 0).is_empty());
}

#[test]
fn the_fraction_is_dropped() {
    assert_eq!(old::averages(vec![1, 2, 0], 2), [1.0]);
    assert_eq!(new::averages(&[1, 2], 2), [1.5]);
}

#[test]
fn the_sum_overflows() {
    let values = [u32::MAX, u32::MAX, 0];
    assert!(catch_unwind(move || old::averages(values.to_vec(), 2)).is_err());
    assert_eq!(new::averages(&values[..2], 2), [f64::from(u32::MAX)]);
}
