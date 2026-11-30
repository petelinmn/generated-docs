---
title: "Загрузка данных: минимальное решение"
lang: ru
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

# Загрузка данных: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../../modules/06-effects/basics.ru.md) · **Время:** ~1 ч

Загрузка должна показывать три состояния и не позволять старому ответу перезаписать новый.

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

- Очистка эффекта отменяет предыдущий запрос, когда `id` меняется. В проверке: первый запрос отвечал медленнее второго, но на экране остался второй, а первый завершился `AbortError`.
- `fetch` не отклоняется на 404 и 500: проверяйте `r.ok`.

## Связанные материалы

- [Эффекты](../../modules/06-effects/overview.ru.md)

## Источники

- [Fetching data with Effects](https://react.dev/reference/react/useEffect#fetching-data-with-effects)
- [You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect)
