/**
 * Example: parameterized queries with node:sqlite.
 *
 * Module: javascript/20-security (basics)
 * Run: node examples/ex01-injection-safe-sql.js
 */

import { DatabaseSync } from 'node:sqlite';

const db = new DatabaseSync(':memory:');
db.exec('create table users (name text)');
db.prepare('insert into users values (?)').run('alice');

const attack = "x' OR '1'='1";
const unsafe = db.prepare(`select name from users where name = '${attack}'`).all(); // string concatenation
console.log('concatenated:', unsafe.map((r) => r.name));

const find = db.prepare('select name from users where name = ?'); // the value never becomes SQL text
console.log('parameterized attack:', find.all(attack).map((r) => r.name));
console.log('parameterized alice :', find.all('alice').map((r) => r.name));
