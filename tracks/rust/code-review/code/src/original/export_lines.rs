use std::io::{BufWriter, Write};

pub fn export<W: Write>(out: W, records: &[(u32, String)]) -> std::io::Result<usize> {
    let mut writer = BufWriter::new(out);
    let mut count = 0;
    for (id, comment) in records {
        let line = format!("{id},{comment}\n");
        let _ = writer.write(line.as_bytes());
        count += 1;
    }
    Ok(count)
}
