/** Solution to exercise 1. */
const slugify = (s) => s.trim().toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '');
console.log(slugify('  Hello,  World!  JS '), slugify('---A--B---'));
