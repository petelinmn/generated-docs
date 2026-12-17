/** Solution to exercise 1. */
import Fastify from 'fastify';

const app = Fastify();
const notes = [];
app.get('/notes', async () => notes);
app.post('/notes', async (req, reply) => {
  const note = { id: notes.length + 1, text: req.body.text };
  notes.push(note);
  return reply.code(201).send(note);
});

const created = await app.inject({ method: 'POST', url: '/notes', payload: { text: 'hi' } });
console.log(created.statusCode, (await app.inject('/notes')).json());
await app.close();
