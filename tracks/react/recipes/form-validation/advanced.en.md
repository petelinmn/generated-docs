---
title: "Form validation: production"
lang: en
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

# Form validation: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## In a component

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

## Rules

- The server always validates: client validation is convenience, not protection.
- Show server errors in the same places.
- Do not complain while the user types; validate on blur or submit.
- Tie the error to the field (`aria-describedby`, `aria-invalid`) and focus the first invalid one.
- Do not clear fields after an error.

For large forms there is React Hook Form and similar; for submission, [actions](../../modules/13-actions/overview.en.md).

## Sources

- [form](https://react.dev/reference/react-dom/components/form)
- [Zod error formatting](https://zod.dev/error-formatting)
