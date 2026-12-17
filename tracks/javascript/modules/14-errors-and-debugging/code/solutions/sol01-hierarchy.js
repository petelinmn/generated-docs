/** Solution to exercise 1. */
class AppError extends Error { constructor(m, o) { super(m, o); this.name = this.constructor.name; } }
class ValidationError extends AppError { constructor(field) { super(`invalid ${field}`); this.field = field; } }
const v = new ValidationError('email');
console.log(v.name, v.message, v.field, v instanceof AppError, v instanceof Error, String(v));
