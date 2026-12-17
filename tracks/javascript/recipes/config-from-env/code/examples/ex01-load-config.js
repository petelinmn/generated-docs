/**
 * Example: reading process.env by hand: defaults and the silent NaN problem.
 *
 * Recipe: javascript/config-from-env (basics)
 * Run: node examples/ex01-load-config.js
 */

function loadConfig(env = process.env) {
  return {
    port: Number(env.PORT ?? 3000),
    debug: (env.DEBUG ?? 'false') === 'true',
    dbUrl: env.DATABASE_URL ?? 'sqlite:./dev.db',
  };
}

console.log(loadConfig({}));
console.log(loadConfig({ PORT: '8080', DEBUG: 'true' }));
console.log(loadConfig({ PORT: 'oops' })); // NaN slips through silently
