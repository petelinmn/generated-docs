/** Solution to exercise 5. */
const log = [];
function run(fail) { try { log.push('try'); if (fail) throw new Error('boom'); return 'ok'; } catch (e) { log.push('catch ' + e.message); return 'recovered'; } finally { log.push('finally'); } }
console.log(run(false), run(true), log.join(', '));
