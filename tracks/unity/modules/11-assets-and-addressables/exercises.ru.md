---
title: "Упражнения: ассеты и Addressables"
lang: ru
track: unity
kind: module
doc: exercises
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
status: draft
updated: 2026-12-16
---

# Упражнения: ассеты и Addressables

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Загрузка

Загрузите спрайт и освободите.

<details><summary>Подсказка</summary>

Handle.

</details>

<details><summary>Решение</summary>

```csharp
var handle = Addressables.LoadAssetAsync<Sprite>("ui/logo");
image.sprite = await handle.Task;
// OnDestroy
Addressables.Release(handle);
```

</details>

## 2. Ошибка

Проверьте неудачу загрузки.

<details><summary>Подсказка</summary>

Status.

</details>

<details><summary>Решение</summary>

```csharp
if (handle.Status != AsyncOperationStatus.Succeeded) ShowRetry();
```

</details>

## 3. Размер

Узнайте объём скачивания.

<details><summary>Подсказка</summary>

`GetDownloadSizeAsync`.

</details>

<details><summary>Решение</summary>

```csharp
long bytes = await Addressables.GetDownloadSizeAsync("level2").Task;
```

</details>
