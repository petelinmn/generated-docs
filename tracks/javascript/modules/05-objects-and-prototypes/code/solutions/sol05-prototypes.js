/** Solution to exercise 5. */
const animal = { speak() { return `${this.name} makes a sound`; } };
const dog = Object.create(animal);
dog.name = 'Rex';
dog.speak = function () { return animal.speak.call(this) + ' (woof)'; };
console.log(dog.speak(), Object.getPrototypeOf(dog) === animal, Object.hasOwn(Object.create(animal), 'speak'));
