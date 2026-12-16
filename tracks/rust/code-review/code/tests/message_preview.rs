// Task 01: each problem is shown on the original code and checked on the fixed one.
use review::fixed::message_preview as new;
use review::original::message_preview as old;
use std::panic::catch_unwind;

#[test]
fn slicing_by_bytes_panics() {
    assert!(catch_unwind(|| old::preview("привет", 3)).is_err());
    assert!(catch_unwind(|| old::preview("hi", 10)).is_err());
    assert_eq!(new::preview("привет", 3), "при…");
    assert_eq!(new::preview("hi", 10), "hi");
}

#[test]
fn an_ellipsis_is_always_added() {
    assert_eq!(old::preview("hi", 2), "hi…");
    assert_eq!(new::preview("hi", 2), "hi");
}

#[test]
fn a_double_space_panics() {
    assert!(catch_unwind(|| old::initials("Ann  Lee")).is_err());
    assert_eq!(new::initials("Ann  Lee "), "AL");
}

#[test]
fn only_ascii_is_uppercased() {
    assert_eq!(old::initials("анна ли"), "ал");
    assert_eq!(new::initials("анна ли"), "АЛ");
}

#[test]
fn length_is_counted_in_bytes() {
    assert!(old::is_valid_username("ян"));
    assert!(!new::is_valid_username("ян"));
    assert!(!old::is_valid_username("владимирович"));
    assert!(new::is_valid_username("владимирович"));
}
