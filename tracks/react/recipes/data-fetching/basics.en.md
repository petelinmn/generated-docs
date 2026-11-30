---
title: "Data fetching: the minimal solution"
lang: en
track: react
kind: recipe
doc: basics
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Data fetching: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../../modules/06-effects/basics.en.md) · **Time:** ~1 h

Loading must show three states and must not let an old response overwrite a newer one.

```tsx
type State<T> = { status: 'loading' } | { status: 'ok'; data: T } | { status: 'error' };

function useUser(id: number) {
  const [state, setState] = useState<State<string>>({ status: 'loading' });
  useEffect(() => {
    const controller = new AbortController();
    setState({ status: 'loading' });
    fetch(`/api/users/${id}`, { signal: controller.signal })
      .then((r) => { if (!r.ok) throw new Error(String(r.status)); return r.text(); })
      .then((data) => setState({ status: 'ok', data }))
      .catch((e) => { if (e.name !== 'AbortError') setState({ status: 'error' }); });
    return () => controller.abort();
  }, [id]);
  return state;
}
```

- The effect cleanup aborts the previous request when `id` changes. In the check the first request was slower than the second, yet the second stayed on screen and the first ended with `AbortError`.
- `fetch` does not reject on 404 or 500: check `r.ok`.

## Related materials

- [Effects](../../modules/06-effects/overview.en.md)

## Sources

- [Fetching data with Effects](https://react.dev/reference/react/useEffect#fetching-data-with-effects)
- [You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect)
