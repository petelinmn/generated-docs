/** Solution to exercise 5. */
const text = 'e\u0301😀👨‍👩‍👧'; // e + combining accent, emoji, family (ZWJ sequence)
const seg = new Intl.Segmenter('en', { granularity: 'grapheme' });
console.log(text.length, [...text].length, [...seg.segment(text)].length, text.normalize().length);
const a = 'caf\u00e9', b = 'cafe\u0301';
console.log(a === b, a.normalize() === b.normalize(), a.localeCompare(b));
