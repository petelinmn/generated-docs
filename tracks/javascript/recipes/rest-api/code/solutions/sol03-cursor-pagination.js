/** Solution to exercise 3. */
import Fastify from 'fastify';

const all = [1, 2, 3, 4, 5].map((id) => ({ id }));
const app = Fastify();
app.get('/items', {
  schema: { querystring: { type: 'object', properties: { after: { type: 'integer', default: 0 }, limit: { type: 'integer', default: 2 } } } },
}, async (req) => {
  const { after, limit } = req.query;
  const rest = all.filter((i) => i.id > after);
  const items = rest.slice(0, limit);
  return { items, next: rest.length > limit ? items.at(-1).id : null };
});

let after = 0;
const pages = [];
do {
  const page = (await app.inject(`/items?after=${after}`)).json();
  pages.push(page.items.map((i) => i.id));
  after = page.next;
} while (after !== null);
console.log(JSON.stringify(pages));
await app.close();
