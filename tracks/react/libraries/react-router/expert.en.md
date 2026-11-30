---
title: "React Router: expert"
lang: en
track: react
kind: library
doc: expert
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# React Router: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Testing with a memory router

`createMemoryRouter(routes, { initialEntries: ['/'] })` leaves the address bar alone; `router.navigate(path)` and `router.state.location` drive and check it.

## Reference

| What | API |
|---|---|
| route object | `path`, `index`, `children`, `Component`/`element`, `loader`, `action`, `ErrorBoundary`, `shouldRevalidate`, `lazy`, `handle`, `middleware` |
| segments | `:id`, `*` (the rest), a pathless route as a shared layout |
| hooks | `useParams`, `useSearchParams`, `useLocation`, `useNavigate`, `useNavigation`, `useLoaderData`, `useActionData`, `useFetcher`, `useSubmit`, `useRouteError` |
| components | `Link`, `NavLink`, `Form`, `Outlet` |

## Upgrading from v7

`react-router-dom` is removed; the former future flags are the default; in `meta` and `useMatches` the `data` field became `loaderData`.

## Gotchas

- All loaders of a page rerun after an action; limit this with `shouldRevalidate`.
- Nested route loaders run in parallel, so a child cannot directly await the parent's result.
- A thrown `Response` is an error, a `redirect` is a navigation.
- Client routes need the server to serve `index.html` for any path.

## Interview questions

**1. Why is a loader better than `useEffect`?**

<details><summary>Answer</summary>

Data loads on navigation, in parallel, with no render waterfall and no races in the component.

</details>

**2. What happens after an action?**

<details><summary>Answer</summary>

Loader data is reloaded.

</details>

**3. `useFetcher` versus `Form`?**

<details><summary>Answer</summary>

No URL or history change.

</details>

**4. How do you show a 404 for a missing record?**

<details><summary>Answer</summary>

Throw a `Response` with a status and handle it in an `ErrorBoundary`.

</details>

**5. Trick: does a check in a loader protect data?**

<details><summary>Answer</summary>

No, the client can be bypassed.

</details>

## Cheat sheet

`createBrowserRouter`, `RouterProvider`, `loader`, `action`, `Outlet`.

## Related materials

- [Server rendering](../../modules/14-server-rendering/overview.en.md)

## Sources

- [Upgrading from v7](https://reactrouter.com/upgrading/v7)
- [Route Object](https://reactrouter.com/start/data/route-object)
- [Error Boundaries](https://reactrouter.com/how-to/error-boundary)
