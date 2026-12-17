/** Solution to exercise 1. */
function readPort(env) {
  const n = Number(env.PORT ?? 3000);
  if (!Number.isInteger(n) || n < 1 || n > 65535) throw new Error('invalid PORT');
  return n;
}

console.log(readPort({}), readPort({ PORT: '8080' }));
try {
  readPort({ PORT: 'oops' });
} catch (e) {
  console.log(e.message);
}
