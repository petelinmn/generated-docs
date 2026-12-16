---
title: "Упражнения: gameObject и компоненты"
lang: ru
track: unity
kind: module
doc: exercises
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
status: draft
updated: 2026-12-16
---

# Упражнения: gameObject и компоненты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Здоровье

Напишите компонент `Health` с уроном и удалением.

<details><summary>Подсказка</summary>

Поле и метод.

</details>

<details><summary>Решение</summary>

```csharp
public class Health : MonoBehaviour
{
    [SerializeField] private int points = 100;

    public void Damage(int amount)
    {
        points -= amount;
        if (points <= 0) Destroy(gameObject);
    }
}
```

</details>

## 2. Урон при касании

Нанесите урон, если у объекта есть `Health`.

<details><summary>Подсказка</summary>

`TryGetComponent`.

</details>

<details><summary>Решение</summary>

```csharp
void OnTriggerEnter(Collider other)
{
    if (other.TryGetComponent(out Health health)) health.Damage(10);
}
```

</details>

## 3. Отсоединение

Как отцепить объект, сохранив мировое положение?

<details><summary>Подсказка</summary>

`SetParent`.

</details>

<details><summary>Решение</summary>

```csharp
transform.SetParent(null, worldPositionStays: true);
```

</details>
