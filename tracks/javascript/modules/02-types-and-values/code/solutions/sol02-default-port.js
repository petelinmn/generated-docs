/** Solution to exercise 2: `??` keeps 0, `||` would not. */
const port = (cfg) => cfg.port ?? 3000;
console.log(port({ port: 0 }), port({}), port({ port: null }));
