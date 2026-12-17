/** Solution to exercise 2: ESM has no `require`, but has top-level `await`. */
console.log(typeof require);
console.log(await Promise.resolve('ok'));
