---
title: "Undo/redo на Command и Memento"
lang: ru
track: software-design
kind: recipe
doc: overview
slug: undo-redo
part: 2
levels: [1, 2, 3, 4]
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Undo/redo на Command и Memento

🌐 **Русский** · [English](overview.en.md)

> Рецепт: история действий редактора с отменой и повтором — через команды с обратной операцией или через снимки состояния.

## Коротко

Отмена и повтор нужны любому редактору. Есть два подхода. **Команды** ([Command](../../modules/05-behavioral-patterns-1/overview.ru.md)): каждое действие — объект с `Do` и `Undo`; история хранит маленькие объекты, но обратную операцию нужно написать для каждого действия. **Снимки** ([Memento](../../modules/06-behavioral-patterns-2/overview.ru.md)): история хранит копии состояния; обратные операции не нужны, но состояние копируется целиком. Две стопки (отмены и повтора), очистка стопки повтора при новом действии, ограничение глубины и склейка мелких действий превращают заготовку в рабочее решение.

## Ключевые идеи

- **Команда знает свою обратную операцию** и хранит всё, что нужно для отката (удалённый текст, прежнее значение).
- **Две стопки:** отмена переносит команду в стопку повтора и наоборот.
- **Новое действие очищает стопку повтора:** ветка будущего больше недействительна.
- **Склейка:** набор «a», «b», «c» отменяется одним шагом.
- **Предел глубины ограничивает память.**
- **Макрокоманда** откатывает шаги в обратном порядке.
- **Снимки проще, команды компактнее:** выбор зависит от размера состояния.

## Минимальный пример

```python
class Document:
    def __init__(self): self.text = ""

class Append:
    def __init__(self, doc, text): self.doc, self.text = doc, text
    def do(self): self.doc.text += self.text
    def undo(self): self.doc.text = self.doc.text[: -len(self.text)]    # exact inverse of do

class History:
    def __init__(self): self._undo, self._redo = [], []

    def execute(self, cmd):
        cmd.do()
        self._undo.append(cmd)
        self._redo.clear()                                             # a new action invalidates the redo branch

    def undo(self):
        if not self._undo: return False
        cmd = self._undo.pop(); cmd.undo(); self._redo.append(cmd)
        return True

    def redo(self):
        if not self._redo: return False
        cmd = self._redo.pop(); cmd.do(); self._undo.append(cmd)
        return True

doc, history = Document(), History()
history.execute(Append(doc, "Hello"))
history.execute(Append(doc, ", world"))
print(f"typed:  '{doc.text}'")
history.undo()
print(f"undo:   '{doc.text}'")
history.redo()
print(f"redo:   '{doc.text}'")
history.undo()
history.execute(Append(doc, "!"))
print(f"branch: '{doc.text}', redo possible: {history.redo()}")
```

```text
typed:  'Hello, world'
undo:   'Hello'
redo:   'Hello, world'
branch: 'Hello!', redo possible: False
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [минимальном решении](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что взять |
|---|---|
| Редактор, формы, графические инструменты | история команд |
| Небольшое состояние, сложные действия | снимки |
| Большое состояние и много мелких правок | команды (дельты) |
| Действия с внешним эффектом (письмо, платёж) | не откатываются: компенсирующая операция, не undo |
| Однократная операция без отмены | не нужно |

- ❌ Не храните в истории действия, которые нельзя откатить: письмо не вернуть.
- ❌ Не копируйте большой документ целиком на каждое нажатие клавиши.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | команда, две стопки, очистка повтора |
| [2. Для продакшена](advanced.ru.md) | склейка, предел глубины, макрокоманды, снимки |
| [3. Масштаб и крайние случаи](expert.ru.md) | дельты и память, подвохи, альтернативы, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design undo-redo level 5` |
| 6. Тесты | пока не созданы — `/learn software-design undo-redo level 6` |

## Связанные материалы

- Паттерны: [05 · Command](../../modules/05-behavioral-patterns-1/overview.ru.md), [06 · Memento](../../modules/06-behavioral-patterns-2/overview.ru.md)
- Другие рецепты: [Конвейер валидации](../validation-pipeline/overview.ru.md)
- В C#: [Делегаты, события, лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
