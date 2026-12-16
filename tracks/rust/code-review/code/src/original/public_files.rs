use std::fs;
use std::io;
use std::path::Path;

const LIMIT: usize = 1024;

pub fn read_public(root: &Path, name: &str) -> io::Result<String> {
    if name.starts_with("..") {
        return Err(io::Error::other("forbidden"));
    }
    let path = root.join(name);
    let content = fs::read(&path)?;
    if content.len() > LIMIT {
        return Err(io::Error::other("too large"));
    }
    Ok(String::from_utf8(content).unwrap())
}
