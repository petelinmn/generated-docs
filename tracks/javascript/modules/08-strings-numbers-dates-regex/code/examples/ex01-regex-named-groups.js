/**
 * Example: parsing log lines with named groups, a slug, replaceAll with a function.
 *
 * Module: javascript/08-strings-numbers-dates-regex (basics)
 * Run: node examples/ex01-regex-named-groups.js
 */

const parse = (line) =>
  line.match(/^(?<date>\d{4}-\d{2}-\d{2}) (?<level>[A-Z]+) \[(?<tag>\w+)\] (?<msg>.*)$/)?.groups;
console.log({ ...parse('2024-05-17 ERROR [db] Connection lost') }, parse('garbage'));

const slugify = (s) => s.trim().toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '');
console.log(slugify('  Hello,  World!  JS '), slugify('---A--B---'));

console.log('2024-05-17'.replace(/(?<y>\d+)-(?<m>\d+)-(?<d>\d+)/, '$<d>.$<m>.$<y>'));
console.log('a1b22c333'.replaceAll(/\d+/g, (n) => `<${n.length}>`));
