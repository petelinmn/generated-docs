---
title: "Квиз: симметричное шифрование"
lang: ru
track: cryptography
kind: module
doc: quiz
slug: 03-symmetric-encryption
part: 1
tags: [security, cryptography, encryption, aes-gcm, aead, nonce]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Квиз: симметричное шифрование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нужно для расшифровки AES-GCM?

- A) только ключ
- B) ключ, nonce и шифротекст с тегом (и те же AAD)
- C) открытый и закрытый ключи
- D) пароль пользователя

<details><summary>Ответ</summary>

**B.** C относится к асимметричной криптографии.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт при изменении одного бита шифротекста GCM?

- A) изменится один бит результата
- B) расшифрование отвергнет сообщение
- C) вернётся мусор без ошибки
- D) ничего

<details><summary>Ответ</summary>

**B.** Тег не сойдётся, будет `InvalidTag`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
from cryptography.fernet import Fernet

f = Fernet(Fernet.generate_key())
print(f.decrypt(f.encrypt(b"ok")))
```

<details><summary>Ответ</summary>

```text
b'ok'
```

Один ключ шифрует и расшифровывает.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Найди ошибку

```python
from cryptography.hazmat.primitives.ciphers.aead import AESGCM

box = AESGCM(AESGCM.generate_key(256))
NONCE = b"\x00" * 12

def seal(data):
    return NONCE + box.encrypt(NONCE, data, None)

print(len(seal(b"abc")))
```

<details><summary>Ответ</summary>

Постоянный nonce. Нужно `nonce = os.urandom(12)` внутри `seal`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какие режимы сами по себе не обнаруживают подмену?

- [ ] A) CBC
- [ ] B) CTR
- [ ] C) GCM
- [ ] D) ECB

<details><summary>Ответ</summary>

**A, B, D.** Только GCM из списка аутентифицирует данные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем передавать идентификатор пользователя в AAD?

- A) чтобы зашифровать его
- B) чтобы шифротекст нельзя было перенести в запись другого пользователя
- C) чтобы nonce был уникален
- D) чтобы сократить тег

<details><summary>Ответ</summary>

**B.** AAD не шифруется, но входит в проверку тега.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что раскроет режим ECB на изображении с большими однотонными областями?

<details><summary>Ответ</summary>

Контуры: одинаковые блоки пикселей превращаются в одинаковые блоки шифротекста.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как организовать смену ключей?

<details><summary>Ответ</summary>

Хранить идентификатор ключа вместе с nonce и шифротекстом (защитив его как AAD), новые данные шифровать новым ключом, старые перешифровывать постепенно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что даёт `AESGCMSIV`?

- A) отменяет необходимость ключа
- B) при повторе nonce раскрывает только то, что сообщения совпадают
- C) скрывает длину
- D) обходится без тега

<details><summary>Ответ</summary>

**B.** Это устойчивость к неправильному использованию nonce, но не повод повторять его намеренно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как зашифровать файл на 50 ГБ?

<details><summary>Ключевые пункты ответа</summary>

- Не держать всё в памяти: делить на фрагменты.
- У каждого фрагмента уникальный nonce, номер и признак последнего в AAD.
- Защита от перестановки и усечения.
- Готовый формат или библиотека лучше своей схемы.

</details>
