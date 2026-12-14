---
title: "Упражнения: безопасность Blazor"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: безопасность Blazor

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Локальный адрес возврата

**Задача:** метод возвращает переданный адрес, только если он ведёт внутрь приложения, иначе `/`.

**Ожидаемый результат:** `/orders?page=2` сохраняется; `//evil.example` и `https://evil.example` дают `/`.

<details><summary>Подсказка</summary>

Второй символ не должен быть `/` или `\`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

public static class S01_ReturnUrl
{
    public static string Local(string? returnUrl)
    {
        // A local path starts with exactly one slash: "//host" and "/\host" lead elsewhere.
        var local = returnUrl is ['/', ..]
                    && !(returnUrl is [_, '/' or '\\', ..])
                    && !returnUrl.Any(char.IsControl);
        return local ? returnUrl! : "/";
    }
}
```

Файл: [`S01_ReturnUrl.cs`](code/Solutions/S01_ReturnUrl.cs).

</details>

## 2. 🟡 Ограничение частоты

**Задача:** не больше N вызовов за заданный промежуток в пределах circuit-а.

**Ожидаемый результат:** при пределе 2 третий вызов отклоняется.

<details><summary>Подсказка</summary>

Очередь времён вызовов и `TimeProvider`.

</details>

<details><summary>Решение</summary>

```csharp
namespace Solutions;

// Register as scoped: one counter per circuit.
public sealed class S02_ActionLimit(TimeProvider time, int limit, TimeSpan window)
{
    private readonly Queue<DateTimeOffset> calls = new();

    public bool TryAcquire()
    {
        var now = time.GetUtcNow();
        while (calls.TryPeek(out var first) && now - first >= window)
        {
            calls.Dequeue();
        }
        if (calls.Count >= limit)
        {
            return false;
        }
        calls.Enqueue(now);
        return true;
    }
}
```

Файл: [`S02_ActionLimit.cs`](code/Solutions/S02_ActionLimit.cs).

</details>

## 3. 🟡 Удалить только своё

**Задача:** список документов с кнопками удаления; чужой документ не удаляется.

**Ожидаемый результат:** для пользователя `alice` удаление документа `bob` даёт `not allowed`.

<details><summary>Подсказка</summary>

Пользователя берите из каскадного `Task<AuthenticationState>`, проверку оставьте в сервисе.

</details>

<details><summary>Решение</summary>

```razor
@inject Examples.Ex03_DocumentService Service

<ul>
    @foreach (var document in Service.All)
    {
        <li @key="document.Id">
            @document.Title
            <button id="delete-@document.Id" @onclick="() => DeleteAsync(document.Id)">delete</button>
        </li>
    }
</ul>
<p id="message">@message</p>

@code {
    [CascadingParameter] private Task<AuthenticationState> Authentication { get; set; } = default!;

    private string message = "";

    private async Task DeleteAsync(int id)
    {
        var state = await Authentication;
        message = Service.Delete(id, state.User) ? "deleted" : "not allowed";
    }
}
```

Файл: [`S03_Documents.razor`](code/Solutions/S03_Documents.razor).

</details>
