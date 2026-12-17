/** Solution to exercise 5. */
class Base { constructor() { if (new.target === Base) throw new TypeError('abstract'); } }
try { new Base(); } catch (e) { console.log(e.name + ': ' + e.message); }
console.log(new (class Impl extends Base {})() instanceof Base);
class ValidationError extends Error {
  constructor(message, field) { super(message); this.name = 'ValidationError'; this.field = field; }
}
const e = new ValidationError('bad', 'age');
console.log(e instanceof Error, e.name, e.field, String(e));
