---
title: "Прикладные протоколы: экспертная теория"
lang: ru
track: cryptography
kind: module
doc: expert
slug: 13-protocols
part: 3
tags: [security, cryptography, end-to-end-encryption, secret-sharing, zero-knowledge]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Прикладные протоколы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Доказательство с нулевым разглашением** обладает тремя свойствами: полнота (честный доказывающий убедит), корректность (не знающий секрета не убедит, кроме как с малой вероятностью) и нулевое разглашение (проверяющий не узнаёт ничего, кроме истинности утверждения).

**Протокол Шнорра** доказывает знание `x` для `y = g^x`. Преобразование Фиата — Шамира заменяет случайный вызов проверяющего хешем, и доказательство становится неинтерактивным. Группа ниже крошечная: подделка угадыванием здесь вполне возможна.

```python
import hashlib
import secrets

p, q, g = 2039, 1019, 4                    # toy group: g has prime order q

def challenge(*values):
    data = ",".join(map(str, values)).encode()
    return int.from_bytes(hashlib.sha256(data).digest(), "big") % q

x = secrets.randbelow(q - 1) + 1           # secret
y = pow(g, x, p)                           # public

def prove():
    k = secrets.randbelow(q - 1) + 1
    t = pow(g, k, p)
    return t, (k + challenge(g, y, t) * x) % q

def verify(t, s):
    return pow(g, s, p) == t * pow(y, challenge(g, y, t), p) % p

t, s = prove()
print(verify(t, s), verify(t, (s + 1) % q))
```

```text
True False
```

## Справочник

| Конструкция | Что даёт | Где встречается |
|---|---|---|
| X3DH, PQXDH | начальный секрет с офлайн-получателем | мессенджеры |
| Double Ratchet | новые ключи на каждое сообщение | Signal и производные |
| MLS | групповые ключи | групповые чаты (RFC 9420) |
| Шамир | порог k из n | распечатывание хранилищ, резервные ключи |
| пороговая подпись | подпись без сборки ключа | кошельки, центры сертификации |
| обязательство | фиксация без раскрытия | аукционы, жребий |
| ZK-доказательства | проверка без раскрытия | подписи Шнорра, анонимные учётные данные |
| PAKE (OPAQUE) | вход по паролю без передачи пароля | аутентификация |
| гомоморфное шифрование | вычисления над шифротекстом | аналитика на чужих серверах |
| многосторонние вычисления | общий результат без раскрытия входов | совместная аналитика |

## Подвохи

### Одна доля не говорит ничего

```python
P = 2087                                   # tiny field to enumerate everything
x1, y1 = 1, 1234                           # a single share of a 2-of-n scheme

consistent = {secret for secret in range(P)
              for slope in [(y1 - secret) * pow(x1, -1, P) % P]}
print(len(consistent))
```

```text
2087
```

Каждому возможному секрету соответствует многочлен, проходящий через эту точку. Это стойкость без вычислительных предположений.

### Неверная доля не обнаруживается

```python
P = 2**127 - 1

def join2(a, b):
    (x1, y1), (x2, y2) = a, b
    return (y1 * x2 - y2 * x1) * pow(x2 - x1, -1, P) % P

good = [(1, 105), (2, 110)]                # f(x) = 100 + 5x
print(join2(*good))
print(join2(good[0], (2, 111)))            # a wrong share is accepted silently
```

```text
100
99
```

Схема Шамира не проверяет целостность. Нужны MAC, подписи или проверяемое разделение секрета.

### Повтор одноразового значения раскрывает секрет

```python
q = 1019
x, k = 777, 321                            # secret and a reused one-time value
c1, c2 = 100, 555                          # two different challenges
s1, s2 = (k + c1 * x) % q, (k + c2 * x) % q

recovered = (s1 - s2) * pow(c1 - c2, -1, q) % q
print(recovered)
```

```text
777
```

Та же беда, что и с [`k` в ECDSA](../11-attacks-and-pitfalls/expert.ru.md).

### Обязательство без случайности

```python
import hashlib

published = hashlib.sha256(b"yes").hexdigest()      # commitment without randomness
print([v for v in ("yes", "no") if hashlib.sha256(v.encode()).hexdigest() == published])
```

```text
['yes']
```

## Компромиссы и альтернативы

- **Сквозное шифрование и серверные функции:** поиск, модерация и восстановление доступа становятся сложнее.
- **Порог:** большой надёжнее против сговора, но хуже при потере долей.
- **Разделение секрета или пороговая подпись:** при разделении ключ в момент использования собирается целиком, при пороговой подписи — нет.
- **Продвинутые схемы:** гомоморфное шифрование и многосторонние вычисления мощны, но заметно дороже обычных.

## Вопросы с собеседований

**1. Чем сквозное шифрование отличается от TLS?**

<details><summary>Ответ</summary>

TLS защищает участок до сервера, сквозное — от отправителя до получателя.

</details>

**2. Что даёт храповик?**

<details><summary>Ответ</summary>

Прямую секретность по сообщениям; DH-часть — восстановление после компрометации.

</details>

**3. Как доверять ключу собеседника, полученному от сервера?**

<details><summary>Ответ</summary>

Сверить отпечаток по другому каналу; журналы прозрачности ключей.

</details>

**4. Что такое схема Шамира?**

<details><summary>Ответ</summary>

Порог k из n на интерполяции многочлена.

</details>

**5. Какие свойства у ZK-доказательства?**

<details><summary>Ответ</summary>

Полнота, корректность, нулевое разглашение.

</details>

**6. Зачем преобразование Фиата — Шамира?**

<details><summary>Ответ</summary>

Убрать интерактивность, получив вызов из хеша.

</details>

**7. Какие свойства у обязательства?**

<details><summary>Ответ</summary>

Скрытие значения и невозможность его подменить.

</details>

**8. Почему передавать пароль серверу не обязательно?**

<details><summary>Ответ</summary>

Протоколы PAKE подтверждают знание пароля без его передачи.

</details>

**9. Что видит сервер при сквозном шифровании?**

<details><summary>Ответ</summary>

Метаданные: кто, кому, когда, сколько.

</details>

**10. Что такое гомоморфное шифрование?**

<details><summary>Ответ</summary>

Вычисления над шифротекстом, результат которых после расшифровки равен вычислению над открытыми данными.

</details>

## Шпаргалка

| Нужно | Взять |
|---|---|
| защищённая переписка | Signal Protocol, MLS |
| ключ на несколько хранителей | Шамир с проверкой долей |
| зафиксировать выбор | обязательство со случайностью |
| вход без передачи пароля | OPAQUE |

## Связанные материалы

- [Обмен ключами](../07-key-exchange/overview.ru.md)
- [Теория вычислений](../../../theory-of-computation/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [RFC 8235: Schnorr Non-interactive Zero-Knowledge Proof](https://www.rfc-editor.org/rfc/rfc8235)
- [RFC 9420: Messaging Layer Security](https://www.rfc-editor.org/rfc/rfc9420)
- [RFC 9807: OPAQUE](https://www.rfc-editor.org/rfc/rfc9807)
- [Signal: The Double Ratchet Algorithm](https://signal.org/docs/specifications/doubleratchet/)
