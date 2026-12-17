/** Solution to exercise 4. */
const money = (cents) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(cents / 100);
const mask = (card) => card.slice(-4).padStart(card.length, '*');
console.log(money(123450), money(5), mask('4111111111111111'));
