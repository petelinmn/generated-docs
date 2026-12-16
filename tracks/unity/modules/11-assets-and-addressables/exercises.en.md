---
title: "Exercises: assets and Addressables"
lang: en
track: unity
kind: module
doc: exercises
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
status: draft
updated: 2026-12-16
---

# Exercises: assets and Addressables

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Loading

Load a sprite and release it.

<details><summary>Hint</summary>

The handle.

</details>

<details><summary>Solution</summary>

```csharp
var handle = Addressables.LoadAssetAsync<Sprite>("ui/logo");
image.sprite = await handle.Task;
// OnDestroy
Addressables.Release(handle);
```

</details>

## 2. An error

Check a load failure.

<details><summary>Hint</summary>

Status.

</details>

<details><summary>Solution</summary>

```csharp
if (handle.Status != AsyncOperationStatus.Succeeded) ShowRetry();
```

</details>

## 3. Size

Learn the download volume.

<details><summary>Hint</summary>

`GetDownloadSizeAsync`.

</details>

<details><summary>Solution</summary>

```csharp
long bytes = await Addressables.GetDownloadSizeAsync("level2").Task;
```

</details>
