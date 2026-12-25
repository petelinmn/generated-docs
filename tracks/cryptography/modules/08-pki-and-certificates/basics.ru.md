---
title: "PKI и сертификаты: базовая теория"
lang: ru
track: cryptography
kind: module
doc: basics
slug: 08-pki-and-certificates
part: 2
tags: [security, cryptography, pki, x509, certificate, acme]
versions: "Python 3.15, cryptography 51"
status: draft
updated: 2026-12-24
---

# PKI и сертификаты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [цифровые подписи](../06-digital-signatures/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Модуль 06](../06-digital-signatures/basics.ru.md) показал, что подпись проверяется доверенным открытым ключом, а [модуль 07](../07-key-exchange/basics.ru.md) — что обмен ключами без проверки собеседника уязвим. Сертификаты отвечают на вопрос «чей это ключ». К концу модуля читатель умеет:

- прочитать сертификат: субъект, издатель, имена, срок;
- объяснить цепочку доверия от корня до сервера;
- проверить цепочку в коде и понять, почему проверка отвергает сертификат;
- понимать, почему важны хранилище доверия и срок действия.

## Модель: паспорт

**Сертификат** (X.509) — подписанное заявление «этот открытый ключ принадлежит этому имени». Аналогия — паспорт: данные владельца заверены органом, которому доверяют. **Центр сертификации** (certificate authority, CA) подписывает сертификаты своим закрытым ключом. Клиенту не нужно знать каждый сервер: он доверяет нескольким **корневым** центрам, а они подписывают **промежуточные**, которые выпускают сертификаты серверов. Получается **цепочка доверия**: сервер → промежуточный → корень. Набор корней, установленных у клиента, — **хранилище доверия** (trust store). Проверка включает подпись каждого звена, срок действия, назначение ключа и совпадение имени хоста с полем **SAN** (subject alternative name). Вся инфраструктура — выпуск, хранение, отзыв — называется **PKI** (public key infrastructure).

```mermaid
flowchart LR
  T["хранилище доверия<br/>(корни)"] --> R["Corp Root CA"]
  R -->|подписал| I["Corp Issuing CA"]
  I -->|подписал| L["api.corp.test"]
  L --> C["клиент проверяет<br/>подписи, срок, имя"]
```

## Зачем это нужно

[Обмен ключами](../07-key-exchange/overview.ru.md) защищает от подслушивания, но не от подмены. Клиенту нужно убедиться, что открытый ключ принадлежит именно тому серверу, к которому он обращается.

## Что внутри сертификата

Все примеры ниже используют одну вспомогательную функцию `make_cert`: она создаёт ключ и сертификат.

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key

root, root_key = make_cert("Root CA", ca=True, days=3650)
leaf, _ = make_cert("shop.test", root, root_key)

print(leaf.subject.rfc4514_string())
print(leaf.issuer.rfc4514_string())
print(leaf.extensions.get_extension_for_class(x509.SubjectAlternativeName).value.get_values_for_type(x509.DNSName))
print((leaf.not_valid_after_utc - leaf.not_valid_before_utc).days)
leaf.verify_directly_issued_by(root)
print("signature ok")
```

```text
CN=shop.test
CN=Root CA
['shop.test']
30
signature ok
```

## Цепочка доверия

Корневой CA хранят отключённым от сети и подписывают им несколько промежуточных. Промежуточные выпускают сертификаты серверов. Клиент заранее знает только корни.

```mermaid
flowchart LR
    R["Root CA"] --> I["Intermediate CA"] --> L["shop.test"]
```

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False, data_encipherment=False,
                          key_agreement=False, encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject).issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key()).serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()), critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(signer.public_key()),
                              critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]), critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]), critical=False))
    return builder.sign(signer, hashes.SHA256()), key
from cryptography.x509.verification import PolicyBuilder, Store, VerificationError

def check(leaf, intermediates, roots, host, when=None):
    builder = PolicyBuilder().store(Store(roots))
    if when:
        builder = builder.time(when)
    try:
        chain = builder.build_server_verifier(x509.DNSName(host)).verify(leaf, intermediates)
        return len(chain)
    except VerificationError:
        return "rejected"

root, root_key = make_cert("Root CA", ca=True, days=3650)
inter, inter_key = make_cert("Intermediate CA", root, root_key, ca=True, days=365)
leaf, leaf_key = make_cert("shop.test", inter, inter_key)

print(check(leaf, [inter], [root], "shop.test"))
print(check(leaf, [], [root], "shop.test"))
print(check(leaf, [inter], [root], "evil.test"))
print(check(leaf, [inter], [root], "shop.test", when=NOW + dt.timedelta(days=60)))
```

