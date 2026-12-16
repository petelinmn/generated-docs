pub fn total(input: &str) -> Result<u64, String> {
    let mut sum = 0u64;
    for (number, line) in (1..).zip(input.lines()) {
        let error = |what: &str| format!("line {number}: {what}");
        let parts: Vec<&str> = line.split(';').collect();
        let [_, price, qty] = parts[..] else {
            return Err(error("expected name;price;qty"));
        };
        let price: u64 = price.parse().map_err(|_| error("bad price"))?;
        let qty: u64 = qty.parse().map_err(|_| error("bad quantity"))?;
        sum = price
            .checked_mul(qty)
            .and_then(|cost| sum.checked_add(cost))
            .ok_or_else(|| error("total is too large"))?;
    }
    Ok(sum)
}
