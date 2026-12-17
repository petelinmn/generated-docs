/** Solution to exercise 1. */
const { id, user: { name }, tags: [first, ...others], role = 'guest' } =
  { id: 1, user: { name: 'Ann' }, tags: ['a', 'b', 'c'] };
console.log(id, name, first, others, role);