```text
3
rejected
rejected
rejected
```

Проверка прошла только в первом случае. Далее по порядку: не передан промежуточный, чужое имя, истёкший срок.

## Ошибки новичка

- ❌ Сервер отдаёт только свой сертификат → ✅ всю цепочку без корня.
- ❌ `verify=False` в клиенте → ✅ добавить нужный CA в доверенные.
- ❌ Узнавать об истечении срока от пользователей → ✅ автообновление и мониторинг.

## Подготовка к сценарию

Нужны Python 3.12 или новее и библиотека `cryptography` (`pip install cryptography`, проверка цепочек — версия 42 и новее). Запуск: `python app.py`. Вспомогательная функция `make_cert` показана полностью; она создаёт ключ и сертификат, остальное — проверка.

## Сценарий: внутренний центр сертификации компании

Компания выпускает сертификат для `api.corp.test` через двухуровневый центр сертификации: корневой `Corp Root CA` и выпускающий `Corp Issuing CA`. Клиенты доверяют только корню. Проверяются настоящий сертификат, чужое имя хоста, самозваный центр с тем же названием и срок действия.

`app.py`:

```python
import datetime as dt
from cryptography import x509
from cryptography.x509.oid import ExtendedKeyUsageOID, NameOID
from cryptography.hazmat.primitives import hashes
from cryptography.hazmat.primitives.asymmetric import ec
from cryptography.x509.verification import PolicyBuilder, Store, VerificationError

NOW = dt.datetime.now(dt.timezone.utc)

def make_cert(name, issuer=None, issuer_key=None, ca=False, days=30):
    key = ec.generate_private_key(ec.SECP256R1())
    subject = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, name)])
    signer = issuer_key or key
    usage = x509.KeyUsage(digital_signature=not ca, key_cert_sign=ca, crl_sign=ca,
                          content_commitment=False, key_encipherment=False,
                          data_encipherment=False, key_agreement=False,
                          encipher_only=False, decipher_only=False)
    builder = (x509.CertificateBuilder()
               .subject_name(subject)
               .issuer_name(issuer.subject if issuer else subject)
               .public_key(key.public_key())
               .serial_number(x509.random_serial_number())
               .not_valid_before(NOW - dt.timedelta(minutes=5))
               .not_valid_after(NOW + dt.timedelta(days=days))
               .add_extension(x509.BasicConstraints(ca=ca, path_length=None), critical=True)
               .add_extension(usage, critical=True)
               .add_extension(x509.SubjectKeyIdentifier.from_public_key(key.public_key()),
                              critical=False)
               .add_extension(x509.AuthorityKeyIdentifier.from_issuer_public_key(
                   signer.public_key()), critical=False))
    if not ca:
        builder = (builder
                   .add_extension(x509.SubjectAlternativeName([x509.DNSName(name)]),
                                  critical=False)
                   .add_extension(x509.ExtendedKeyUsage([ExtendedKeyUsageOID.SERVER_AUTH]),
                                  critical=False))
    return builder.sign(signer, hashes.SHA256()), key

def check(leaf, intermediates, roots, host, when=None):
    builder = PolicyBuilder().store(Store(roots))
    if when:
        builder = builder.time(when)
    try:
        chain = builder.build_server_verifier(x509.DNSName(host)).verify(leaf, intermediates)
        return f"trusted, chain of {len(chain)}"
    except VerificationError:
        return "rejected"

def days_left(cert, today):
    return (cert.not_valid_after_utc - today).days

# the company's own CA, installed as the only root in the client
root, root_key = make_cert("Corp Root CA", ca=True, days=3650)
inter, inter_key = make_cert("Corp Issuing CA", root, root_key, ca=True, days=365)
leaf, _ = make_cert("api.corp.test", inter, inter_key, days=30)

print("genuine:", check(leaf, [inter], [root], "api.corp.test"))
print("other host name:", check(leaf, [inter], [root], "api2.corp.test"))

# an attacker builds a CA with the very same name
fake_root, fake_key = make_cert("Corp Root CA", ca=True, days=3650)
fake_leaf, _ = make_cert("api.corp.test", fake_root, fake_key)
print("same CA name, other key:", check(fake_leaf, [], [root], "api.corp.test"))
print("trusting the fake root:", check(fake_leaf, [], [fake_root], "api.corp.test"))

# time
print("days left today:", days_left(leaf, NOW))
for d in (29, 31):
    when = NOW + dt.timedelta(days=d)
    print(f"day {d}:", check(leaf, [inter], [root], "api.corp.test", when))
```

