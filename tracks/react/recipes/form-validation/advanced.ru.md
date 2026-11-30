---
title: "Проверка форм: для production"
lang: ru
track: react
kind: recipe
doc: advanced
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Проверка форм: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## В компоненте

```tsx
function SignUp() {
  const [errors, setErrors] = useState<Record<string, string[] | undefined>>({});
  function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const result = Schema.safeParse(Object.fromEntries(new FormData(event.currentTarget)));
    setErrors(result.success ? {} : z.flattenError(result.error).fieldErrors);
  }
  return (
    <form onSubmit={submit} noValidate>
      <label>Email <input name="email" aria-invalid={!!errors.email} aria-describedby="email-error" /></label>
      <p id="email-error">{errors.email?.[0]}</p>
      <label>Age <input name="age" inputMode="numeric" aria-invalid={!!errors.age} /></label>
      <p>{errors.age?.[0]}</p>
      <button>sign up</button>
    </form>
  );
}
```

## Правила

- Сервер проверяет всегда: клиентская проверка — удобство, не защита.
- Серверные ошибки показывайте в тех же местах.
- Не ругайте во время набора; проверяйте при уходе с поля или отправке.
- Связывайте ошибку с полем (`aria-describedby`, `aria-invalid`) и переводите фокус на первое ошибочное.
- Не очищайте поля после ошибки.

Для больших форм есть React Hook Form и аналоги; для отправки — [actions](../../modules/13-actions/overview.ru.md).

## Источники

- [form](https://react.dev/reference/react-dom/components/form)
- [Zod error formatting](https://zod.dev/error-formatting)
