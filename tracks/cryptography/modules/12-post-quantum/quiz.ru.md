---
title: "Квиз: постквантовая криптография"
lang: ru
track: cryptography
kind: module
doc: quiz
slug: 12-post-quantum
part: 3
tags: [security, cryptography, post-quantum, ml-kem, ml-dsa, crypto-agility]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Квиз: постквантовая криптография

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что под наибольшей угрозой?

- A) AES-256
- B) SHA-256
- C) RSA-4096

<details><summary>Ответ</summary>

**C.** Длина ключа RSA не спасает от алгоритма Шора.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для чего нужен ML-KEM?

- A) для подписи
- B) для получения общего секрета
- C) для хеширования

<details><summary>Ответ</summary>

**B.** Для подписи служат ML-DSA и SLH-DSA; хеширование — задача SHA-2 и SHA-3.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Нужен ли квантовый компьютер, чтобы использовать ML-KEM?

<details><summary>Ответ</summary>

Нет, это обычные алгоритмы.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет код?

```python
from cryptography.hazmat.primitives.asymmetric import mlkem

key = mlkem.MLKEM768PrivateKey.generate()
secret, ciphertext = key.public_key().encapsulate()
print(len(secret), len(ciphertext))
```

<details><summary>Ответ</summary>

```text
32 1088
```

Секрет — 32 байта, шифротекст ML-KEM-768 — 1088.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Отметь верное про гибрид

- [ ] A) секрет выводится из обеих частей
- [ ] B) для взлома достаточно сломать одну
- [ ] C) сообщения становятся больше

<details><summary>Ответ</summary>

**A, C.** Ломать нужно обе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт после 2035 года по NIST IR 8547?

<details><summary>Ответ</summary>

Уязвимые к квантовым атакам алгоритмы с открытым ключом будут запрещены в стандартах NIST.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какие данные переводить первыми?

<details><summary>Ответ</summary>

Те, что должны оставаться секретными долго и передаются по каналам, которые могут записывать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое криптографическая гибкость на практике?

<details><summary>Ответ</summary>

Идентификатор алгоритма в формате, список разрешённых у проверяющего, отсутствие зашитых размеров.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Декапсуляция повреждённого шифротекста ML-KEM не бросила исключение. Это ошибка?

<details><summary>Ответ</summary>

Нет: это неявный отказ. Получен другой секрет, расхождение обнаружит протокол.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Устройства с прошивкой проживут 15 лет. Что заложить?

<details><summary>Ключевые пункты ответа</summary>

- Проверку постквантовой (или гибридной) подписи прошивки.
- Возможность заменить ключи и алгоритмы обновлением.
- Запас памяти под большие ключи и подписи.
- Защищённый загрузчик и запрет отката.

→ [Экспертная теория](expert.ru.md)

</details>
