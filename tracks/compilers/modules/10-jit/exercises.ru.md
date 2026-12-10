---
title: "JIT-компиляция: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT-компиляция: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

Решения опираются на код [основ](basics.ru.md) и [продвинутой теории](advanced.ru.md): `evaluate`, `OPS`, `poly`, `compile_expr`, `TieredFunction`, `SpeculativeFunction`, `InlineCache`, `shapes`.

## Упражнение 1 🟢. Свёртка констант при компиляции

JIT знает выражение целиком, поэтому может вычислить постоянные части заранее. Напишите `fold(node)`: поддеревья без переменных заменяются числами. Скомпилируйте `6*7 + x*(1+1)` через `compile_expr(fold(...))` и покажите сгенерированный код.

<details>
<summary>Подсказка</summary>

Рекурсия снизу вверх: сначала свернуть детей, потом проверить, что оба стали `("num", ...)`.

</details>

<details>
<summary>Решение</summary>

```python
def fold(node):
    """Constant folding at JIT time: subtrees without variables become numbers."""
    if node[0] in ("num", "var"):
        return node
    left, right = fold(node[1]), fold(node[2])
    if left[0] == "num" and right[0] == "num":
        return ("num", OPS[node[0]](left[1], right[1]))
    return (node[0], left, right)


expr = ("+", ("*", ("num", 6), ("num", 7)), ("*", ("var", "x"), ("+", ("num", 1), ("num", 1))))
fn, source = compile_expr(fold(expr), ["x"])
print(source, end="")
print(fn(10))
```

```text
def jitted(x):
    return (42 + (x * 2))
62
```

Это та же [свёртка констант](../07-intermediate-representation/advanced.ru.md), что у AOT-компилятора. Но JIT может свернуть и значения, известные только во время работы: конфигурацию, `static readonly` поля в .NET после инициализации класса.

</details>

## Упражнение 2 🟢. Цена порога

Вызовите `TieredFunction` 20 раз с порогами 1, 3 и 10. Сколько вызовов выполнено интерпретатором и сколько — скомпилированным кодом?

<details>
<summary>Решение</summary>

```python
for threshold in (1, 3, 10):
    f = TieredFunction(poly, ["x"], threshold=threshold)
    tiers = [f(x)[0] for x in range(20)]
    print(f"threshold={threshold:2}: interpreted {tiers.count('interpreted'):2}, compiled {tiers.count('compiled'):2}")
```

```text
threshold= 1: interpreted  1, compiled 19
threshold= 3: interpreted  3, compiled 17
threshold=10: interpreted 10, compiled 10
```

Низкий порог быстрее переходит на быстрый код, но компилирует и то, что вызывалось бы пару раз. Высокий экономит компиляцию, но дольше держит горячий код медленным. Реальные среды подбирают пороги замерами и делают их настраиваемыми.

</details>

## Упражнение 3 🟡. Цикл деоптимизаций

Напишите `EagerSpeculation`: как `SpeculativeFunction`, но заново компилирует быструю версию, как только последние три вызова были с `int`, без памяти о прошлых провалах. Сравните число деоптимизаций и быстрых вызовов на входе `[1, 2, 3, 4, 0.5] * 4`.

<details>
<summary>Подсказка</summary>

Храните три последних типа в списке `recent` и сравнивайте его с `["int", "int", "int"]`.

</details>

<details>
<summary>Решение</summary>

```python
class EagerSpeculation(SpeculativeFunction):
    """Re-speculates as soon as the last three calls were int: no memory of past failures."""
    def __init__(self, node, params):
        super().__init__(node, params)
        self.recent = []

    def __call__(self, *args):
        if self.fast:
            if all(type(a) is int for a in args):
                self.log.append("fast")
                return self.fast(*args)
            self.log.append("deopt")
            self.fast, self.deopts = None, self.deopts + 1
        self.recent = (self.recent + [type(args[0]).__name__])[-3:]
        if self.recent == ["int", "int", "int"]:
            self.fast, _ = compile_expr(self.node, self.params)
        self.log.append("generic")
        return evaluate(self.node, dict(zip(self.params, args)))


inputs = [1, 2, 3, 4, 0.5] * 4
for cls in (SpeculativeFunction, EagerSpeculation):
    f = cls(poly, ["x"])
    for x in inputs:
        f(x)
    print(f"{cls.__name__:20} deopts={f.deopts} fast={f.log.count('fast')}")
```

