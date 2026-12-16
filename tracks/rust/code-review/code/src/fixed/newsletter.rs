pub struct User {
    pub email: String,
    pub active: bool,
}

pub fn send_all(users: &[User], send: impl Fn(&str) -> bool) -> Vec<String> {
    users
        .iter()
        .filter(|u| u.active && !send(&u.email))
        .map(|u| u.email.clone())
        .collect()
}

pub fn personalise(emails: &[String], names: &[String]) -> Option<Vec<(String, String)>> {
    (emails.len() == names.len())
        .then(|| emails.iter().cloned().zip(names.iter().cloned()).collect())
}
