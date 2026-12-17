---
title: "03 · Автосохранение черновика"
lang: ru
track: react
kind: code-review
doc: task
slug: 03-draft-autosave
part: 3
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# 03 · Автосохранение черновика 🔴

🌐 **Русский** · [English](03-draft-autosave.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Редактор сохраняет черновик. Требования:

- Черновик сохраняется через 5 секунд после **последнего** изменения; `save` получает актуальный текст.
- Один и тот же текст дважды подряд не сохраняется.
- Надпись «Saved: N» показывает число сохранений.
- После удаления компонента ничего не сохраняется и таймеры не работают.

## Код

`draft-autosave.tsx`:

```typescript
import { useEffect, useState } from 'react';

export function Draft({ save }: { save: (text: string) => void }) {
  const [text, setText] = useState('');
  const [saved, setSaved] = useState(0);

  useEffect(() => {
    setInterval(() => {
      save(text);
      setSaved(saved + 1);
    }, 5000);
  }, []);

  return (
    <div>
      <textarea aria-label="Draft" value={text} onChange={(e) => setText(e.target.value)} />
      <p>Saved: {saved}</p>
    </div>
  );
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · блокер · таймер не очищается**

Эффект не возвращает функцию очистки. После удаления компонента интервал продолжает вызывать `save` и менять состояние несуществующего компонента, а в Strict Mode при разработке запускаются сразу два интервала. Сохрани идентификатор и очищай в `return`.

**Комментарий к PR:** «Блокер: утечка интервала, нужна очистка»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · важно · сохранение каждые 5 секунд, а не после паузы**

Интервал срабатывает независимо от того, менялся ли текст: один и тот же текст сохраняется снова и снова, а во время набора сохраняется середина фразы. По требованию нужна пауза после последнего изменения и сравнение с уже сохранённым.

**Комментарий к PR:** «Нужен debounce и сравнение с сохранённым»

</details>

<details><summary>Проблема 3</summary>

**Строка 9 · блокер · устаревшее замыкание**

Эффект с `[]` выполняется один раз, и таймер навсегда запоминает `text` и `saved` из **первого** рендера: всегда сохраняется пустая строка, а счётчик застревает на 1. Значения, которые читает эффект, перечисляются в зависимостях; для отложенного сохранения подходит `setTimeout`, который пересоздаётся при каждом изменении текста.

**Комментарий к PR:** «Блокер: всегда сохраняется пустой текст»

</details>

<details><summary>Проблема 4</summary>

**Строка 10 · важно · счётчик по устаревшему значению**

`saved + 1` берёт значение из замыкания. Если новое состояние зависит от предыдущего, используй функциональную форму: `setSaved((count) => count + 1)`.

**Комментарий к PR:** «Функциональное обновление состояния»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** `save` в зависимостях исправленного эффекта нужен. Если родитель передаёт новую функцию на каждый рендер, таймер будет перезапускаться — поэтому от родителя требуется стабильная функция (`useCallback`) или хранение `save` в ref.

</details>

<details><summary>Замечания вне счёта</summary>

Текст, ожидающий сохранения при закрытии страницы или удалении компонента, теряется; для редактора стоит сохранять и при уходе.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/draft-autosave.tsx](code/fixed/draft-autosave.tsx), [code/tests/draft-autosave.test.tsx](code/tests/draft-autosave.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run draft-autosave
```

</details>

<details><summary>Связанные материалы</summary>

- [Эффекты](../modules/06-effects/overview.ru.md)
- [Состояние и события](../modules/03-state-and-events/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Synchronizing with Effects](https://react.dev/learn/synchronizing-with-effects)
- [Updating state based on the previous state](https://react.dev/reference/react/useState#updating-state-based-on-the-previous-state)

</details>
