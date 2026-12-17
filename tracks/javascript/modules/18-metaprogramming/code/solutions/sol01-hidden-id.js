/** Solution to exercise 1. */
const ID = Symbol('id'); const user = { name: 'Ann', [ID]: 42 };
console.log(Object.keys(user), JSON.stringify(user), user[ID], Reflect.ownKeys(user).length);
