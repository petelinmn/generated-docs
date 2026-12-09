---
title: "Интерпретатор по дереву: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 04-tree-walking-interpreter
part: 4
tags: [interpreter, tree-walking, environment, scope, closure, visitor, evaluation, runtime-error]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Интерпретатор по дереву: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [упражнения](exercises.ru.md)

Для вопроса 8 нужен мини-интерпретатор с замыканиями из [продвинутой теории](advanced.ru.md):

```python
# Tuple AST: ("num", n) ("var", name) ("add", a, b) ("fn", param, body)
#            ("call", f, arg) ("let", name, value, body)
def evaluate(node, env, lexical=True):
    kind = node[0]
    if kind == "num":
        return node[1]
    if kind == "var":
        return env[node[1]]
    if kind == "add":
        return evaluate(node[1], env, lexical) + evaluate(node[2], env, lexical)
    if kind == "let":
        value = evaluate(node[2], env, lexical)
        return evaluate(node[3], {**env, node[1]: value}, lexical)
    if kind == "fn":
        return ("closure", node[1], node[2], env)            # capture the defining environment
    if kind == "call":
        _, param, body, captured = evaluate(node[1], env, lexical)
        argument = evaluate(node[2], env, lexical)
        base = captured if lexical else env                   # lexical: where defined; dynamic: where called
        return evaluate(body, {**base, param: argument}, lexical)
    raise ValueError(kind)


# let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)
program = ("let", "x", ("num", 1),
           ("let", "f", ("fn", "y", ("add", ("var", "x"), ("var", "y"))),
            ("let", "x", ("num", 10),
             ("call", ("var", "f"), ("num", 2)))))
```

## Вопросы

### 1. 🟢 Что делает интерпретатор по дереву?

- A. Переводит программу в машинный код
- B. Выполняет программу, обходя AST
- C. Превращает текст в токены
- D. Проверяет только синтаксис

<details>
<summary>Ответ</summary>

**B.** Машинный код порождает компилятор (A), токены — лексер (C), синтаксис проверяет парсер (D). См. [обзор](overview.ru.md).

</details>

### 2. 🟢 Зачем нужно окружение?

- A. Хранить значения переменных и их области видимости
- B. Хранить токены
- C. Ускорять лексер
- D. Печатать вывод

<details>
<summary>Ответ</summary>

**A.** Окружение — таблица имён со ссылкой на внешнее окружение. Остальные варианты к нему не относятся. См. [основы](basics.ru.md).

</details>

### 3. 🟢 Что открывает новое окружение в мини-языке?

- A. Каждая инструкция
- B. Блок `{ ... }` тела `if` или `while`
- C. Каждое выражение
- D. Только функция

<details>
<summary>Ответ</summary>

**B.** Функций в мини-языке нет; блок вызывает `Env(env)`. Внутренняя переменная может затенять внешнюю.

</details>

### 4. 🟢 Что делает `assign`, если имя не объявлено?

- A. Создаёт переменную
- B. Сообщает ошибку `undefined variable`
- C. Молча ничего не делает
- D. Создаёт глобальную переменную

<details>
<summary>Ответ</summary>

**B.** `assign` ищет ближайшее определение через `lookup`, а при отсутствии выдаёт `RuntimeErr`. Создаёт переменные только `let`.

</details>

### 5. 🟡 Что выведет код? Подумайте и проверьте

```python
from collections import ChainMap

outer = {"x": 1}
inner = ChainMap({}, outer)                              # a new scope in front of the outer one
inner["x"] = 2                                           # ChainMap writes only to the first map
inner["y"] = 3
print(dict(inner), outer)
```

- A. `{'x': 2, 'y': 3} {'x': 1}`
- B. `{'x': 2, 'y': 3} {'x': 2}`
- C. `{'x': 1, 'y': 3} {'x': 1}`
- D. Ошибку

<details>
<summary>Ответ</summary>

**A.**

```text
{'x': 2, 'y': 3} {'x': 1}
```

`ChainMap` пишет только в первую карту, поэтому внешняя осталась без изменений: это затенение. Присваивание, которое должно менять внешнюю переменную, как `assign` в интерпретаторе, требует поиска окружения.

</details>

### 6. 🟡 Что такое замыкание?

- A. Функция, завершающая программу
- B. Функция вместе с окружением, где она определена
- C. Цикл без условия
- D. Блок кода

<details>
<summary>Ответ</summary>

**B.** Без сохранённого окружения лексическая область видимости невозможна. См. [продвинутую теорию](advanced.ru.md).

</details>

### 7. 🟡 Почему счётчик шагов нужен интерпретатору?

- A. Для красивого вывода
- B. Чтобы прервать бесконечный цикл ошибкой
- C. Чтобы ускорить программу
- D. Чтобы считать токены

<details>
<summary>Ответ</summary>

**B.** Без предела `while 1 { }` зависнет навсегда; с лимитом получается ошибка `step limit exceeded`.

</details>

### 8. 🔴 Что даст программа из примера при лексической и при динамической области видимости?

Программа: `let x = 1 in let f = fn y -> x + y in let x = 10 in f(2)`.

```python
print("lexical scope:", evaluate(program, {}, lexical=True))
print("dynamic scope:", evaluate(program, {}, lexical=False))
```

- A. 3 и 3
- B. 3 и 12
- C. 12 и 3
- D. 12 и 12

<details>
<summary>Ответ</summary>

**B.**

```text
lexical scope: 3
dynamic scope: 12
```

Лексически `f` видит `x = 1`, динамически берёт `x = 10` из места вызова. См. [продвинутую теорию](advanced.ru.md).

</details>

### 9. 🔴 Что выведет код с лямбдами в цикле?

```python
makers = [lambda: i for i in range(3)]                   # every lambda sees the same variable i
print([f() for f in makers])

fixed = [lambda i=i: i for i in range(3)]                # a default argument captures the value now
print([f() for f in fixed])
```

- A. `[0, 1, 2]` дважды
- B. `[2, 2, 2]` и `[0, 1, 2]`
- C. `[0, 1, 2]` и `[2, 2, 2]`
- D. `[2, 2, 2]` дважды

<details>
<summary>Ответ</summary>

**B.**

```text
[2, 2, 2]
[0, 1, 2]
```

Замыкание хранит ссылку на переменную `i`, которая после цикла равна 2. Значение по умолчанию фиксирует текущее значение.

</details>

### 10. 🔴 Влияет ли приоритет оператора на порядок вычисления операндов?

- A. Да: сначала вычисляется операнд более приоритетной операции
- B. Нет: приоритет задаёт форму дерева, операнды идут слева направо
- C. Только для скобок
- D. Порядок случайный

<details>
<summary>Ответ</summary>

**B.** В `a + b * c` вызовы идут `a`, `b`, `c`. См. [экспертную теорию](expert.ru.md).

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)
