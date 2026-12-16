---
title: "Сборка и CI: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Сборка и CI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## IL2CPP и вырезание кода

Управляемый код **вырезается** (stripping): то, что вызывается только через рефлексию, может исчезнуть. Помогают `link.xml` и `[Preserve]`.

## Размер сборки

Отчёт сборки и лог редактора показывают крупнейшие ассеты.

## Подпись и магазины

Мобильные и консольные сборки подписывают ключами; консоли требуют отдельных соглашений и SDK.

## Справочник

| Флаг | Назначение |
|---|---|
| `-batchmode` | без интерфейса |
| `-quit` | выйти после команд |
| `-projectPath` | проект |
| `-buildTarget` | платформа |
| `-executeMethod` | статический метод |
| `-logFile` | журнал |

## Подвохи

### Подвох 1. `-quit` с `-runTests`

Тесты не успеют.

### Подвох 2. Работает в редакторе, падает в IL2CPP

Вырезан код рефлексии.

### Подвох 3. `using UnityEditor` в обычном скрипте

Сборка игрока не компилируется: держите в папке `Editor`.

## Чек-лист code review

- [ ] Сборка из скрипта, а не руками
- [ ] Код выхода отражает результат
- [ ] Секреты не в репозитории
- [ ] Кэш `Library` в CI
- [ ] Проверяется сборка игрока, а не только редактор
- [ ] Версия редактора зафиксирована

## Вопросы с собеседований

**1. Mono против IL2CPP?**

<details><summary>Ответ</summary>

JIT против преобразования в C++.

</details>

**2. Что делает `-batchmode`?**

<details><summary>Ответ</summary>

Запуск без интерфейса.

</details>

**3. Как вызвать свою сборку?**

<details><summary>Ответ</summary>

`-executeMethod`.

</details>

**4. Подвох: почему в сборке пропал метод?**

<details><summary>Ответ</summary>

Stripping.

</details>

**5. Где держать редакторный код?**

<details><summary>Ответ</summary>

В папке `Editor`.

</details>

**6. Как CI узнаёт о провале?**

<details><summary>Ответ</summary>

По коду выхода.

</details>

**7. Что кэшировать?**

<details><summary>Ответ</summary>

`Library/`.

</details>

**8. Где лицензия и ключи?**

<details><summary>Ответ</summary>

В секретах CI.

</details>

**9. Нужен ли `-quit` для тестов?**

<details><summary>Ответ</summary>

Нет.

</details>

**10. Как сохранить тип от вырезания?**

<details><summary>Ответ</summary>

`link.xml` или `[Preserve]`.

</details>

## Шпаргалка

```text
Unity -batchmode -quit -projectPath . -executeMethod Build.Run -logFile build.log
tests: -runTests (no -quit)
non-zero exit on failure
IL2CPP stripping: link.xml / [Preserve]
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
