pub fn averages(values: Vec<u32>, window: usize) -> Vec<f64> {
    let mut result = Vec::new();
    for start in 0..values.len() - window {
        let mut sum = 0u32;
        for value in &values[start..start + window] {
            sum += value;
        }
        result.push((sum / window as u32) as f64);
    }
    result
}
