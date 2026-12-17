/**
 * Example: the order of try/catch/finally with return, and errors thrown from finally.
 *
 * Module: javascript/14-errors-and-debugging (advanced)
 * Run: node examples/ex02-try-catch-finally.js
 */

const log = [];
function run(fail) {
  try { log.push('try'); if (fail) throw new Error('boom'); return 'ok'; }
  catch (e) { log.push('catch ' + e.message); return 'recovered'; }
  finally { log.push('finally'); }
}
console.log(run(false), run(true), log.join(', '));

// a return in finally overrides everything, including a thrown error: avoid it
const swallowed = (() => { try { throw new Error('lost'); } finally { return 'finally wins'; } })();
console.log(swallowed);

// optional catch binding and rethrow of unknown errors
try { null.x; } catch { console.log('caught without a binding'); }
try {
  try { JSON.parse('{'); } catch (e) { if (!(e instanceof RangeError)) throw e; }
} catch (e) { console.log('rethrown:', e.name); }
