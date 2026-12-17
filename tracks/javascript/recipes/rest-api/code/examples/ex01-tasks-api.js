/**
 * Example: a CRUD API on Fastify driven through inject (no port opened).
 *
 * Recipe: javascript/rest-api (basics)
 * Run: node examples/ex01-tasks-api.js
 */

import Fastify from 'fastify';

export function buildApp() {
  const app = Fastify();
  const tasks = new Map();
  let nextId = 1;

  app.get('/tasks', async () => [...tasks.values()]);
  app.get('/tasks/:id', async (req, reply) => {
    const task = tasks.get(Number(req.params.id));
    return task ?? reply.code(404).send({ error: 'not found' });
  });
  app.post('/tasks', async (req, reply) => {
    const task = { id: nextId++, title: req.body.title, done: false };
    tasks.set(task.id, task);
    return reply.code(201).header('location', `/tasks/${task.id}`).send(task);
  });
  app.put('/tasks/:id', async (req, reply) => {
    const id = Number(req.params.id);
    if (!tasks.has(id)) return reply.code(404).send({ error: 'not found' });
    const task = { id, title: req.body.title, done: Boolean(req.body.done) };
    tasks.set(id, task);
    return task;
  });
  app.delete('/tasks/:id', async (req, reply) =>
    tasks.delete(Number(req.params.id)) ? reply.code(204).send() : reply.code(404).send({ error: 'not found' }),
  );
  return app;
}

const call = async (app, method, url, payload) => {
  const r = await app.inject({ method, url, payload });
  const body = r.body ? JSON.parse(r.body) : undefined;
  console.log(method, url, r.statusCode, body ?? '', r.headers.location ?? '');
  return body;
};

const app = buildApp();
await call(app, 'POST', '/tasks', { title: 'write docs' });
await call(app, 'POST', '/tasks', { title: 'run tests' });
await call(app, 'GET', '/tasks');
await call(app, 'PUT', '/tasks/1', { title: 'write docs', done: true });
await call(app, 'GET', '/tasks/1');
await call(app, 'DELETE', '/tasks/2');
await call(app, 'GET', '/tasks/2');
await app.close();
