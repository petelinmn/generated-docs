export * from './math.js'; // `export *` does not re-export the default
export * from './text.js';
export { default as Counter } from './math.js';
