/** Solution to exercise 5. */
const sql = (strings, ...values) => ({ text: strings.reduce((acc, s, i) => acc + '$' + i + s), values });
const id = 7, name = "x'; DROP TABLE users;--";
console.log(sql`SELECT * FROM users WHERE id = ${id} AND name = ${name}`);
