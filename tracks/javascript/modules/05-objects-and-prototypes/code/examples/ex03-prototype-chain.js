/**
 * Example: inheritance without classes: Object.create, the prototype chain, own vs inherited properties.
 *
 * Module: javascript/05-objects-and-prototypes (expert)
 * Run: node examples/ex03-prototype-chain.js
 */

const animal = { speak() { return `${this.name} makes a sound`; } };
const dog = Object.create(animal);
dog.name = 'Rex';
dog.speak = function () { return animal.speak.call(this) + ' (woof)'; };

console.log(dog.speak());
console.log('prototype is animal:', Object.getPrototypeOf(dog) === animal);
console.log('own keys:', Object.keys(dog), '| speak is own on a fresh object:', Object.hasOwn(Object.create(animal), 'speak'));

let depth = 0;
for (let p = dog; p; p = Object.getPrototypeOf(p)) depth++;
console.log('chain length:', depth, '(dog, animal, Object.prototype)');
