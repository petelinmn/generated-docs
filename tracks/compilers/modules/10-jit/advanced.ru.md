---
title: "JIT-компиляция: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 10-jit
part: 3
tags: [jit, tiered-compilation, speculative-optimization, deoptimization, inline-cache, on-stack-replacement, profile-guided-optimization, llvm]
versions: "Python 3.12+ (examples run on CPython 3.14.11); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# JIT-компиляция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код продолжает [основы](basics.ru.md): нужны `evaluate`, `compile_expr` и `poly` оттуда. Последний пример требует `llvmlite` (`pip install llvmlite`), как в [модуле про генерацию кода](../08-code-generation/expert.ru.md#подготовка).

## Профиль

Пока функция работает в медленном уровне, среда выполнения собирает **профиль** (profile):

- сколько раз вызвана функция и сколько раз прошёл каждый цикл;
- какие типы приходили в каждую операцию: в `a + b` всегда были `int`?
- куда уходили ветвления: `if` почти всегда истинен?
- какие классы встречались в каждом месте вызова метода.

Оптимизирующий уровень использует профиль, чтобы генерировать код **под фактическое поведение**, а не под все теоретически возможные случаи. Это и есть главное преимущество JIT перед AOT. У AOT-компиляторов есть аналог — **оптимизация по профилю** (profile-guided optimization, PGO), но профиль там собирают заранее на тестовом прогоне. В .NET 8+ динамический PGO включён по умолчанию: профиль собирается инструментированным кодом уровня 0 в самой работающей программе.

## Спекуляция и деоптимизация

В динамическом языке `x * x` может означать умножение целых, чисел с плавающей точкой, повтор строки или вызов `__mul__` пользовательского класса. Код для общего случая медленный. Если профиль говорит «всегда `int`», JIT генерирует код только для `int` и ставит перед ним **проверку** (guard). Если проверка не прошла, выполняется **деоптимизация** (deoptimization, bailout): переход обратно в общий код.

```python
class SpeculativeFunction:
    """Profile argument types; when all were int, compile an int-only version guarded by a type check."""
    def __init__(self, node, params, threshold=3):
        self.node, self.params, self.threshold = node, params, threshold
        self.seen, self.fast, self.deopts, self.log = set(), None, 0, []

    def __call__(self, *args):
        if self.fast:
            if all(type(a) is int for a in args):     # guard: the speculation still holds
                self.log.append("fast")
                return self.fast(*args)
            self.log.append("deopt")                  # guard failed: back to the generic tier
            self.fast, self.deopts = None, self.deopts + 1
        self.seen |= {type(a).__name__ for a in args}
        if len(self.log) + 1 >= self.threshold and self.seen == {"int"}:
            self.fast, _ = compile_expr(self.node, self.params)
        self.log.append("generic")
        return evaluate(self.node, dict(zip(self.params, args)))


f = SpeculativeFunction(poly, ["x"])
for x in [1, 2, 3, 4, 2.5, 5, 6]:
    f(x)
print(f.log)
print("types seen:", sorted(f.seen), "deopts:", f.deopts)
```

```text
['generic', 'generic', 'generic', 'fast', 'deopt', 'generic', 'generic', 'generic']
types seen: ['float', 'int'] deopts: 1
```

- Первые три вызова идут через общий код и собирают профиль. На третьем профиль «только `int`» убеждает скомпилировать быструю версию.
- Четвёртый вызов проходит проверку и выполняется быстро.
- `2.5` не проходит проверку: деоптимизация, вызов выполняется общим кодом. Быструю версию выбрасывают.
- Профиль теперь содержит `float`, и повторной спекуляции нет. Настоящие JIT тоже запоминают неудачные спекуляции, иначе программа застрянет в цикле «скомпилировать — деоптимизировать» (см. [упражнение 3](exercises.ru.md)).

