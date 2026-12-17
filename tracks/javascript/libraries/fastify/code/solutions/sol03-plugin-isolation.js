/** Solution to exercise 3. */
import Fastify from 'fastify';
const app = Fastify();
app.get('/public', async () => 'open');
await app.register(
  async (admin) => {
    admin.addHook('onRequest', async (req, reply) => {
      if (req.headers['x-role'] !== 'admin') return reply.code(403).send({ error: 'forbidden' });
    });
    admin.get('/panel', async () => 'secret');
  },
  { prefix: '/admin' },
);
const a = await app.inject({ method: 'GET', url: '/public' });
const b = await app.inject({ method: 'GET', url: '/admin/panel' });
const c = await app.inject({ method: 'GET', url: '/admin/panel', headers: { 'x-role': 'admin' } });
console.log(a.statusCode, b.statusCode, c.statusCode);