```text
genuine: trusted, chain of 3
other host name: rejected
same CA name, other key: rejected
trusting the fake root: trusted, chain of 2
days left today: 29
day 29: trusted, chain of 3
day 31: rejected
```

### Разбор

- Цепочка из трёх сертификатов (сервер → выпускающий → корень) принята: `trusted, chain of 3`. Клиент получает от сервера лист и промежуточный, а корень уже лежит в его хранилище доверия.
- Для другого имени (`api2.corp.test`) сертификат отвергается: имя хоста сверяется с полем `SubjectAlternativeName`, а не с произвольным текстом.
- Злоумышленник создал центр с тем же названием `Corp Root CA`, но другим ключом. Его сертификат отвергается: доверие определяется не именем, а подписью, проверяемой ключом корня из хранилища. Если же клиент добавил в доверенные поддельный корень, сертификат принимается (`chain of 2`): хранилище — единственная точка опоры, потому его состав защищают.
- Осталось `29` дней из 30 (округление вниз). На 29-й день проверка проходит, на 31-й — `rejected`: просроченный сертификат недействителен, поэтому срок отслеживают и обновляют заранее.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| публичный сайт | сертификат публичного центра (например, ACME) | самоподписанный: браузеры не доверяют |
| внутренние сервисы компании | собственный CA, корень в хранилище доверия | отключение проверки |
| взаимная аутентификация сервисов (mTLS) | сертификаты клиента и сервера | общие пароли |
| частая смена и короткий срок | автоматический выпуск и обновление | ручное продление раз в год |
| отдельный сервис в разработке | локальный CA или самоподписанный сертификат | `verify=False` в продукте |
| подпись данных, а не хоста | [цифровая подпись](../06-digital-signatures/overview.ru.md) | сертификат без нужды |

Сравнение с аналогами: Сертификаты X.509 — иерархическая модель доверия: единицы корней доверяют тысячам издателей. Альтернативы: «сеть доверия» PGP (ключи подписывают друг друга) и закрепление ключей, когда клиент знает ожидаемый ключ заранее (как `known_hosts` в SSH, [Linux](../../../linux/modules/16-security/overview.ru.md)). Сертификаты служебных компонентов кластера, их выпуск и ротация — тема [безопасности Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md). Как сертификат используется в рукопожатии, — [TLS](../09-tls/overview.ru.md); хранение закрытых ключей — [управление ключами](../10-key-management/overview.ru.md).

## Попробуйте сами

1. Вызовите `check(leaf, [], [root], "api.corp.test")`, не передавая промежуточный сертификат. Какой результат?
2. Выпустите лист с `days=90`. Что покажут `days left today` и проверка на 31-й день?
3. Передайте в хранилище доверия оба корня: `[root, fake_root]`. Что произойдёт с `fake_leaf`?

<details>
<summary>Ответы</summary>

1. `rejected`: клиент не может построить цепочку от листа до корня без промежуточного звена. Поэтому сервер отдаёт лист вместе с промежуточными сертификатами (но без корня).
2. Останется `89` дней, а на 31-й день проверка пройдёт: `trusted, chain of 3`. Срок листа важен, и короткие сроки с автоматическим обновлением уменьшают ущерб от утечки.
3. `fake_leaf` будет принят: хранилище доверия определяет, кому верят, и добавленный корень становится доверенным. Поэтому состав хранилища нельзя менять без контроля.

</details>

## Итоги

- Сертификат — подписанная связь «имя ↔ открытый ключ».
- Доверие строится цепочкой от корня из хранилища клиента через промежуточные центры к серверу.
- Проверка включает подписи, срок действия, назначение и имя хоста из SAN.
- Название центра ничего не значит: решает подпись, проверяемая ключом доверенного корня.
- Хранилище доверия и срок действия — места, где чаще всего возникают ошибки; отключать проверку нельзя.

**Дальше:** как сертификат и обмен ключами складываются в рукопожатие, — [TLS в модуле 09](../09-tls/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [cryptography: X.509 reference](https://cryptography.io/en/latest/x509/reference/)
- [cryptography: X.509 verification](https://cryptography.io/en/latest/x509/verification/)
- [RFC 5280: X.509 PKI Certificate and CRL Profile](https://www.rfc-editor.org/rfc/rfc5280)
