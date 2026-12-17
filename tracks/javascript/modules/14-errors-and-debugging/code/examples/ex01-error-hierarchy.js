/**
 * Example: custom errors, the cause chain, toJSON and AggregateError.
 *
 * Module: javascript/14-errors-and-debugging (basics)
 * Run: node examples/ex01-error-hierarchy.js
 */

class AppError extends Error {
  constructor(message, options) { super(message, options); this.name = this.constructor.name; }
}
class ValidationError extends AppError {
  constructor(field) { super(`invalid ${field}`); this.field = field; }
}
class HttpError extends AppError {
  constructor(status, message) { super(message); this.status = status; }
  toJSON() { return { name: this.name, message: this.message, status: this.status }; }
}

const v = new ValidationError('email');
console.log(v.name, v.message, v.field, v instanceof AppError, v instanceof Error, String(v));
console.log(JSON.stringify(new HttpError(404, 'not found')), JSON.stringify(new Error('x')));

function parseConfig(text) {
  try { return JSON.parse(text); } catch (e) { throw new AppError('cannot parse config', { cause: e }); }
}
try { parseConfig('{'); } catch (e) {
  const chain = [];
  for (let x = e; x; x = x.cause) chain.push(x.name);
  console.log(chain.join(' <- '));
}

function validate(user) {
  const errs = [];
  if (!user.name) errs.push(new ValidationError('name'));
  if (!user.age || user.age < 0) errs.push(new ValidationError('age'));
  if (errs.length) throw new AggregateError(errs, 'validation failed');
  return true;
}
try { validate({}); } catch (e) { console.log(e.name, e.message, e.errors.map((x) => x.field)); }
console.log(validate({ name: 'A', age: 1 }));
