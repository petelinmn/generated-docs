use std::io::{BufWriter, Write};

pub fn export<W: Write>(out: W, records: &[(u32, String)]) -> std::io::Result<usize> {
    let mut writer = BufWriter::new(out);
    for (id, comment) in records {
        writeln!(writer, "{id},{}", quote(comment))?;
    }
    writer.flush()?;
    Ok(records.len())
}

fn quote(field: &str) -> String {
    if field.contains([',', '"', '\n', '\r']) {
        format!("\"{}\"", field.replace('"', "\"\""))
    } else {
        field.to_string()
    }
}
