---
title: "Редактор и проект: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Редактор и проект: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Импорт

Исходный файл (`.png`, `.fbx`) остаётся в `Assets/`, а редактор строит из него внутреннее представление в `Library/` с настройками из `.meta`. Удалённый `Library/` пересоздаётся при открытии проекта, но это долго.

## Пакеты

`Packages/manifest.json` перечисляет зависимости, `packages-lock.json` фиксирует версии. Встроенные пакеты (в 6.x к ним относится Input System) имеют версию редактора.

## Fast Enter Play Mode

В новых проектах Unity 6.7 вход в Play по умолчанию не перезагружает домен: статические поля сами не сбрасываются (см. [жизненный цикл](../03-scripting-and-lifecycle/expert.ru.md)).

## Справочник

| Тип ассета | Расширение |
|---|---|
| сцена | `.unity` |
| префаб | `.prefab` |
| материал | `.mat` |
| скрипт | `.cs` |
| сборка | `.asmdef` |

**Assembly definition** делит скрипты на сборки: меньше перекомпиляции и явные зависимости.

## Подвохи

### Подвох 1. Переместили файл в проводнике без `.meta`

GUID меняется, ссылки становятся `Missing`.

### Подвох 2. Настраивали объект в Play

После остановки всё откатится.

### Подвох 3. `Library/` в репозитории

Огромный репозиторий и постоянные конфликты.

## Чек-лист code review

- [ ] `.meta` закоммичен вместе с файлом
- [ ] `Library/` и `Temp/` игнорируются
- [ ] Force Text включён
- [ ] Крупные бинарники в LFS
- [ ] Версия редактора зафиксирована для команды
- [ ] Пустых ссылок `Missing` нет

## Вопросы с собеседований

**1. Что такое `.meta`?**

<details><summary>Ответ</summary>

Файл с GUID и настройками импорта ассета.

</details>

**2. Что коммитить?**

<details><summary>Ответ</summary>

`Assets`, `Packages`, `ProjectSettings`.

</details>

**3. Что не коммитить?**

<details><summary>Ответ</summary>

`Library`, `Temp`, `Logs`, `UserSettings`.

</details>

**4. Подвох: можно ли удалить `Library`?**

<details><summary>Ответ</summary>

Да, пересоздастся при следующем открытии.

</details>

**5. Почему ссылки ломаются при перемещении?**

<details><summary>Ответ</summary>

Потерян `.meta` — новый GUID.

</details>

**6. Зачем Force Text?**

<details><summary>Ответ</summary>

Сравнение и слияние файлов.

</details>

**7. Что такое префаб?**

<details><summary>Ответ</summary>

Шаблон объекта в виде ассета.

</details>

**8. Зачем `.asmdef`?**

<details><summary>Ответ</summary>

Отдельные сборки и зависимости.

</details>

**9. Где настройки проекта?**

<details><summary>Ответ</summary>

`ProjectSettings/`.

</details>

**10. Что происходит с изменениями в Play?**

<details><summary>Ответ</summary>

Изменения объектов сцены откатываются.

</details>

## Шпаргалка

```text
commit: Assets/ (+ .meta), Packages/, ProjectSettings/
ignore: Library/ Temp/ Logs/ UserSettings/ Builds/
references = GUID from .meta, not the path
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
