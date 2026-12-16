---
title: "Производительность: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Сборщик мусора в Unity

Сейчас (Mono и IL2CPP) используется консервативный сборщик Boehm с инкрементальным режимом: работа размазывается по кадрам. Переход на CoreCLR меняет сборщик — см. [модуль 18](../18-coreclr-migration/overview.ru.md).

> ⚠️ Проверить: поведение GC зависит от версии и платформы.

## Размазывание работы

Обновляйте не всё каждый кадр: по кругу, по расстоянию, по событию.

## Инструменты

Profiler, Profile Analyzer, Memory Profiler, Frame Debugger; свои участки отмечают `ProfilerMarker`.

## Справочник

| Проблема | Приём |
|---|---|
| частое создание объектов | пул |
| много `Update` | менеджер, события |
| строки в UI | обновлять по изменению |
| много вызовов отрисовки | batching, instancing |
| тяжёлые расчёты | jobs и Burst |

## Подвохи

### Подвох 1. Оптимизация по редактору

Редактор добавляет накладные расходы: мерьте сборку.

### Подвох 2. Пул без сброса состояния

Пуля летит со старой скоростью.

### Подвох 3. `GC.Collect` «на всякий случай»

Долгая пауза в неудачный момент; уместен лишь на экране загрузки.

## Чек-лист code review

- [ ] Сначала профиль
- [ ] Нет выделений в горячем цикле
- [ ] Частые объекты в пуле
- [ ] Замеры на устройстве
- [ ] Буферы переиспользуются
- [ ] Бюджет кадра задан

## Пример code review 1: Стрельба

**Было:**

```csharp
void Update()
{
    var hits = Physics.OverlapSphere(transform.position, radius);
    var target = hits.Where(h => h.CompareTag("Enemy"))
                     .OrderBy(h => (h.transform.position - transform.position).magnitude)
                     .FirstOrDefault();
    if (target != null) Instantiate(bulletPrefab, transform.position, Quaternion.identity);
}
```

**Замечания:**

1. Новый массив и LINQ каждый кадр.
2. `magnitude` извлекает корень, хотя нужно лишь сравнение.
3. Пуля создаётся каждый кадр без перезарядки и без пула.

**Стало:**

```csharp
private readonly Collider[] _hits = new Collider[32];

void Update()
{
    if (!_cooldown.TryUse(Time.time)) return;
    int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hits, enemyMask);
    Collider target = null;
    var best = float.MaxValue;
    for (var i = 0; i < count; i++)
    {
        var d = (_hits[i].transform.position - transform.position).sqrMagnitude;
        if (d < best) { best = d; target = _hits[i]; }
    }
    if (target != null) _pool.Get().Launch(transform.position, target.transform);
}
```

## Вопросы с собеседований

**1. Бюджет кадра на 60 fps?**

<details><summary>Ответ</summary>

Около 16,7 мс.

</details>

**2. С чего начинать?**

<details><summary>Ответ</summary>

С профиля.

</details>

**3. Что такое GC spike?**

<details><summary>Ответ</summary>

Пауза из-за сборки мусора.

</details>

**4. Зачем пул?**

<details><summary>Ответ</summary>

Не создавать и не удалять постоянно.

</details>

**5. Подвох: медленно в редакторе — медленно в игре?**

<details><summary>Ответ</summary>

Не обязательно.

</details>

**6. `sqrMagnitude` зачем?**

<details><summary>Ответ</summary>

Сравнение без корня.

</details>

**7. Где искать выделения?**

<details><summary>Ответ</summary>

Колонка GC Alloc в Profiler.

</details>

**8. Что такое incremental GC?**

<details><summary>Ответ</summary>

Сборка по частям.

</details>

**9. CPU или GPU?**

<details><summary>Ответ</summary>

Сравнить времена в Profiler.

</details>

**10. Как снизить стоимость тысяч `Update`?**

<details><summary>Ответ</summary>

Один менеджер.

</details>

## Шпаргалка

```text
budget 16.7 ms at 60 fps
profile first, on device
no allocations in hot loops; pool frequent objects
NonAlloc APIs, sqrMagnitude
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
