/** Solution to exercise 3. */
const isObj = (v) => v && typeof v === 'object' && !Array.isArray(v);
const merge = (a, b) => {
  const out = { ...a };
  for (const [k, v] of Object.entries(b)) out[k] = isObj(v) && isObj(a[k]) ? merge(a[k], v) : v;
  return out;
};

const defaults = { port: 3000, db: { host: 'localhost', password: '' } };
const cfg = [{ db: { host: 'db.internal' } }, { db: { password: 's3cret-pass' } }].reduce(merge, defaults);

const mask = (s) => s.slice(0, 2) + '***' + s.slice(-2);
console.log({ ...cfg, db: { ...cfg.db, password: mask(cfg.db.password) } });
console.log(defaults.db.password === '');
