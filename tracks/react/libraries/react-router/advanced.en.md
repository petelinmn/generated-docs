---
title: "React Router: advanced"
lang: en
track: react
kind: library
doc: advanced
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Loaders and actions

A `loader` fetches data before the route shows, an `action` handles a form submission:

```tsx
const users: Record<string, string> = { '1': 'Ann' };

function User() {
  const data = useLoaderData() as { name: string };
  const result = useActionData() as { error?: string } | undefined;
  return (
    <>
      <h1>{data.name}</h1>
      <Form method="post"><input name="name" aria-label="name" /><button>save</button></Form>
      {result?.error && <p>{result.error}</p>}
    </>
  );
}

const route = {
  path: 'users/:id',
  Component: User,
  loader: async ({ params }: { params: Record<string, string | undefined> }) => {
    const name = users[params.id!];
    if (!name) throw new Response('no user', { status: 404 });
    return { name };
  },
  action: async ({ request, params }: { request: Request; params: Record<string, string | undefined> }) => {
    const name = String((await request.formData()).get('name'));
    if (!name) return { error: 'required' };
    users[params.id!] = name;
    return null;
  },
};
```

After **every** action the loader data is revalidated, even when the action returned a validation error. So after saving, the screen shows the new name with no manual refresh.

## Navigation and redirects

`useNavigation().state` is `loading` while the next route loads. `redirect('/users/1')` from a loader or action goes to a new address.

## Errors

A thrown `Response` or exception renders the nearest `ErrorBoundary`; `useRouteError()` gives `status` and `data`. The layout above stays.

```tsx
function RouteError() {
  const error = useRouteError() as { status?: number; data?: string };
  return <p>error {error.status} {error.data}</p>;   // error 404 no user
}
// { path: 'users/:id', Component: User, ErrorBoundary: RouteError, loader, action }
```

## useFetcher

`useFetcher` calls a loader or action **without navigating**: a favourite button, autocomplete.

## Best practices

- Keep filter parameters in the URL (`useSearchParams`).
- Check permissions and data on the server: a client loader is no protection.

## Common mistakes

- ❌ Fetching in `useEffect` where a loader fits.
- ❌ Trusting `params` without checking.

## Related materials

- [Actions in React](../../modules/13-actions/overview.en.md)
- [Form validation](../../recipes/form-validation/overview.en.md)

## Sources

- [Data Loading](https://reactrouter.com/start/data/data-loading)
- [Actions](https://reactrouter.com/start/data/actions)
