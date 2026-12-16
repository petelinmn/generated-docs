pub fn preview(text: &str, max: usize) -> String {
    format!("{}…", &text[..max])
}

pub fn initials(name: &str) -> String {
    name.split(' ')
        .map(|word| word.chars().next().unwrap().to_ascii_uppercase())
        .collect()
}

pub fn is_valid_username(name: &str) -> bool {
    name.len() >= 3 && name.len() <= 16
}
