---
title: "Анимация и звук: экспертная теория"
lang: ru
track: unity
kind: module
doc: expert
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Анимация и звук: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Стоимость

Невидимые персонажи тоже могут считать анимацию: настраивают Culling Mode. Много простых анимаций интерфейса дешевле делать кодом или библиотекой твинов.

## Root motion

Перемещение берётся из самой анимации; иначе персонажа двигает код, а клип «на месте».

## Импорт звука

Короткие эффекты распаковывают в память, длинную музыку читают потоком; формат и сжатие задают по платформе.

## События анимации

Клип может вызывать метод в кадре, например шаг; переименование метода ломает это незаметно для компилятора.

## Справочник

| API | Назначение |
|---|---|
| `SetFloat`, `SetBool`, `SetTrigger` | параметры |
| `Play`, `CrossFade` | переход кодом |
| `PlayableDirector.Play()` | запуск Timeline |
| `AudioSource.Play`, `PlayOneShot` | звук |
| `AudioMixer.SetFloat` | параметр микшера |

## Подвохи

### Подвох 1. Триггер не сброшен

Переход срабатывает позже, неожиданно.

### Подвох 2. Строки вместо хэшей

Опечатку не заметить, и лишняя работа.

### Подвох 3. Линейный ползунок в микшер

Изменения слышны неравномерно.

## Чек-лист code review

- [ ] Параметры через хэши
- [ ] Exit Time выключен там, где нужна отзывчивость
- [ ] Нет застрявших триггеров
- [ ] Culling настроен
- [ ] Громкость в дБ
- [ ] Сжатие звука по платформе

## Вопросы с собеседований

**1. Что такое Animator Controller?**

<details><summary>Ответ</summary>

Автомат состояний анимации.

</details>

**2. `SetTrigger` против `SetBool`?**

<details><summary>Ответ</summary>

Разовый сигнал против состояния.

</details>

**3. Что такое Blend Tree?**

<details><summary>Ответ</summary>

Смешивание клипов по параметрам.

</details>

**4. Зачем слои и маски?**

<details><summary>Ответ</summary>

Независимо анимировать части тела.

</details>

**5. Подвох: почему удар запаздывает?**

<details><summary>Ответ</summary>

Exit Time или длинный переход.

</details>

**6. Что такое root motion?**

<details><summary>Ответ</summary>

Движение из анимации.

</details>

**7. Почему громкость в дБ?**

<details><summary>Ответ</summary>

Слух воспринимает логарифмически.

</details>

**8. Зачем Timeline?**

<details><summary>Ответ</summary>

Постановка по времени.

</details>

**9. `PlayOneShot` против `Play`?**

<details><summary>Ответ</summary>

Наложение против перезапуска клипа источника.

</details>

**10. Как грузить длинную музыку?**

<details><summary>Ответ</summary>

Потоком.

</details>

## Шпаргалка

```text
Animator = state machine + parameters; StringToHash
Exit Time off for responsive transitions
dB = 20*log10(slider)
Timeline for staged sequences
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
