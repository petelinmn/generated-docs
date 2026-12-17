/**
 * Example: routes with params, JSON schema validation and app.inject (no network).
 *
 * Library: javascript/fastify (basics)
 * Run: npm install   # once
 *      node examples/ex01-routes-and-validation.js
 */

import Fastify from 'fastify';

const app = Fastify();
app.get('/hello/:name', async (req) => ({ message: `Hello, ${req.params.name}!` }));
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

const hello = await app.inject({ method: 'GET', url: '/hello/Ann' });
console.log(hello.statusCode, hello.body);
const ok = await app.inject({ method: 'POST', url: '/items', payload: { title: 'pen', qty: 2 } });
const bad = await app.inject({ method: 'POST', url: '/items', payload: { title: '', qty: 0 } });
console.log(ok.statusCode, bad.statusCode, JSON.parse(bad.body).message);
await app.close();
