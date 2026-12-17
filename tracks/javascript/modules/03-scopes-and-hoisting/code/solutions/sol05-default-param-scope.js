/** Solution to exercise 5(b): prints 1. */
console.log(((a, b = () => a) => { var a = 2; return b(); })(1));
