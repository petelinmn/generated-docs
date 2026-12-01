---
title: "Безопасность: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Шифрование и маскирование

| Средство | От чего защищает | От чего нет |
|---|---|---|
| TLS соединения | перехват в сети | администратор сервера |
| TDE | кража файлов данных, журнала, копий | запросы через сервер; канал связи |
| Always Encrypted | сервер и его администраторы не видят значения; ключи вне базы | ограничивает запросы по зашифрованным столбцам |
| Dynamic Data Masking | случайный показ значений | **не защита от намеренного извлечения** |

После включения TDE сразу сделайте копию сертификата и закрытого ключа: без них базу не восстановить.

## Подвох маскирования

```sql
ALTER SECURITY POLICY sec.orders_policy WITH (STATE = OFF);
ALTER TABLE sales.orders ALTER COLUMN card ADD MASKED WITH (FUNCTION = 'partial(0,"XXXX-",4)');
REVOKE SELECT ON sales.orders (card) FROM app_user;
EXECUTE AS USER = 'app_user';
SELECT card FROM sales.orders WHERE id = 1;                      -- XXXX-1111
SELECT COUNT(*) FROM sales.orders WHERE card = '4111111111111111';  -- 1: the value is still testable
REVERT;
```

## SQL-инъекция

Параметризация обязательна ([модуль 07](../07-programmability/advanced.ru.md)); минимальные права ограничивают ущерб.

## Принципы

- Минимально необходимые права.
- Права — ролям, не людям.
- Аудит значимых действий (SQL Server Audit).
- Предпочитайте проверку подлинности средствами домена или Entra ID паролям в строках подключения.

## Компромиссы

RLS переносит правило в базу и действует для всех клиентов, но усложняет отладку и планы. Проверка в приложении проще, но её можно забыть в новом запросе.

## Вопросы с собеседований

**1. Логин и пользователь — разница?**

<details><summary>Ответ</summary>

Уровень сервера и уровень базы.

</details>

**2. `DENY` или `GRANT` из роли?**

<details><summary>Ответ</summary>

`DENY` перевешивает.

</details>

**3. Чем `REVOKE` отличается от `DENY`?**

<details><summary>Ответ</summary>

Убирает назначение, а не запрещает.

</details>

**4. Что такое цепочка владения?**

<details><summary>Ответ</summary>

При общем владельце права на объект внутри процедуры не проверяются.

</details>

**5. Что делает TDE?**

<details><summary>Ответ</summary>

Шифрует данные на диске.

</details>

**6. Подвох: защищает ли маскирование от администратора или запросов подбором?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Что дают предикаты `FILTER` и `BLOCK`?**

<details><summary>Ответ</summary>

Скрытие строк и запрет записи.

</details>

**8. Когда нужен Always Encrypted?**

<details><summary>Ответ</summary>

Когда сервер не должен видеть значения.

</details>

**9. Что сохранить при включении TDE?**

<details><summary>Ответ</summary>

Сертификат и закрытый ключ.

</details>

**10. Как дать право выполнить одно действие?**

<details><summary>Ответ</summary>

Процедура и `EXECUTE`.

</details>

## Шпаргалка

- Не `sa`.
- Роли и схемы.
- Параметры, не конкатенация.
- Ключи и сертификаты — в копиях.

## Источники

- [Transparent data encryption](https://learn.microsoft.com/sql/relational-databases/security/encryption/transparent-data-encryption?view=sql-server-ver16)
- [Always Encrypted](https://learn.microsoft.com/sql/relational-databases/security/encryption/always-encrypted-database-engine?view=sql-server-ver16)
- [Dynamic data masking](https://learn.microsoft.com/sql/relational-databases/security/dynamic-data-masking?view=sql-server-ver16)
- [SQL Server Audit](https://learn.microsoft.com/sql/relational-databases/security/auditing/sql-server-audit-database-engine?view=sql-server-ver16)

## Связанные материалы

- [Резервные копии](../12-backups-and-recovery/overview.ru.md)