```text
SpeculativeFunction  deopts=1 fast=1
EagerSpeculation     deopts=4 fast=4
```

«Жадный» вариант четыре раза скомпилировал быструю версию и четыре раза её выбросил ради четырёх быстрых вызовов: компиляция обошлась дороже, чем сэкономила. Поэтому настоящие JIT считают деоптимизации и после нескольких провалов перестают спекулировать на этом месте.

</details>

## Упражнение 4 🟡. Доля попаданий встроенного кеша

Добавьте к `InlineCache` счётчики попаданий и промахов. Сделайте 100 поисков `area` в одном месте вызова для объектов 2 классов (по очереди), затем для 6 классов.

<details>
<summary>Решение</summary>

```python
class CountingCache(InlineCache):
    def __init__(self, attribute):
        super().__init__(attribute)
        self.hits = self.misses = 0

    def lookup(self, obj):
        if not self.megamorphic and type(obj) in self.entries:
            self.hits += 1
        else:
            self.misses += 1
        return super().lookup(obj)


for kinds in (2, 6):
    site = CountingCache("area")
    for i in range(100):
        site.lookup(shapes[i % kinds]())
    print(f"{kinds} classes: {site.state():12} hits={site.hits} misses={site.misses}")
```

```text
2 classes: polymorphic  hits=98 misses=2
6 classes: megamorphic  hits=0 misses=100
```

С двумя классами промахи только при первом знакомстве. С шестью место вызова стало мегаморфным, и каждый поиск идёт медленным путём. Именно поэтому общий код, через который проходят десятки типов, плохо ускоряется JIT-ом.

</details>

## Упражнение 5 🔴. Из дерева в машинный код

Напишите `jit_native(node, names)`: строит LLVM IR для выражения через `llvmlite.ir`, компилирует его MCJIT и возвращает функцию, вызываемую из Python. Проверьте на `poly` против `evaluate`.

<details>
<summary>Подсказка</summary>

Рекурсивно обходите дерево: `num` → `ir.Constant`, `var` → аргумент функции, операция → `builder.add`/`sub`/`mul`. Сохраните ссылку на движок вместе с функцией, иначе сборщик мусора освободит память с кодом.

</details>

<details>
<summary>Решение</summary>

```python
import ctypes
import llvmlite.binding as llvm
from llvmlite import ir

llvm.initialize_native_target()
llvm.initialize_native_asmprinter()


def to_llvm(node, builder, params):
    kind = node[0]
    if kind == "num":
        return ir.Constant(ir.IntType(64), node[1])
    if kind == "var":
        return params[node[1]]
    left, right = to_llvm(node[1], builder, params), to_llvm(node[2], builder, params)
    return {"+": builder.add, "-": builder.sub, "*": builder.mul}[kind](left, right)


def jit_native(node, names):
    i64 = ir.IntType(64)
    module = ir.Module(name="jit")
    func = ir.Function(module, ir.FunctionType(i64, [i64] * len(names)), name="f")
    builder = ir.IRBuilder(func.append_basic_block("entry"))
    builder.ret(to_llvm(node, builder, dict(zip(names, func.args))))
    machine = llvm.Target.from_default_triple().create_target_machine()
    engine = llvm.create_mcjit_compiler(llvm.parse_assembly(str(module)), machine)
    engine.finalize_object()
    address = engine.get_function_address("f")
    native = ctypes.CFUNCTYPE(ctypes.c_int64, *[ctypes.c_int64] * len(names))(address)
    native.engine = engine                            # keep the code memory alive with the function
    return native


f = jit_native(poly, ["x"])
print([f(x) for x in range(5)])
print([evaluate(poly, {"x": x}) for x in range(5)])
```

```text
[1, 5, 11, 19, 29]
[1, 5, 11, 19, 29]
```

Это полный путь JIT-компилятора в миниатюре: дерево → IR → машинный код в памяти → вызов. Ограничение — 64-битные целые: в отличие от Python, `i64` переполняется. Настоящий JIT для Python поставил бы проверку переполнения и деоптимизацию на длинную арифметику.

</details>
