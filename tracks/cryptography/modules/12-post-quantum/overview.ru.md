---
title: "Постквантовая криптография"
lang: ru
track: cryptography
kind: module
doc: overview
slug: 12-post-quantum
part: 3
levels: [1, 2, 3, 4]
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Постквантовая криптография

🌐 **Русский** · [English](overview.en.md)

## Коротко

Достаточно мощный квантовый компьютер алгоритмом Шора сломал бы RSA, Диффи — Хеллмана и эллиптические кривые. Постквантовые алгоритмы работают на обычных компьютерах, но опираются на задачи, для которых квантового ускорения не найдено. NIST стандартизовал ML-KEM, ML-DSA и SLH-DSA, и переход уже идёт.

## Ключевые идеи

- Под ударом асимметричные алгоритмы; симметричные и хеши в основном устоят.
- «Записать сейчас, расшифровать потом» делает обмен ключами срочным уже сегодня.
- ML-KEM — инкапсуляция ключа, ML-DSA и SLH-DSA — подписи.
- Переходят через гибриды: классика плюс постквантовая схема.
- Ключи и подписи заметно больше.
- Нужна криптографическая гибкость и опись того, где что используется.

## Минимальный пример

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

receiver = mlkem.MLKEM768PrivateKey.generate()
public_key = receiver.public_key()

shared, ciphertext = public_key.encapsulate()
print(len(public_key.public_bytes_raw()), len(ciphertext), len(shared))
print(receiver.decapsulate(ciphertext) == shared)
```

```text
1184 1088 32
True
```

## Когда применять, а когда нет

- ✅ Данные должны оставаться секретными много лет — гибридный обмен ключами сейчас.
- ✅ Новые долгоживущие системы и прошивки — заложить замену алгоритмов.
- ❌ Своя реализация постквантовых алгоритмов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | угроза, ML-KEM и ML-DSA в коде |
| [2. Продвинутая теория](advanced.ru.md) | размеры, гибриды, план и сроки перехода |
| [3. Экспертная теория](expert.ru.md) | решётки, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn cryptography 12-post-quantum level 5` |
| 6. Тесты | ещё не создан — `/learn cryptography 12-post-quantum level 6` |

## Связанные материалы

- Пререквизиты: [05 · Асимметричная криптография](../05-asymmetric-encryption/overview.ru.md), [06 · Цифровые подписи](../06-digital-signatures/overview.ru.md)
- Дальше: [13 · Прикладные протоколы](../13-protocols/overview.ru.md)
- Теория трудных задач: [теория вычислений](../../../theory-of-computation/overview.ru.md), [09 · классы сложности](../../../theory-of-computation/modules/09-complexity-classes/overview.ru.md)
