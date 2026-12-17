/** Solution to exercise 1. */
import Fastify from 'fastify';
const app = Fastify();
app.get('/hello/:name', async (req) => ({ message: `Hello, ${req.params.name}!` }));
const r = await app.inject({ method: 'GET', url: '/hello/Ann' });
console.log(r.statusCode, r.body);
