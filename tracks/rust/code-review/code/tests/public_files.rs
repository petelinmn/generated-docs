// Task 06: each problem is shown on the original code and checked on the fixed one.
use review::fixed::public_files as new;
use review::original::public_files as old;
use std::fs;
use std::panic::catch_unwind;
use std::path::PathBuf;

// creates <tmp>/<unique>/public/... and a secret next to the public folder
fn site(test: &str) -> (PathBuf, PathBuf) {
    let base = std::env::temp_dir().join(format!("review-{}-{test}", std::process::id()));
    let public = base.join("public");
    fs::create_dir_all(public.join("docs")).unwrap();
    fs::write(public.join("docs/a.txt"), "hello").unwrap();
    fs::write(public.join("blob"), [0xff, 0xfe]).unwrap();
    fs::write(base.join("secret.txt"), "secret").unwrap();
    (public, base.join("secret.txt"))
}

#[test]
fn dots_in_the_middle_escape() {
    let (public, _) = site("dots");
    let name = "docs/../../secret.txt";
    assert_eq!(old::read_public(&public, name).unwrap(), "secret");
    assert!(new::read_public(&public, name).is_err());
    assert_eq!(new::read_public(&public, "docs/a.txt").unwrap(), "hello");
}

#[test]
fn an_absolute_name_replaces_the_root() {
    let (public, secret) = site("absolute");
    let name = secret.to_str().unwrap();
    assert_eq!(old::read_public(&public, name).unwrap(), "secret");
    assert!(new::read_public(&public, name).is_err());
}

#[test]
fn binary_content_panics() {
    let (public, _) = site("binary");
    assert!(catch_unwind(|| old::read_public(&public, "blob")).is_err());
    assert!(new::read_public(&public, "blob").is_err());
}

#[test]
fn a_large_file_is_refused() {
    let (public, _) = site("large");
    fs::write(public.join("big"), "x".repeat(5000)).unwrap();
    assert!(old::read_public(&public, "big").is_err());
    assert!(new::read_public(&public, "big").is_err());
}
