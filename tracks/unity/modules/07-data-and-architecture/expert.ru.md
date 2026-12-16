---
title: "Данные и архитектура: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Данные и архитектура: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Жизнь ассета

`ScriptableObject` получает `OnEnable` при загрузке. Ассет живёт независимо от сцен; изменения из кода в сборке не сохраняются между запусками.

## Событийные ассеты

Шаблон «канал событий»: `ScriptableObject` с событием, на который ссылаются издатель и подписчик из разных префабов. Удобно, но связи хуже видны в коде.

## Сборки как границы

Ядро игры в отдельной сборке без ссылок на UI не позволит случайно связать их.

## Справочник

| Что | API |
|---|---|
| меню создания ассета | `[CreateAssetMenu]` |
| создать в коде | `ScriptableObject.CreateInstance<T>()` |
| копия на время игры | `Instantiate(data)` |
| пережить смену сцены | `DontDestroyOnLoad` |
| точка входа | `[RuntimeInitializeOnLoadMethod]` |

## Подвохи

### Подвох 1. Пишут здоровье в ассет

Все враги меняются, и значение остаётся после Play.

### Подвох 2. Подписка на статическое событие

Живёт дольше сцены, а без перезагрузки домена — и дольше запуска.

### Подвох 3. Singleton на каждый чих

Порядок инициализации и тесты превращаются в загадку.

## Чек-лист code review

- [ ] Состояние не пишется в общие ассеты
- [ ] Каждой подписке есть отписка
- [ ] Зависимости видны
- [ ] Правила игры тестируются без сцены
- [ ] Статика сбрасывается
- [ ] Нет поиска по имени

## Пример code review 1: Менеджер всего

**Было:**

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    void Awake() => I = this;

    void Update()
    {
        var player = GameObject.Find("Player").GetComponent<Player>();
        GameObject.Find("HealthText").GetComponent<TMP_Text>().text = player.health.ToString();
    }
}
```

**Замечания:**

1. `Find` и `GetComponent` каждый кадр.
2. Текст переписывается без изменений.
3. Статическая ссылка не сбрасывается и скрывает зависимости.
4. Связь по именам объектов ломается при переименовании.

**Стало:**

```csharp
public class HealthView : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private TMP_Text label;

    void OnEnable() => health.Changed += Show;
    void OnDisable() => health.Changed -= Show;

    void Show(int points) => label.text = points.ToString();
}
```

Начальное значение покажите отдельно в `Start`.

## Вопросы с собеседований

**1. Зачем `ScriptableObject`?**

<details><summary>Ответ</summary>

Общие данные отдельно от сцены.

</details>

**2. Подвох: сохранится ли изменение ассета после Play в редакторе?**

<details><summary>Ответ</summary>

Да.

</details>

**3. А в сборке между запусками?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Чем событие лучше прямого вызова?**

<details><summary>Ответ</summary>

Издатель не знает подписчиков.

</details>

**5. Что такое утечка подписки?**

<details><summary>Ответ</summary>

Издатель держит ссылку на подписчика.

</details>

**6. Минусы singleton?**

<details><summary>Ответ</summary>

Скрытые зависимости и порядок.

</details>

**7. Как тестировать логику?**

<details><summary>Ответ</summary>

Вынести в обычные классы.

</details>

**8. Что делает `DontDestroyOnLoad`?**

<details><summary>Ответ</summary>

Объект переживает смену сцены.

</details>

**9. Где подписываться?**

<details><summary>Ответ</summary>

`OnEnable`.

</details>

**10. Как передать зависимость созданному объекту?**

<details><summary>Ответ</summary>

Методом инициализации.

</details>

## Шпаргалка

```text
data -> ScriptableObject; state -> instance
subscribe/unsubscribe in OnEnable/OnDisable
explicit dependencies over Find and singletons
rules in plain C# classes
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
