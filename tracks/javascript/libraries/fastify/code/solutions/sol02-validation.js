/** Solution to exercise 2. */
import Fastify from 'fastify';
const app = Fastify();
app.post(
  '/items',
  {
    schema: {
      body: {
        type: 'object',
        required: ['title', 'qty'],
        properties: { title: { type: 'string', minLength: 1 }, qty: { type: 'integer', minimum: 1 } },
      },
    },
  },
  async (req, reply) => reply.code(201).send(req.body),
);
const ok = await app.inject({ method: 'POST', url: '/items', payload: { title: 'pen', qty: 2 } });
const bad = await app.inject({ method: 'POST', url: '/items', payload: { title: '', qty: 0 } });
console.log(ok.statusCode, bad.statusCode);
