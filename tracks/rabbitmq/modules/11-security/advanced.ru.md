---
title: "Безопасность: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [rabbitmq, security, tls, certificates, openssl, ssl-options, change-password]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Безопасность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код запускался на RabbitMQ 4.4.1 (Docker) с pika 1.5.0 и Python с OpenSSL 3.5. Сертификаты ниже — **учебные одноразовые** (срок 2 дня); для рабочей системы используйте свой центр сертификации.

## Зачем TLS

Без TLS пароль и сообщения идут по сети открытым текстом. TLS шифрует соединение и позволяет клиенту проверить, что он говорит с настоящим брокером.

## Учебные сертификаты

Центр сертификации (CA) и сертификат сервера для `localhost`. Проверяющим клиентам (в том числе Python) нужны расширения: у CA — `basicConstraints` и `keyUsage`, у сервера — `subjectAltName`, `keyUsage`, `extendedKeyUsage`.

```bash
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.pem -days 2 \
  -subj "/CN=TestCA" -addext "basicConstraints=critical,CA:TRUE" \
  -addext "keyUsage=critical,keyCertSign,cRLSign" -addext "subjectKeyIdentifier=hash"
openssl req -newkey rsa:2048 -nodes -keyout server.key -out server.csr -subj "/CN=localhost"
printf "subjectAltName=DNS:localhost,IP:127.0.0.1\nkeyUsage=critical,digitalSignature,keyEncipherment\nextendedKeyUsage=serverAuth\nauthorityKeyIdentifier=keyid\nsubjectKeyIdentifier=hash\n" > ext.cnf
openssl x509 -req -in server.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out server.pem -days 2 -extfile ext.cnf
```

> Первый вариант CA без расширения `keyUsage` Python отверг: `CA cert does not include key usage extension`. Строгая проверка сертификатов в современном Python требует этих расширений; ослаблять её (`VERIFY_X509_STRICT`) не нужно — исправьте сертификат.

## Настройка брокера

Файл `/etc/rabbitmq/conf.d/20-tls.conf`:

```ini
listeners.ssl.default = 5671
ssl_options.cacertfile = /certs/ca.pem
ssl_options.certfile   = /certs/server.pem
ssl_options.keyfile    = /certs/server.key
ssl_options.verify     = verify_none
ssl_options.fail_if_no_peer_cert = false
```

Сертификаты положены в контейнер `docker cp`. Проверка слушателей:

```text
Interface: [::], port: 5672, protocol: amqp, purpose: AMQP 0-9-1 and AMQP 1.0
Interface: [::], port: 5671, protocol: amqp/ssl, purpose: AMQP 0-9-1 and AMQP 1.0 over TLS
```

`verify_none` означает, что брокер не требует сертификат от клиента (клиент проверяет брокера, а брокер клиента — нет).

## Клиент

```python
import ssl

def tls_conn(ctx, host="localhost", credentials=None):
    kw = {"credentials": credentials} if credentials else {}
    c = pika.Connection(pika.ConnectionParameters(
        "localhost", 5671, "/", ssl_options=pika.SSLOptions(ctx, host), **kw))
    return f"ok, open: {c.is_open}"

ctx = ssl.create_default_context(cafile="tls/ca.pem")
attempt("TLS with CA verification", lambda: tls_conn(ctx))
attempt("unknown CA", lambda: tls_conn(ssl.create_default_context()))            # only system CAs
attempt("wrong hostname", lambda: tls_conn(ctx, "wrong.example"))
attempt("plain AMQP to TLS port", lambda: pika.Connection(pika.ConnectionParameters(
    "localhost", 5671, "/", connection_attempts=1, socket_timeout=3)))
```

```text
TLS with CA verification -> ok, open: True
unknown CA -> AMQPConnectionWorkflowFailed
wrong hostname -> AMQPConnectionWorkflowFailed
plain AMQP to TLS port -> IncompatibleProtocolError StreamLostError: ('Transport indicated EOF',) (host='localhost', port=5671)
```

- С проверкой по нашему CA и верным именем хоста соединение открылось.
- Контекст без нашего CA (только системные центры) отклонил сертификат брокера.
- Неверное имя хоста (`wrong.example`) отклонено: имя проверяется по `subjectAltName`.
- Обычный AMQP на TLS-порт не работает.

Никогда не отключайте проверку (`ssl._create_unverified_context`) в рабочей системе: шифрование без проверки не защищает от подмены сервера.

## Взаимная аутентификация (mutual TLS)

Чтобы брокер требовал сертификат и от клиента, выдают клиентский сертификат тем же CA:

```bash
openssl req -newkey rsa:2048 -nodes -keyout client.key -out client.csr -subj "/CN=alice-cert"
printf "keyUsage=critical,digitalSignature\nextendedKeyUsage=clientAuth\nauthorityKeyIdentifier=keyid\nsubjectKeyIdentifier=hash\n" > cext.cnf
openssl x509 -req -in client.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out client.pem -days 2 -extfile cext.cnf
```

В конфигурации брокера меняют две строки:

```ini
ssl_options.verify     = verify_peer
ssl_options.fail_if_no_peer_cert = true
```

```python
ctx_client = ssl.create_default_context(cafile="tls/ca.pem")
ctx_client.load_cert_chain("tls/client.pem", "tls/client.key")
attempt("mutual TLS: client without certificate", lambda: tls_conn(ctx))
attempt("mutual TLS: client with certificate", lambda: tls_conn(ctx_client))
```

```text
mutual TLS: client without certificate -> IncompatibleProtocolError StreamLostError: ("Stream connection lost: SSLError(1, '[SSL: TLSV13_ALERT_CERTIFICATE_REQUIRED] tls
mutual TLS: client with certificate -> ok, open: True
```

