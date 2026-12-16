// Task 05: each problem is shown on the original code and checked on the fixed one.
use review::fixed::export_lines as new;
use review::original::export_lines as old;
use std::io::{Error, Write};

struct Full;

impl Write for Full {
    fn write(&mut self, _: &[u8]) -> std::io::Result<usize> {
        Err(Error::other("disk full"))
    }
    fn flush(&mut self) -> std::io::Result<()> {
        Ok(())
    }
}

fn records(comment: &str) -> Vec<(u32, String)> {
    vec![(1, comment.to_string())]
}

#[test]
fn the_error_of_the_final_flush_is_lost() {
    assert_eq!(old::export(Full, &records("ok")).unwrap(), 1);
    assert!(new::export(Full, &records("ok")).is_err());
}

#[test]
fn a_failed_write_is_counted() {
    // longer than the buffer, so the write goes straight to the stream and fails at once
    let long = records(&"x".repeat(10_000));
    assert_eq!(old::export(Full, &long).unwrap(), 1);
    assert!(new::export(Full, &long).is_err());
}

struct Short<'a>(&'a mut Vec<u8>);

impl Write for Short<'_> {
    fn write(&mut self, data: &[u8]) -> std::io::Result<usize> {
        let n = data.len().min(4);
        self.0.extend_from_slice(&data[..n]);
        Ok(n)
    }
    fn flush(&mut self) -> std::io::Result<()> {
        Ok(())
    }
}

#[test]
fn a_partial_write_loses_bytes() {
    // one write call may accept only a part of the data
    let long = "x".repeat(10_000);
    let (mut a, mut b) = (Vec::new(), Vec::new());
    old::export(Short(&mut a), &records(&long)).unwrap();
    new::export(Short(&mut b), &records(&long)).unwrap();
    assert_eq!(a.len(), 4);
    assert_eq!(b.len(), long.len() + 3);
}

#[test]
fn a_comma_breaks_the_columns() {
    let (mut a, mut b) = (Vec::new(), Vec::new());
    old::export(&mut a, &records("a,\"b\"")).unwrap();
    new::export(&mut b, &records("a,\"b\"")).unwrap();
    assert_eq!(a, b"1,a,\"b\"\n");
    assert_eq!(b, b"1,\"a,\"\"b\"\"\"\n");
}
