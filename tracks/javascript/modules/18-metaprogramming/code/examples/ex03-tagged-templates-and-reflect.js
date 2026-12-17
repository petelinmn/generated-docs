/**
 * Example: a tag function that builds parameterized SQL, and Reflect/Proxy invariants.
 *
 * Module: javascript/18-metaprogramming (expert)
 * Run: node examples/ex03-tagged-templates-and-reflect.js
 */

const sql = (strings, ...values) => ({
  text: strings.reduce((acc, s, i) => acc + '$' + i + s), // no initial value: strings[0] first, then $1, $2, ...
  values,
});
const id = 7;
const name = "x'; DROP TABLE users;--";
console.log(sql`SELECT * FROM users WHERE id = ${id} AND name = ${name}`);

// a proxy cannot lie about a non-configurable, non-writable property
const frozen = Object.freeze({ a: 1 });
const liar = new Proxy(frozen, { get: () => 2 });
try { liar.a; } catch (e) { console.log(`${e.name}: ${e.message.slice(0, 60)}...`); }

console.log(Reflect.has({ x: 1 }, 'x'), Reflect.ownKeys({ b: 1, [Symbol('s')]: 2 }), Reflect.getPrototypeOf([]) === Array.prototype);
