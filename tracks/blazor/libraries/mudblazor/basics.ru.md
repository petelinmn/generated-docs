---
title: "MudBlazor — базовая теория"
lang: ru
track: blazor
kind: library
doc: basics
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [компоненты](../../modules/02-components-and-razor/basics.ru.md), [режимы рендеринга](../../modules/08-render-modes/basics.ru.md).

## Зачем это нужно

Делать поле с плавающей подписью, диалог и таблицу с нуля долго. Библиотека даёт их готовыми и в одном стиле.

## Установка

```bash
dotnet add package MudBlazor
```

```csharp
builder.Services.AddMudServices();
```

В `App.razor` подключают стиль и скрипт:

```razor
<link href="@Assets["_content/MudBlazor/MudBlazor.min.css"]" rel="stylesheet" />
<script src="@Assets["_content/MudBlazor/MudBlazor.min.js"]"></script>
```

и делают интерактивными `HeadOutlet` и `Routes`. Провайдеры ставят в layout:

**Код:** [`Ex05_Layout.razor`](code/Examples/Ex05_Layout.razor)

```razor
@inherits LayoutComponentBase

<MudThemeProvider Theme="theme" />
<MudPopoverProvider />
<MudDialogProvider />
<MudSnackbarProvider />

<MudLayout>
    <MudAppBar>
        <MudText Typo="Typo.h6">Tea shop</MudText>
    </MudAppBar>
    <MudMainContent>
        <MudContainer Class="mt-4">@Body</MudContainer>
    </MudMainContent>
</MudLayout>

@code {
    private readonly MudTheme theme = new()
    {
        // The app bar has a colour of its own, it does not follow Primary.
        PaletteLight = new PaletteLight { Primary = "#2e7d32", AppbarBackground = "#2e7d32" }
    };
}
```

## Поля и кнопки

**Код:** [`Ex01_Basic.razor`](code/Examples/Ex01_Basic.razor)

```razor
<MudPaper Class="pa-4">
    <MudTextField @bind-Value="name" Label="Name" Immediate="true" />
    <MudCheckBox T="bool" @bind-Value="loud" Label="Loud" />
    <MudButton Variant="Variant.Filled" Color="Color.Primary" OnClick="Greet">Greet</MudButton>
    <MudText Class="greeting">@greeting</MudText>
</MudPaper>

@code {
    private string name = "";
    private bool loud;
    private string greeting = "";

    private void Greet() => greeting = loud ? $"HELLO, {name.ToUpperInvariant()}!" : $"Hello, {name}";
}
```

`@bind-Value` связывает значение; `Immediate="true"` обновляет его при каждом нажатии клавиши, а не после ухода из поля.

## Ошибки новичка

- Забыть провайдеры: диалоги и выпадающие списки не появляются.
- Не подключить CSS или JavaScript библиотеки.
- Оставить layout статическим при постраничной интерактивности.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [MudBlazor: installation](https://mudblazor.com/getting-started/installation)
- [MudBlazor: usage](https://mudblazor.com/getting-started/usage)
