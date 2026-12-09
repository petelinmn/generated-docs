---
title: "Промежуточное представление и оптимизации: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 07-intermediate-representation
part: 4
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Промежуточное представление и оптимизации: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [упражнения](exercises.ru.md)

## Вопросы

### 1. 🟢 Зачем нужно промежуточное представление?

- A. Чтобы заменить лексер
- B. Чтобы оптимизировать программу независимо от исходного языка и цели
- C. Чтобы хранить исходный текст
- D. Чтобы выводить сообщения об ошибках

<details>
<summary>Ответ</summary>

**B.** IR отделяет исходный язык от целевой платформы. См. [обзор](overview.ru.md).

</details>

### 2. 🟢 Что такое трёхадресный код?

- A. Код с тремя операциями в инструкции
- B. Инструкции с приёмником и не более чем двумя операндами
- C. Код для трёх процессоров
- D. Код с тремя метками

<details>
<summary>Ответ</summary>

**B.** Например, `t1 = a + b`. Вложенные выражения раскладываются на временные переменные. См. [основы](basics.ru.md).

</details>

### 3. 🟢 Что такое базовый блок?

- A. Любая функция
- B. Прямолинейный участок с одним входом в начало и одним выходом из конца
- C. Блок `{ ... }` исходного текста
- D. Цикл

<details>
<summary>Ответ</summary>

**B.** Блок исходного текста (C) не обязательно совпадает с базовым блоком.

</details>

### 4. 🟡 Какие индексы инструкций будут лидерами? Подумайте и проверьте

```python
code = ["a = 1", "if a < 2 goto skip", "a = 5", "skip:", "print a"]
leaders = {0}
for i, line in enumerate(code):
    if line.endswith(":"):
        leaders.add(i)
    if line.startswith(("jump", "if")) and i + 1 < len(code):
        leaders.add(i + 1)
print(sorted(leaders))
```

- A. `[0]`
- B. `[0, 2, 3]`
- C. `[0, 1, 2, 3, 4]`
- D. `[0, 3]`

<details>
<summary>Ответ</summary>

**B.**

```text
[0, 2, 3]
```

Лидеры: первая инструкция (0), инструкция после `if ... goto` (2) и метка `skip:` (3).

</details>

### 5. 🟡 Сколько исходящих рёбер у блока, заканчивающегося `branch`?

- A. Одно
- B. Два
- C. Ни одного
- D. Три

<details>
<summary>Ответ</summary>

**B.** Одно ребро ведёт в ветку «истина», другое — в ветку «ложь»; `jump` даёт одно ребро.

</details>

### 6. 🟡 Что верно для SSA?

- A. Переменные нельзя читать
- B. Каждое имя определено ровно один раз
- C. Используется только один блок
- D. Phi-функции исполняются процессором

<details>
<summary>Ответ</summary>

**B.** Повторное присваивание создаёт новую версию имени. Phi-функции при выходе из SSA заменяют копиями (D неверно).

</details>

### 7. 🟡 Для чего phi-функция?

- A. Для вывода
- B. Чтобы выбрать значение в точке слияния ветвей
- C. Для свёртки констант
- D. Для перехода

<details>
<summary>Ответ</summary>

**B.** `x4 = phi(x2, x3)` означает «значение из той ветки, откуда пришли».

</details>

### 8. 🔴 Чему равно `y` перед `print`? Подумайте и проверьте

```python
def to_ssa(statements):
    """Static single assignment for structured code: every assignment creates a new version of a variable;
    where branches meet, a phi function picks the version that arrived."""
    counters, lines = {}, []

    def use(expr, env):
        if expr[0] == "num":
            return str(expr[1])
        if expr[0] == "var":
            return env.get(expr[1], expr[1] + "0")
        return f"({use(expr[1], env)} {expr[0]} {use(expr[2], env)})"

    def new_version(name):
        counters[name] = counters.get(name, 0) + 1
        return f"{name}{counters[name]}"

    def walk(nodes, env, indent):
        pad = "    " * indent
        for node in nodes:
            if node[0] == "assign":
                value = use(node[2], env)
                env[node[1]] = new_version(node[1])
                lines.append(f"{pad}{env[node[1]]} = {value}")
            elif node[0] == "print":
                lines.append(f"{pad}print {use(node[1], env)}")
            else:                                            # ("if", cond, then, else)
                lines.append(f"{pad}if {use(node[1], env)}:")
                then_env, else_env = dict(env), dict(env)
                walk(node[2], then_env, indent + 1)
                lines.append(f"{pad}else:")
                walk(node[3], else_env, indent + 1)
                for name in sorted(set(then_env) | set(else_env)):
                    a, b = then_env.get(name, name + "0"), else_env.get(name, name + "0")
                    if a != b:
                        env[name] = new_version(name)
                        lines.append(f"{pad}{env[name]} = phi({a}, {b})")
                    else:
                        env[name] = a

    walk(statements, {}, 0)
    return "\n".join(lines)


program = [("assign", "x", ("+", ("var", "a"), ("num", 1))),
           ("assign", "x", ("*", ("var", "x"), ("num", 2))),
           ("if", ("<", ("var", "x"), ("num", 10)),
            [("assign", "y", ("var", "x"))],
            [("assign", "y", ("num", 0)), ("assign", "x", ("num", 5))]),
           ("print", ("+", ("var", "x"), ("var", "y")))]
print(to_ssa(program))
```

- A. `y1`
- B. `y2`
- C. `phi(y1, y2)`, то есть `y3`
- D. `y0`

<details>
<summary>Ответ</summary>

**C.**

```text
x1 = (a0 + 1)
x2 = (x1 * 2)
if (x2 < 10):
    y1 = x2
else:
    y2 = 0
    x3 = 5
x4 = phi(x2, x3)
y3 = phi(y1, y2)
print (x4 + y3)
```

После `if` версия `y` зависит от ветки, поэтому вставляется `y3 = phi(y1, y2)`, и `print` читает `y3`.

</details>

### 9. 🔴 Какие инструкции не удаляет DCE, даже если результат не используется?

- A. Любые присваивания
- B. Вывод, запись в память и вызовы функций
- C. Только копирования
- D. Только константы

<details>
<summary>Ответ</summary>

**B.** Это инструкции с побочными эффектами. Удаляются только чистые вычисления без читателей. См. [экспертную теорию](expert.ru.md).

</details>

### 10. 🔴 Когда `a + b` нельзя заменить результатом предыдущего вычисления?

- A. Никогда
- B. Если между вычислениями изменилось `a` или `b`
- C. Если есть `print`
- D. Только в циклах

<details>
<summary>Ответ</summary>

**B.** Факт «выражение уже вычислено» нужно сбрасывать при переопределении операнда или хранилища результата.

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)
