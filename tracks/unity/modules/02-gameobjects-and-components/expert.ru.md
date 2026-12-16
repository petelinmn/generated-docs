---
title: "GameObject и компоненты: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObject и компоненты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Две стороны объекта

Данные объектов движка живут в нативной памяти (C++), а в C# есть обёртка. Отсюда перегруженный `==` и стоимость обращений через границу.

## Поиск объектов

`Object.FindObjectsByType<T>(...)` перебирает загруженные объекты: дорого в `Update`. Храните ссылки: поле в инспекторе, регистрация в менеджере, событие.

## Идентификаторы

В Unity 6 API на `int`-идентификаторах объектов объявлены устаревшими в пользу `EntityId`: `GetEntityId()` вместо `GetInstanceID()`.

## activeSelf и activeInHierarchy

Выключенный родитель делает всех потомков неактивными, хотя их `activeSelf` остаётся `true`.

## Справочник

| Действие | API |
|---|---|
| получить компонент | `GetComponent<T>()`, `TryGetComponent` |
| в потомках | `GetComponentInChildren<T>()` |
| добавить | `gameObject.AddComponent<T>()` |
| включить и выключить | `SetActive(bool)`, `enabled` |
| родитель | `transform.SetParent(parent, worldPositionStays)` |
| по тегу | `CompareTag("Player")` |

## Подвохи

### Подвох 1. `GetComponent` каждый кадр

Лишняя работа: кэшируйте в `Awake`.

### Подвох 2. `?.` на объекте Unity

Обходит перегруженный `==` и обращается к удалённому объекту.

### Подвох 3. Неравномерный масштаб родителя

Повёрнутые дети искажаются.

## Чек-лист code review

- [ ] Компоненты кэшируются
- [ ] Нет `Find` в `Update`
- [ ] Проверка на `null` через `==`
- [ ] Зависимости заданы `RequireComponent` или полями
- [ ] Префабы вместо копий
- [ ] Масштаб родителей равномерный

## Вопросы с собеседований

**1. Что такое GameObject?**

<details><summary>Ответ</summary>

Контейнер компонентов.

</details>

**2. Почему композиция, а не наследование?**

<details><summary>Ответ</summary>

Поведение комбинируют без глубоких иерархий.

</details>

**3. Что хранит `Transform`?**

<details><summary>Ответ</summary>

Положение, поворот, масштаб и связь с родителем.

</details>

**4. Подвох: `destroyed == null`?**

<details><summary>Ответ</summary>

`true`, хотя C#-объект существует.

</details>

**5. А `destroyed?.name`?**

<details><summary>Ответ</summary>

Обращение всё же произойдёт.

</details>

**6. Когда объект удаляется после `Destroy`?**

<details><summary>Ответ</summary>

Позже, не в момент вызова.

</details>

**7. Что такое вариант префаба?**

<details><summary>Ответ</summary>

Префаб на основе другого с отличиями.

</details>

**8. `activeSelf` против `activeInHierarchy`?**

<details><summary>Ответ</summary>

Свой флаг против учёта родителей.

</details>

**9. Чем плох поиск в `Update`?**

<details><summary>Ответ</summary>

Перебор объектов каждый кадр.

</details>

**10. `SetActive(false)` против `enabled = false`?**

<details><summary>Ответ</summary>

Весь объект против одного компонента.

</details>

## Шпаргалка

```text
GameObject = container; components = behavior
world = parents applied to local
cache GetComponent; no Find in Update
destroyed == null is true; avoid ?. and ?? on engine objects
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
