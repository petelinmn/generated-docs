export function debounce(fn, ms) { let t; return (...a) => { clearTimeout(t); t = setTimeout(() => fn(...a), ms); }; }
export async function retry(fn, times) { for (let i = 0; ; i++) { try { return await fn(); } catch (e) { if (i >= times) throw e; } } }
export function slugify(s) { return s.trim().toLowerCase().replace(/\s+/g, '-'); }
