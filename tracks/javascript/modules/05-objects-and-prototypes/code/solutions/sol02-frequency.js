/** Solution to exercise 2. */
const freq = {};
for (const ch of 'abracadabra') freq[ch] = (freq[ch] ?? 0) + 1;
console.log(Object.entries(freq).sort((a, b) => b[1] - a[1]));
