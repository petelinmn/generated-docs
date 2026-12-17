/** Solution to exercise 4. */
class ValidationError extends Error { constructor(field) { super(`invalid ${field}`); this.name = 'ValidationError'; this.field = field; } }
function validate(user) {
  const errs = [];
  if (!user.name) errs.push(new ValidationError('name'));
  if (!user.age || user.age < 0) errs.push(new ValidationError('age'));
  if (errs.length) throw new AggregateError(errs, 'validation failed');
  return true;
}
try { validate({}); } catch (e) { console.log(e.name, e.message, e.errors.map((x) => x.field)); }
console.log(validate({ name: 'A', age: 1 }));
