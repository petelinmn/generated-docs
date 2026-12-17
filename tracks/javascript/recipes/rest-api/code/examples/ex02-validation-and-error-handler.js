/**
 * Example: body/params schemas, a uniform error shape and a 404 handler.
 *
 * Recipe: javascript/rest-api (advanced)
 * Run: node examples/ex02-validation-and-error-handler.js
 */

import Fastify from 'fastify';

const app = Fastify();
const body = {
  type: 'object',
  required: ['title'],
  additionalProperties: false,
  properties: { title: { type: 'string', minLength: 1, maxLength: 50 } },
};
app.post('/tasks', { schema: { body } }, async (req, reply) => reply.code(201).send({ id: 1, ...req.body }));
app.get('/boom', async () => { throw new Error('secret internals'); });

// one error shape for everybody; internals are never leaked
app.setErrorHandler((err, req, reply) => {
  if (err.validation) return reply.code(400).send({ error: 'bad request', detail: err.message });
  req.log.error(err);
  return reply.code(500).send({ error: 'internal error' });
});
app.setNotFoundHandler((req, reply) => reply.code(404).send({ error: 'not found' }));

const show = async (opts) => {
  const r = await app.inject(opts);
  console.log(r.statusCode, r.body);
};
await show({ method: 'POST', url: '/tasks', payload: { title: 'ok' } });
await show({ method: 'POST', url: '/tasks', payload: {} });
// Fastify's default Ajv strips unknown properties (removeAdditional) instead of rejecting them
await show({ method: 'POST', url: '/tasks', payload: { title: 'x', extra: 1 } });
await show({ method: 'GET', url: '/boom' });
await show({ method: 'GET', url: '/nope' });
await app.close();
