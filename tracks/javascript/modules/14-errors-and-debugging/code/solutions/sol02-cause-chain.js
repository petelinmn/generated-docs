/** Solution to exercise 2. */
class AppError extends Error { constructor(m, o) { super(m, o); this.name = this.constructor.name; } }
function parseConfig(text) { try { return JSON.parse(text); } catch (e) { throw new AppError('cannot parse config', { cause: e }); } }
try { parseConfig('{'); } catch (e) { const chain = []; for (let x = e; x; x = x.cause) chain.push(x.name); console.log(chain.join(' <- ')); }
