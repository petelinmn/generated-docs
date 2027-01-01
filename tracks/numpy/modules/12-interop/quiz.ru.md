---
title: "Квиз: 12 · Связь с другими инструментами"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 12 · Связь с другими инструментами

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип даст `to_numpy()` для таблицы со столбцами `int64` и `float64`?

- A) `int64`
- B) `float64`
- C) `object`
- D) структурный

<details>
<summary>Ответ</summary>


**B.** Общий тип. `object` появится с текстом. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `s.to_numpy()[0] = 5` в pandas 3 вызвало ошибку. Почему?

- A) столбец пуст
- B) представление доступно только для чтения
- C) `to_numpy` возвращает список
- D) нужен `iloc`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как положить массив в JSON?

- A) `json.dumps(a)`
- B) `json.dumps(a.tolist())`
- C) `json.dumps(a.T)`
- D) `json.dumps(np.asarray(a))`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вернёт `np.sqrt(series)`?

- A) массив без подписей
- B) `Series` с теми же подписями
- C) список
- D) ошибку

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем опасно складывать `a.to_numpy() + b.to_numpy()` для двух таблиц?

<details>
<summary>Ответ</summary>


Сложение идёт по позициям: если порядок строк различается, сложатся разные товары. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Столбец Arrow с пропуском → NumPy. Что верно?

- A) всегда без копии
- B) нужна копия, целые станут дробными
- C) пропуск станет нулём
- D) преобразование невозможно

<details>
<summary>Ответ</summary>


**B.** `zero_copy_only=False`, пропуск — `nan`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем в начале функции `np.asarray(x)`, а не `np.array(x)`?

- A) `asarray` быстрее считает
- B) нет лишней копии, если это уже массив
- C) `array` не принимает списки
- D) разницы нет

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Таблица 10⁶ × 10⁵ с миллионом ненулевых значений. Где хранить?

- A) `np.zeros` с `float32`
- B) `scipy.sparse`
- C) `object`
- D) список списков

<details>
<summary>Ответ</summary>


**B.** Плотная заняла бы 400 ГБ. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 `shared = np.asarray(bytearray_object)`. Что произойдёт при `shared[0] = 1`?

<details>
<summary>Ответ</summary>


Изменится и `bytearray`: память общая. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `np.std(x)` и `pd.Series(x).std()` различаются. Почему?

- A) ошибка округления
- B) разный `ddof`: 0 и 1
- C) pandas использует `float32`
- D) разный порядок элементов

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Что даёт `x.__array_namespace__()`?

<details>
<summary>Ответ</summary>


Модуль функций той библиотеки, которой принадлежит `x`. Код не привязан к NumPy и работает на GPU. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 После перехода на NumPy 2 строка `np.array(x, copy=False)` падает. Что делать?

<details>
<summary>Ответ</summary>


Заменить на `np.asarray(x)`: «копировать, только если нужно». Теперь `copy=False` запрещает копию. → [Экспертная теория](expert.ru.md)


</details>
