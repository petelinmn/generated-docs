/**
 * Example: encapsulation: a hook registered in a plugin affects only that plugin, and decorators.
 *
 * Library: javascript/fastify (advanced)
 * Run: npm install   # once
 *      node examples/ex02-plugins-and-hooks.js
 */

import Fastify from 'fastify';

const app = Fastify();
app.decorate('appName', 'demo'); // available as app.appName in this scope and its children
app.get('/public', async () => 'open');
await app.register(
  async (admin) => {
    admin.addHook('onRequest', async (req, reply) => {
      if (req.headers['x-role'] !== 'admin') return reply.code(403).send({ error: 'forbidden' });
    });
    admin.get('/panel', async () => `secret of ${admin.appName}`);
  },
  { prefix: '/admin' },
);

const a = await app.inject({ method: 'GET', url: '/public' });
const b = await app.inject({ method: 'GET', url: '/admin/panel' });
const c = await app.inject({ method: 'GET', url: '/admin/panel', headers: { 'x-role': 'admin' } });
console.log(a.statusCode, b.statusCode, c.statusCode, c.body);
await app.close();
