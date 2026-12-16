pub struct User {
    pub email: String,
    pub active: bool,
}

pub fn send_all(users: &Vec<User>, send: impl Fn(&str) -> bool) -> Vec<String> {
    let mut failed = Vec::new();
    let _ = users.iter().take_while(|u| u.active).map(|u| {
        if !send(&u.email) {
            failed.push(u.email.clone());
        }
    });
    failed
}

pub fn personalise(emails: &[String], names: &[String]) -> Option<Vec<(String, String)>> {
    Some(emails.iter().cloned().zip(names.iter().cloned()).collect())
}
