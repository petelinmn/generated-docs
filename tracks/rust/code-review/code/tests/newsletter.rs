// Task 07: each problem is shown on the original code and checked on the fixed one.
use review::fixed::newsletter as new;
use review::original::newsletter as old;
use std::cell::RefCell;

#[test]
fn nothing_is_sent() {
    let sent = RefCell::new(Vec::new());
    let users = vec![old::User {
        email: "a".into(),
        active: true,
    }];
    let failed = old::send_all(&users, |e| {
        sent.borrow_mut().push(e.to_string());
        false
    });
    assert!(sent.borrow().is_empty() && failed.is_empty());
}

#[test]
fn every_active_user_gets_a_letter() {
    let sent = RefCell::new(Vec::new());
    let user = |email: &str, active| new::User {
        email: email.into(),
        active,
    };
    let users = [user("a", true), user("b", false), user("c", true)];
    let failed = new::send_all(&users, |e| {
        sent.borrow_mut().push(e.to_string());
        e != "c"
    });
    assert_eq!(*sent.borrow(), ["a", "c"]);
    assert_eq!(failed, ["c"]);
}

#[test]
fn take_while_stops_at_the_first_inactive_user() {
    // the predicate alone, to show what a consumed version of the original would visit
    let active = [true, false, true];
    assert_eq!(active.iter().take_while(|a| **a).count(), 1);
    assert_eq!(active.iter().filter(|a| **a).count(), 2);
}

#[test]
fn zip_drops_the_tail() {
    let emails = vec!["a".to_string(), "b".to_string()];
    let names = vec!["Ann".to_string()];
    assert_eq!(old::personalise(&emails, &names).unwrap().len(), 1);
    assert_eq!(new::personalise(&emails, &names), None);
}
