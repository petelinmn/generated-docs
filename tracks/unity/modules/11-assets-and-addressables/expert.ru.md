---
title: "Ассеты и Addressables: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ассеты и Addressables: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## AssetBundles

Addressables построен поверх AssetBundles и ведёт каталог «адрес → бандл». Удалённый каталог позволяет обновить контент без новой версии приложения (без нового кода).

## Память

Бандл выгружается, когда освобождены все ассеты из него. Для анализа есть Memory Profiler и отчёты сборки.

> ⚠️ Проверить: версия пакета Addressables и названия отчётов зависят от версии Unity.

## Справочник

| API | Назначение |
|---|---|
| `LoadAssetAsync<T>(key)` | загрузить ассет |
| `InstantiateAsync(key)` | загрузить и создать |
| `Release(handle)` | освободить |
| `DownloadDependenciesAsync` | скачать заранее |
| `GetDownloadSizeAsync` | сколько скачивать |

## Подвохи

### Подвох 1. Всё в `Resources/`

Долгий старт и огромная сборка.

### Подвох 2. Нет `Release`

Утечка памяти.

### Подвох 3. Ошибки загрузки не проверяют

Без сети объект просто не появляется.

## Чек-лист code review

- [ ] Настройки импорта под платформы
- [ ] Нет лишнего в `Resources`
- [ ] Каждой загрузке освобождение
- [ ] Статус и ошибки проверяются
- [ ] Нет дублей зависимостей в бандлах
- [ ] Размер загрузки показывается игроку

## Вопросы с собеседований

**1. Чем плох `Resources`?**

<details><summary>Ответ</summary>

Всё в сборке и индексируется при старте.

</details>

**2. Что даёт Addressables?**

<details><summary>Ответ</summary>

Загрузку по адресу и обновление контента.

</details>

**3. Подвох: `Release` одного из двух пользователей выгрузит ассет?**

<details><summary>Ответ</summary>

Нет, счётчик ещё не ноль.

</details>

**4. Что такое бандл?**

<details><summary>Ответ</summary>

Архив ассетов.

</details>

**5. Почему дублируются ассеты?**

<details><summary>Ответ</summary>

Общая зависимость не вынесена в группу.

</details>

**6. Можно ли обновить код через Addressables?**

<details><summary>Ответ</summary>

Нет, только контент.

</details>

**7. Что влияет на размер текстур в памяти?**

<details><summary>Ответ</summary>

Разрешение, формат сжатия, mipmap.

</details>

**8. Зачем `AssetReference`?**

<details><summary>Ответ</summary>

Ссылка без немедленной загрузки.

</details>

**9. Как узнать, что занимает память?**

<details><summary>Ответ</summary>

Memory Profiler.

</details>

**10. Что проверить после загрузки?**

<details><summary>Ответ</summary>

Статус операции.

</details>

## Шпаргалка

```text
import settings decide size and memory
Addressables: load by key, release every handle
reference counting unloads at zero
group by what loads together
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
