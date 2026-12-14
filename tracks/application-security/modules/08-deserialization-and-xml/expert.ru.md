---
title: "Десериализация и XML: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Десериализация и XML: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Эксплуатация небезопасной десериализации редко требует «своего» класса. Атакующий собирает цепочку из классов, уже имеющихся в приложении и библиотеках (gadget chain): их конструкторы, сеттеры и обратные вызовы при загрузке в сумме выполняют нужное.

```mermaid
flowchart LR
    B[Bytes] --> T[Type chosen by data] --> C[Callbacks and setters] --> G[Gadget chain] --> E[Code execution]
```

## Справочник

| Формат или API | Риск | Что делать |
|---|---|---|
| Python `pickle` | выполнение кода | только свои данные |
| PyYAML `load` с `Loader=yaml.Loader` | выполнение кода | `safe_load` |
| Java native serialization | gadget chains | фильтры, отказ от формата |
| Json.NET `TypeNameHandling` | выбор типа данными | `None` или свой `SerializationBinder` |
| XML с DTD | XXE, расширение сущностей | запрет DTD |
| JSON | отказ в обслуживании размером и глубиной | лимиты |

## Подвохи

### Ограниченный Unpickler

```python
import io, pickle

class Payload:
    def __reduce__(self):
        return (print, ("code ran while loading",))

class Restricted(pickle.Unpickler):
    def find_class(self, module, name):
        raise pickle.UnpicklingError(f"forbidden {module}.{name}")

try: Restricted(io.BytesIO(pickle.dumps(Payload()))).load()
except pickle.UnpicklingError as e: print(e)
```

```text
forbidden builtins.print
```

Переопределение `find_class` закрывает доступ к функциям. Как только разрешаешь несколько имён, легко пропустить опасное, поэтому документация Python всё равно советует не считать это защитой от враждебных данных без тщательного анализа.

### Подпись не лечит всё

HMAC защищает от подмены, пока ключ секретен. Утёкший ключ превращает подписанный `pickle` в выполнение кода.

### Повторяющиеся поля

```python
import json

print(json.loads('{"a": 1, "a": 2}'))
```

```text
{'a': 2}
```

Если шлюз проверяет первое значение, а приложение берёт последнее, проверка обойдена.

### Глубина в Python

```python
import json

try: json.loads("[" * 100000)
except RecursionError: print("RecursionError")
```

```text
RecursionError
```

Перехватывай это исключение: иначе один запрос роняет обработчик.

## Компромиссы и альтернативы

- Схемы (Protocol Buffers, JSON Schema) дают проверку формы и версионирование, но требуют дисциплины.
- Строгий разбор ломает старых клиентов с лишними полями: вводи его постепенно.
- Отказаться от XML часто нельзя (SAML, документы офиса); тогда настраивай парсер явно и тестируй это.

## Вопросы с собеседований

**1. Чем опасна десериализация?**

<details><summary>Ответ</summary>

Данные могут выбрать типы и код, выполняемый при восстановлении объектов.

</details>

**2. Что такое gadget chain?**

<details><summary>Ответ</summary>

Цепочка существующих в приложении классов, которые при загрузке выполняют действие атакующего.

</details>

**3. Безопасен ли JSON?**

<details><summary>Ответ</summary>

Сам формат несёт только данные; опасность появляется, если тип выбирается по данным, и от объёма.

</details>

**4. Почему удалили `BinaryFormatter`?**

<details><summary>Ответ</summary>

Его нельзя было сделать безопасным для недоверенных данных.

</details>

**5. Что такое XXE?**

<details><summary>Ответ</summary>

Внешняя сущность XML, читающая файл или адрес при разборе.

</details>

**6. Как защититься от XXE?**

<details><summary>Ответ</summary>

Запретить DTD и внешнее разрешение ресурсов.

</details>

**7. Что такое billion laughs?**

<details><summary>Ответ</summary>

Вложенные сущности, разрастающиеся в огромный объём памяти.

</details>

**8. Поможет ли проверка после десериализации?**

<details><summary>Ответ</summary>

Не от выполнения кода: оно происходит во время загрузки.

</details>

**9. Чем опасны повторяющиеся ключи?**

<details><summary>Ответ</summary>

Разные компоненты читают разные значения.

</details>

**10. Где XML прячется неожиданно?**

<details><summary>Ответ</summary>

SVG, DOCX и XLSX, SAML, SOAP, файлы настроек.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| обмен данными | JSON или protobuf в заданный тип |
| YAML | `safe_load` |
| XML | DTD запрещён |
| лимиты | размер, глубина, число элементов |

## Связанные материалы

- [06 · SSRF](../06-ssrf/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Python: restricting globals](https://docs.python.org/3/library/pickle.html#restricting-globals)
- [Microsoft: Deserialization risks](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide)
- [PyYAML documentation](https://pyyaml.org/wiki/PyYAMLDocumentation)
