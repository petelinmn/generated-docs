export let n = 0; // exported bindings are live: importers see later changes
export const inc = () => ++n;
