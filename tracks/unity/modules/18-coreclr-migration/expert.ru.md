---
title: "Переход на CoreCLR: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Переход на CoreCLR: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## AssemblyLoadContext

CoreCLR не имеет AppDomain в прежнем смысле: пользовательский код перезагружают через выгружаемые контексты. Удерживать их могут статические события, потоки, таймеры, кэши и `GCHandle`.

## Сборщик мусора

Другой сборщик меняет профиль пауз и то, какие оптимизации окупаются: перемеряйте, а не переносите старые выводы.

## Зависимости

Проверьте сторонние плагины: им нужна поддержка новой среды.

## План перехода

Отдельная ветка, резервная копия, тесты, сборки всех платформ.

## Справочник

| Что проверить | Как |
|---|---|
| статические поля и события | анализатор, атрибуты |
| рефлексия по внутренним деталям Mono | Project Auditor |
| плагины | версии и заметки авторов |
| потоки и таймеры | остановка при выходе из Play |
| сериализация сохранений | тесты на старых данных |

## Подвохи

### Подвох 1. Расчёт на «чистый» старт

Значения из прошлого запуска живут дальше.

### Подвох 2. Подписка в статическом конструкторе

Повторно не выполнится: конструктор вызывается один раз.

### Подвох 3. Фоновый поток не остановлен

Удерживает старый код и мешает выгрузке.

## Чек-лист code review

- [ ] Статика сбрасывается
- [ ] События отписываются
- [ ] Фоновые задачи отменяются
- [ ] Плагины совместимы
- [ ] Тесты проходят без перезагрузки домена
- [ ] Есть план отката

## Вопросы с собеседований

**1. Что такое CoreCLR?**

<details><summary>Ответ</summary>

Runtime современного .NET.

</details>

**2. Что меняется для статики?**

<details><summary>Ответ</summary>

Сама не сбрасывается.

</details>

**3. Подвох: выполнится ли статический конструктор снова?**

<details><summary>Ответ</summary>

Нет, пока тип загружен.

</details>

**4. Что такое `AssemblyLoadContext`?**

<details><summary>Ответ</summary>

Изолированная загрузка сборок с возможной выгрузкой.

</details>

**5. Что мешает выгрузке?**

<details><summary>Ответ</summary>

Любая живая ссылка.

</details>

**6. Зачем `[AutoStaticsCleanup]`?**

<details><summary>Ответ</summary>

Автоматический сброс статики.

</details>

**7. Изменится ли GC?**

<details><summary>Ответ</summary>

Да, это сборщик .NET.

</details>

**8. Как подготовиться?**

<details><summary>Ответ</summary>

Отключить перезагрузку домена уже сейчас.

</details>

**9. Когда ожидается Unity 7?**

<details><summary>Ответ</summary>

По объявлению — начало 2027.

</details>

**10. Что проверить в плагинах?**

<details><summary>Ответ</summary>

Поддержку новой среды.

</details>

## Шпаргалка

```text
no domain reload: reset statics, unsubscribe, cancel threads
[AutoStaticsCleanup] / [NoAutoStaticsCleanup]
ALC unloads only when nothing references it
measure GC again
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)
