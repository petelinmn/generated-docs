---
title: "Настройки и развёртывание: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 17-settings-and-deployment
part: 3
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Настройки и развёртывание: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Способы доставки

| Способ | Что даёт |
|---|---|
| архив или папка | просто, без обновлений |
| ClickOnce | установка и автообновление по ссылке или из сетевой папки |
| MSIX | изоляция, чистое удаление, Store |
| MSI (WiX и аналоги) | корпоративная раздача групповыми политиками |
| winget | установка из каталога |

## Справочник

| Свойство MSBuild | Действие |
|---|---|
| `RuntimeIdentifier` | целевая платформа: `win-x64`, `win-x86`, `win-arm64` |
| `SelfContained` | включить runtime |
| `PublishSingleFile` | один исполняемый файл |
| `EnableCompressionInSingleFile` | сжатие; запуск медленнее |
| `PublishReadyToRun` | предкомпиляция ради быстрого старта; файл больше |
| `ApplicationIcon` | значок `.exe` |

| Культура | Что задаёт |
|---|---|
| `CurrentUICulture` | строки ресурсов |
| `CurrentCulture` | форматы чисел, дат, сортировка |
| `DefaultThreadCurrentCulture` | значение по умолчанию для новых потоков |

## Подвохи

1. Путь `LocalUserAppDataPath` меняется с версией приложения.
2. Культуру задают до создания форм: уже созданные тексты сами не меняются.
3. Trimming не поддерживается, AOT для WinForms тоже не предназначен.
4. `Assembly.Location` в однофайловой сборке пуст: используют `AppContext.BaseDirectory`.
5. Самодостаточную сборку не обновит обновление .NET на машине — исправления безопасности нужно доставлять самим.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| свой JSON | прозрачно, тестируемо | перенос между версиями вручную |
| `Properties.Settings` | дизайнер Visual Studio | XML с путём, зависящим от версии и расположения |
| реестр | привычен администраторам | труднее копировать и тестировать |

## Чек-лист code review

- Настройки не пишутся в папку установки.
- Нет секретов в файлах.
- Повреждённые настройки обрабатываются.
- Строки вынесены в ресурсы.
- Форматы хранения не зависят от культуры.

## Вопросы с собеседований

**1. Где хранить настройки пользователя?**

<details><summary>Ответ</summary>

В его профиле (`AppData`).

</details>

**2. Чем отличаются `CurrentCulture` и `CurrentUICulture`?**

<details><summary>Ответ</summary>

Форматы против языка строк.

</details>

**3. Что такое сателлитная сборка?**

<details><summary>Ответ</summary>

Сборка с ресурсами одного языка.

</details>

**4. Самодостаточная или зависящая от фреймворка?**

<details><summary>Ответ</summary>

Первая не требует .NET на машине, но больше и обновляется вами.

</details>

**5. Подвох: уменьшит ли один файл размер?**

<details><summary>Ответ</summary>

Нет, только со сжатием.

</details>

**6. Можно ли обрезать (trim) приложение WinForms?**

<details><summary>Ответ</summary>

Нет, SDK выдаёт ошибку.

</details>

**7. Как обновлять приложение автоматически?**

<details><summary>Ответ</summary>

ClickOnce, MSIX.

</details>

**8. Подвох: настройки «пропали» после обновления. Почему?**

<details><summary>Ответ</summary>

Путь содержит версию.

</details>

**9. Как узнать папку приложения в однофайловой сборке?**

<details><summary>Ответ</summary>

`AppContext.BaseDirectory`.

</details>

**10. Зачем подписывать `.exe`?**

<details><summary>Ответ</summary>

Подтверждает издателя и целостность, уменьшает предупреждения Windows.

</details>

## Шпаргалка

```text
Application.LocalUserAppDataPath + JsonSerializer
Texts.resx / Texts.ru.resx + CurrentUICulture
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## Связанные материалы

- [01 · Первое приложение](../01-first-app/expert.ru.md)

## Источники

- [ClickOnce for .NET](https://learn.microsoft.com/en-us/visualstudio/deployment/quickstart-deploy-using-clickonce-folder)
- [MSIX](https://learn.microsoft.com/en-us/windows/msix/overview)
