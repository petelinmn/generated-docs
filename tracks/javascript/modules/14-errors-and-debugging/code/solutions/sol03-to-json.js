/** Solution to exercise 3. */
class AppError extends Error { constructor(m, o) { super(m, o); this.name = this.constructor.name; } }
class HttpError extends AppError { constructor(status, m) { super(m); this.status = status; } toJSON() { return { name: this.name, message: this.message, status: this.status }; } }
console.log(JSON.stringify(new HttpError(404, 'not found')), JSON.stringify(new Error('x')));
