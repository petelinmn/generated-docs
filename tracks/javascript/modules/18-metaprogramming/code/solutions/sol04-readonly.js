/** Solution to exercise 4. */
const readonly = (obj) => new Proxy(obj, { set() { throw new TypeError('read-only'); }, deleteProperty() { throw new TypeError('read-only'); } });
const cfg = readonly({ port: 80 }); console.log(cfg.port);
try { cfg.port = 1; } catch (e) { console.log(e.message); }
try { delete cfg.port; } catch (e) { console.log(e.message); }
