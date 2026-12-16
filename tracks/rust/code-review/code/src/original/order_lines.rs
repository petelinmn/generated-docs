pub fn total(input: &str) -> Result<u64, String> {
    let mut sum = 0u64;
    for line in input.lines() {
        let parts: Vec<&str> = line.split(';').collect();
        let price: u64 = parts[1].parse().unwrap();
        let qty: i64 = parts[2].parse().unwrap();
        sum += price * qty as u64;
    }
    Ok(sum)
}
