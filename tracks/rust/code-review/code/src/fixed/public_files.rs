use std::fs::File;
use std::io::{self, Read};
use std::path::{Component, Path};

const LIMIT: usize = 1024;

pub fn read_public(root: &Path, name: &str) -> io::Result<String> {
    let relative = Path::new(name);
    let plain = relative
        .components()
        .all(|part| matches!(part, Component::Normal(_)));
    if !plain {
        return Err(io::Error::other("forbidden"));
    }
    // resolves links, so a link inside root cannot lead outside
    let path = root.join(relative).canonicalize()?;
    if !path.starts_with(root.canonicalize()?) {
        return Err(io::Error::other("forbidden"));
    }
    let mut content = Vec::new();
    File::open(path)?
        .take(LIMIT as u64 + 1)
        .read_to_end(&mut content)?;
    if content.len() > LIMIT {
        return Err(io::Error::other("too large"));
    }
    String::from_utf8(content).map_err(|_| io::Error::other("not text"))
}
