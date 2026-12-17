/**
 * Example: the lost `this` in class methods and a custom error class.
 *
 * Module: javascript/06-classes (advanced)
 * Run: node examples/ex03-lost-this-and-errors.js
 */

class Btn {
  constructor(label) { this.label = label; }
  click() { return this.label; }
}
try { const { click } = new Btn('ok'); click(); } catch (e) { console.log(`${e.name}: ${e.message}`); }

class ArrowBtn { constructor(l) { this.label = l; } click = () => this.label; }
class BoundBtn {
  constructor(l) { this.label = l; this.click = this.click.bind(this); }
  click() { return this.label; }
}
console.log(new ArrowBtn('ok').click.call(null), new BoundBtn('ok').click.call(null));

class ValidationError extends Error {
  constructor(message, field) { super(message); this.name = 'ValidationError'; this.field = field; }
}
const e = new ValidationError('bad', 'age');
console.log(e instanceof Error, e.name, e.field, String(e));
