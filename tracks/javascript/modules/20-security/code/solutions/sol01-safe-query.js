/** Solution to exercise 1. */
import { DatabaseSync } from 'node:sqlite';
const db = new DatabaseSync(':memory:');
db.exec('create table users (name text)');
db.prepare('insert into users values (?)').run('alice');
const find = db.prepare('select name from users where name = ?');
console.log(find.all("x' OR '1'='1").map((r) => r.name));
console.log(find.all('alice').map((r) => r.name));
