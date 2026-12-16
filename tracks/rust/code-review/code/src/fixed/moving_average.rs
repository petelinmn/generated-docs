pub fn averages(values: &[u32], window: usize) -> Vec<f64> {
    if window == 0 {
        return Vec::new();
    }
    values
        .windows(window)
        .map(|w| w.iter().map(|&v| u64::from(v)).sum::<u64>() as f64 / window as f64)
        .collect()
}
