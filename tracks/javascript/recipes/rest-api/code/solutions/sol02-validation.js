/** Solution to exercise 2. */
import Fastify from 'fastify';

const app = Fastify();
const body = { type: 'object', required: ['text'], additionalProperties: false, properties: { text: { type: 'string', minLength: 1, maxLength: 50 } } };
app.post('/notes', { schema: { body } }, async (req, reply) => reply.code(201).send(req.body));

const post = async (payload) => (await app.inject({ method: 'POST', url: '/notes', payload })).statusCode;
console.log(await post({}), await post({ text: '' }), await post({ text: 'ok' }));
await app.close();