В нашей модели деоптимизация простая, потому что она происходит на границе вызова. В настоящем JIT проверка может провалиться **посреди** оптимизированной функции, где переменные лежат в регистрах, а часть вызовов встроена. Тогда среда выполнения по сохранённым метаданным восстанавливает кадры интерпретатора: значения переменных, положение в байт-коде, встроенные вызовы. Поэтому оптимизирующий JIT хранит рядом с машинным кодом **карты деоптимизации**, похожие на [карты стека сборщика мусора](../09-runtime-and-gc/expert.ru.md#корни-точки-безопасности-и-карты-стека).

## Встроенные кеши

Вызов `shape.area()` в динамическом языке требует поиска: в классе объекта, в его родителях, по цепочке MRO. **Встроенный кеш** (inline cache, IC) запоминает результат поиска **в самом месте вызова**: «для класса `Circle` метод лежит там-то». При следующем вызове достаточно сравнить класс объекта с запомненным.

```python
class InlineCache:
    """A call-site cache for attribute lookup: class -> where the attribute is found."""
    LIMIT = 4                                         # beyond this the site goes megamorphic

    def __init__(self, attribute):
        self.attribute, self.entries, self.megamorphic = attribute, {}, False

    def lookup(self, obj):
        cls = type(obj)
        if not self.megamorphic:
            owner = self.entries.get(cls)
            if owner is not None:
                return getattr(owner, self.attribute)  # hit: no MRO walk
            if len(self.entries) < self.LIMIT:
                self.entries[cls] = next(c for c in cls.__mro__ if self.attribute in c.__dict__)
            else:
                self.megamorphic, self.entries = True, {}
        return getattr(cls, self.attribute)            # slow path: full lookup

    def state(self):
        if self.megamorphic:
            return "megamorphic"
        return {0: "uninitialized", 1: "monomorphic"}.get(len(self.entries), "polymorphic")


class Shape:
    def area(self):
        return 0


shapes = [type(f"Shape{i}", (Shape,), {}) for i in range(6)]
site = InlineCache("area")
for count, cls in enumerate(shapes, start=1):
    site.lookup(cls())
    print(count, "classes seen ->", site.state())
```

```text
1 classes seen -> monomorphic
2 classes seen -> polymorphic
3 classes seen -> polymorphic
4 classes seen -> polymorphic
5 classes seen -> megamorphic
6 classes seen -> megamorphic
```

| Состояние | Классов в месте вызова | Что делает JIT |
|---|---|---|
| Мономорфное | 1 | одна проверка класса, метод можно **встроить** (inline) |
| Полиморфное | 2–4 | короткая цепочка проверок |
| Мегаморфное | много | общий медленный поиск, встраивания нет |

Встроенные кеши придумали для Smalltalk-80 (Deutsch и Schiffman, 1984), а полиморфные — для языка Self (Hölzle и др., 1991). Мономорфное место вызова — лучший друг JIT: зная единственного получателя, компилятор встраивает метод и оптимизирует его вместе с вызывающим кодом. Отсюда практический совет для горячего кода в JavaScript, C# или Java: не смешивать в одном месте объекты многих разных классов или «форм».

## Замена на стеке

Счётчик вызовов не поможет, если функция вызвана **один раз**, но содержит долгий цикл: `main` с циклом на миллиард итераций будет интерпретироваться до конца. **Замена на стеке** (on-stack replacement, OSR) решает это: счётчик стоит и на обратном ребре цикла. Когда цикл становится горячим, JIT компилирует функцию со специальной точкой входа посреди цикла, переносит текущие значения переменных из кадра интерпретатора в кадр скомпилированного кода и продолжает выполнение уже там. Деоптимизация — обратный переход, поэтому OSR и деоптимизация используют общий механизм перевода состояния между кадрами. В .NET OSR появился в .NET 7. До этого методы с циклами по умолчанию сразу компилировались оптимизирующим уровнем, без Tier 0.

## Настоящий машинный код

Наш JIT компилирует в байт-код CPython. Настоящий JIT пишет машинные команды в память, помечает её исполняемой и передаёт туда управление. Это можно сделать из Python через MCJIT из [llvmlite](../08-code-generation/expert.ru.md#llvm-из-python):

```python
import ctypes
import llvmlite.binding as llvm

llvm.initialize_native_target()
llvm.initialize_native_asmprinter()

SUM_SQUARES = r"""
define i64 @sum_squares(i64 %n) {
entry:
  br label %loop
loop:
  %i = phi i64 [ 0, %entry ], [ %i.next, %body ]
  %s = phi i64 [ 0, %entry ], [ %s.next, %body ]
  %cond = icmp slt i64 %i, %n
  br i1 %cond, label %body, label %done
body:
  %sq = mul i64 %i, %i
  %s.next = add i64 %s, %sq
  %i.next = add i64 %i, 1
  br label %loop
done:
  ret i64 %s
}
"""

machine = llvm.Target.from_default_triple().create_target_machine()
module = llvm.parse_assembly(SUM_SQUARES)
module.verify()
engine = llvm.create_mcjit_compiler(module, machine)
engine.finalize_object()                              # machine code now sits in executable memory
address = engine.get_function_address("sum_squares")
sum_squares = ctypes.CFUNCTYPE(ctypes.c_int64, ctypes.c_int64)(address)
print(sum_squares(10), sum_squares(1_000_000))
print(sum(i * i for i in range(1_000_000)))
```

```text
285 333332833333500000
333332833333500000
```

- `finalize_object` генерирует машинный код для процессора, на котором работает программа (`from_default_triple`), и кладёт его в исполняемую память.
- `get_function_address` возвращает адрес первой команды, а `ctypes` превращает его в вызываемую функцию Python.
- Результат совпадает с вычислением на Python. Так устроен Numba: декоратор `@njit` переводит байт-код функции в LLVM IR и компилирует его через llvmlite.

## Лучшие практики

- Держите горячие места вызова мономорфными: один тип объектов в одном цикле.
- Не меняйте «форму» объектов после создания в JavaScript: добавление полей на лету ломает встроенные кеши.
- Прогревайте сервис до приёма трафика или используйте AOT-предкомпиляцию (ReadyToRun в .NET, CDS и AOT-кеш в JVM).
- Смотрите в журналы JIT при странной производительности: `--trace-deopt` в Node.js, `-XX:+PrintCompilation` в JVM, `DOTNET_JitStdOutFile` и `DOTNET_JitDisasm` в .NET.

## Частые ошибки

- ❌ Считать, что деоптимизация — ошибка → ✅ это нормальный механизм. Плохи только частые повторные деоптимизации.
- ❌ Смешивать типы в горячем цикле «потому что язык позволяет» → ✅ каждый новый тип ухудшает специализацию.
- ❌ Ждать, что один долгий цикл в `main` ускорится от счётчика вызовов → ✅ для этого нужен OSR.
- ❌ Думать, что JIT-код живёт вечно → ✅ его выбрасывают при деоптимизации, выгрузке сборок и классов, иногда при нехватке памяти под код.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Генерация кода: LLVM из Python](../08-code-generation/expert.ru.md#llvm-из-python)
- [Среда выполнения и сборка мусора](../09-runtime-and-gc/overview.ru.md) — карты стека и точки безопасности
- [JavaScript: производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md) — скрытые классы и деоптимизации V8

## Источники

- [Hölzle, Chambers, Ungar. Optimizing dynamically-typed object-oriented languages with polymorphic inline caches (ECOOP 1991)](https://doi.org/10.1007/BFb0057013)
- [Microsoft: What's new in .NET 8 runtime — Dynamic PGO](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8/runtime)
- [dotnet/runtime: On-Stack Replacement design](https://github.com/dotnet/runtime/blob/main/docs/design/features/OnStackReplacement.md)
- [llvmlite: Execution engine](https://llvmlite.readthedocs.io/en/latest/user-guide/binding/execution-engine.html)
- [Numba: A ~5 minute guide](https://numba.readthedocs.io/en/stable/user/5minguide.html)
