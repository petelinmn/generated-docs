/**
 * Example: three lengths of one string, normalization and Intl formatting.
 *
 * Module: javascript/08-strings-numbers-dates-regex (expert)
 * Run: node examples/ex03-unicode-length-and-intl.js
 */

const text = 'e\u0301😀👨‍👩‍👧'; // e + combining accent, emoji, family (ZWJ sequence)
const seg = new Intl.Segmenter('en', { granularity: 'grapheme' });
console.log(text.length, [...text].length, [...seg.segment(text)].length, text.normalize().length);

const a = 'caf\u00e9';
const b = 'cafe\u0301';
console.log(a === b, a.normalize() === b.normalize(), a.localeCompare(b));

const money = (cents) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(cents / 100);
const mask = (card) => card.slice(-4).padStart(card.length, '*');
console.log(money(123450), money(5), mask('4111111111111111'));
console.log(0.1 + 0.2, (0.1 + 0.2).toFixed(2), Number.MAX_SAFE_INTEGER + 2, 2n ** 64n);
