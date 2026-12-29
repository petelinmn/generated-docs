---
title: "Квиз: MVVM и команды"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: MVVM и команды

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что не должна знать модель представления?

- A) свойства заказа
- B) элементы окна
- C) команды

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 `CanExecute` вернул `false`. Что с кнопкой?

<details><summary>Ответ</summary>

Она отключается. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Условие изменилось, а кнопка всё ещё отключена. Почему?

<details><summary>Ответ</summary>

Не поднято `CanExecuteChanged`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Выберите части MVVM

- [ ] A) Model
- [ ] B) View
- [ ] C) Controller
- [ ] D) ViewModel

<details><summary>Ответ</summary>

**A, B, D.** → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Найди ошибку

```csharp
public RelayCommand AddCommand => new(_ => Add());
```

<details><summary>Ответ</summary>

Каждый вызов создаёт новую команду: уведомления уйдут не той. Нужно `{ get; }`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что на кнопке `<Button Command="ApplicationCommands.New" />`?

<details><summary>Ответ</summary>

Ничего: текст команды подставляет только `MenuItem`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Кто решает, доступна ли `ApplicationCommands.Copy` в поле ввода?

<details><summary>Ответ</summary>

`CommandBinding` самого `TextBox`: есть ли выделение. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что обязательно в асинхронной команде?

- A) защита от повторного запуска и обработка ошибок
- B) `Thread.Sleep`
- C) `.Result`

<details><summary>Ответ</summary>

**A.** → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему `MessageBox.Show` в модели представления мешает тестам?

<details><summary>Ответ</summary>

Тест остановится на модальном окне. Нужен сервис. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Может ли `ICommand.Execute` возвращать `Task`?

<details><summary>Ответ</summary>

Нет, только `void`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что из этого оставить в представлении?

<details><summary>Ключевые пункты ответа</summary>

- фокус, прокрутка, анимация;
- обработка жестов мыши, не меняющая состояние приложения.

</details>
