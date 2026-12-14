---
title: "MudBlazor — advanced"
lang: en
track: blazor
kind: library
doc: advanced
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Forms and validation

`MudForm` validates fields by the model's attributes if `For` is set on the field:

**Code:** [`Ex02_Form.razor`](code/Examples/Ex02_Form.razor)

```razor
<MudForm @ref="form">
    <MudTextField @bind-Value="model.Email" For="@(() => model.Email)" Label="Email" />
    <MudNumericField @bind-Value="model.Age" For="@(() => model.Age)" Label="Age" />
</MudForm>
<MudButton OnClick="SubmitAsync">Send</MudButton>
<p id="status">@status</p>

@code {
    private sealed class Model
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Range(18, 120)]
        public int Age { get; set; }
    }

    private readonly Model model = new();
    private MudForm form = default!;
    private string status = "";

    private async Task SubmitAsync()
    {
        await form.ValidateAsync();
        status = form.IsValid ? "sent" : $"errors: {form.Errors.Length}";
    }
}
```

`ValidateAsync` runs the validation, after which `IsValid` and `Errors` reflect the result. An ordinary `EditForm` with `DataAnnotationsValidator` also works with MudBlazor components.

## A table

**Code:** [`Ex03_Grid.razor`](code/Examples/Ex03_Grid.razor)

```razor
<MudDataGrid Items="Visible" SortMode="SortMode.Single">
    <ToolBarContent>
        <MudTextField @bind-Value="search" Placeholder="Search" Immediate="true" Class="search" />
    </ToolBarContent>
    <Columns>
        <PropertyColumn Property="p => p.Name" />
        <PropertyColumn Property="p => p.Price" Format="0.00" />
    </Columns>
    <PagerContent>
        <MudDataGridPager T="Product" />
    </PagerContent>
</MudDataGrid>

@code {
    public sealed record Product(string Name, decimal Price);

    private readonly List<Product> products =
        [.. Enumerable.Range(1, 30).Select(i => new Product($"Tea {i:00}", 2 + i % 7))];

    private string search = "";

    private IEnumerable<Product> Visible =>
        products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
}
```

`MudDataGrid` sorts, pages and can filter. In the example the search is done with its own `Visible` property; for large sets there is `ServerData`, which receives the page number and sorting.

## Dialogs and notifications

**Code:** [`Ex04_ConfirmDialog.razor`](code/Examples/Ex04_ConfirmDialog.razor), [`Ex04_Delete.razor`](code/Examples/Ex04_Delete.razor)

```razor
<MudDialog>
    <DialogContent>@Text</DialogContent>
    <DialogActions>
        <MudButton Class="cancel" OnClick="() => Dialog.Cancel()">Cancel</MudButton>
        <MudButton Class="ok" Color="Color.Error" OnClick="() => Dialog.Close(DialogResult.Ok(true))">Delete</MudButton>
    </DialogActions>
</MudDialog>

@code {
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public string Text { get; set; } = "";
}
```

```razor
@inject IDialogService Dialogs
@inject ISnackbar Snackbar

<MudButton Class="delete" OnClick="DeleteAsync">Delete</MudButton>
<p id="result">@result</p>

@code {
    private string result = "";

    private async Task DeleteAsync()
    {
        var parameters = new DialogParameters<Ex04_ConfirmDialog>
        {
            { d => d.Text, "Delete the order?" }
        };
        var dialog = await Dialogs.ShowAsync<Ex04_ConfirmDialog>("Confirm", parameters);
        var answer = await dialog.Result;

        result = answer is { Canceled: false } ? "deleted" : "kept";
        Snackbar.Add(result, Severity.Info);
    }
}
```

A dialog is an ordinary component inside `MudDialog`; the instance arrives as a cascading parameter, and the caller awaits `dialog.Result`.

## Best practices

- Wrap library components in your own if you configure them the same way in many places.
- Load large tables from the server.
- Update the version separately from other changes and read the list of breaking changes.

## Common mistakes

- `For` is not set, so the model attributes are ignored.
- Checking `IsValid` without `ValidateAsync` on submit.
- A dialog is opened but there is no `MudDialogProvider`.

## Related materials

- [Expert](expert.en.md)
- [Blazor forms](../../modules/07-forms-and-validation/overview.en.md)

## Sources

- [MudForm](https://mudblazor.com/components/form)
- [MudDataGrid](https://mudblazor.com/components/datagrid)
- [MudDialog](https://mudblazor.com/components/dialog)