Клиент без сертификата получил `TLSV13_ALERT_CERTIFICATE_REQUIRED`, с сертификатом подключился (проверено).

## Вход по сертификату

Плагин `rabbitmq_auth_mechanism_ssl` позволяет использовать сертификат как единственные учётные данные: механизм `EXTERNAL` игнорирует пароль, а имя пользователя берётся из сертификата (`ssl_cert_login_from`: `distinguished_name` по умолчанию, `common_name`, `subject_alternative_name`). Добавьте в конфигурацию:

```ini
ssl_cert_login_from = common_name
auth_mechanisms.1 = EXTERNAL
auth_mechanisms.2 = PLAIN
```

```python
sh("rabbitmq-plugins", "enable", "rabbitmq_auth_mechanism_ssl")
sh("rabbitmqctl", "add_user", "alice-cert", "unused")
sh("rabbitmqctl", "clear_password", "alice-cert")                  # the certificate is the only credential
sh("rabbitmqctl", "set_permissions", "-p", "/", "alice-cert", ".*", ".*", ".*")
# (restart the application after changing the configuration file)

external = pika.credentials.ExternalCredentials()
attempt("certificate login (EXTERNAL)", lambda: tls_conn(ctx_client, credentials=external))
```

```text
certificate login (EXTERNAL) -> ok, open: True
```

Брокер увидел соединение пользователя `alice-cert` (в API: `user: alice-cert`, проверено).

## Версии TLS

Версии ограничивают настройкой `ssl_options.versions`:

```ini
ssl_options.versions.1 = tlsv1.3
```

```python
def limited(max_version):
    c = ssl.create_default_context(cafile="tls/ca.pem")
    c.load_cert_chain("tls/client.pem", "tls/client.key")
    c.maximum_version = max_version
    return tls_conn(c, credentials=external)

attempt("server TLS 1.3 only, client up to TLS 1.2", lambda: limited(ssl.TLSVersion.TLSv1_2))
attempt("server TLS 1.3 only, client up to TLS 1.3", lambda: limited(ssl.TLSVersion.TLSv1_3))
```

```text
server TLS 1.3 only, client up to TLS 1.2 -> AMQPConnectionWorkflowFailed
server TLS 1.3 only, client up to TLS 1.3 -> ok, open: True
```

Наборы шифров здесь не рассматривались; по документации, для Erlang 26 и 27 по умолчанию включены TLS 1.3 и TLS 1.2.

Порт управления (15671) и межузловой обмен шифруются отдельными настройками (см. [документацию](https://www.rabbitmq.com/docs/ssl)); здесь они не настраивались.

## Смена пароля и отзыв доступа

Смена пароля и отзыв доступа действуют по-разному:

```python
def alive(c):
    try:
        c.channel().queue_declare("app.q", passive=True)
        return True
    except Exception:
        return False

sh("rabbitmqctl", "add_user", "dave", "pw3")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "dave", "^app\\..*", "^app\\..*", "^app\\..*")
sessions = {name: conn("dave", "pw3") for name in ("password", "permissions", "deleted")}
sh("rabbitmqctl", "change_password", "dave", "newpw")
print("after change_password: still open =", sessions["password"].is_open)
print("                       new login:", "ok" if conn("dave", "newpw").is_open else "?")
sh("rabbitmqctl", "clear_permissions", "-p", "shop", "dave")
time.sleep(1)
print("after clear_permissions: still open =", sessions["permissions"].is_open, "| operation allowed =", alive(sessions["permissions"]))
sh("rabbitmqctl", "delete_user", "dave")
time.sleep(2)
print("after delete_user: open =", [c.is_open for c in sessions.values()])
```

```text
after change_password: still open = True
                       new login: ok
after clear_permissions: still open = True | operation allowed = False
after delete_user: open = [False, False, False]
```

- **Смена пароля** (`change_password`): новый вход требует новый пароль, но уже открытое соединение остаётся. Документация предлагает после смены закрыть соединения командой `close_all_user_connections`.
- **Очистка прав** (`clear_permissions`): соединение остаётся, но операции перестают разрешаться (в тесте — уже через секунду; документация предупреждает, что из-за кэша это может занять время).
- **Удаление пользователя** (`delete_user`): все его соединения закрываются (проверено). Это рекомендуемый способ отозвать доступ.

## Лучшие практики

- TLS на клиентских и межузловых соединениях и на управлении.
- Проверка сертификата и имени хоста в клиенте.
- Отдельный пользователь и vhost на приложение; минимальные регулярные выражения.
- Удалить `guest`; секреты (пароли, ключи) — не в коде и не в репозитории.
- Сертификаты с ограниченным сроком и автоматическим обновлением.
- Закрыть порты брокера сетью: управление и межузловой порт — не в интернет.

## Частые ошибки

- ❌ Отключать проверку сертификата в клиенте → ✅ подключить свой CA.
- ❌ CA без `keyUsage` → ✅ нужные расширения.
- ❌ Хранить ключ в репозитории → ✅ секретное хранилище.
- ❌ Открывать порт 5672 в интернет → ✅ TLS 5671 и сетевые ограничения.
- ❌ Считать, что TLS заменяет права → ✅ нужны оба.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [09 · Мониторинг](../09-monitoring/advanced.ru.md) — порт управления и Prometheus
- Следующий модуль: [12 · Federation и Shovel](../12-federation-and-shovel/overview.ru.md)

## Источники

- [TLS Support](https://www.rabbitmq.com/docs/ssl)
- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Troubleshooting TLS](https://www.rabbitmq.com/docs/troubleshooting-ssl)
