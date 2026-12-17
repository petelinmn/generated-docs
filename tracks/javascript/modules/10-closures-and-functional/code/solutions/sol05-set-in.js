/** Solution to exercise 5. */
const setIn = (obj, [k, ...rest], v) => ({ ...obj, [k]: rest.length ? setIn(obj[k] ?? {}, rest, v) : v });
const state = { user: { name: 'A', tags: ['x'] }, theme: { dark: false } };
const next = setIn(state, ['user', 'name'], 'B');
console.log(next.user.name, state.user.name, next.theme === state.theme, next.user.tags === state.user.tags, next === state);
