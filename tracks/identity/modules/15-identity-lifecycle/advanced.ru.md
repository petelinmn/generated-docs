---
title: "Жизненный цикл идентичности: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
versions: "NIST SP 800-53 (AC, AU families), Python 3.14"
status: draft
updated: 2026-12-15
---

# Жизненный цикл идентичности: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Источник истины и события

Обычно источником данных о людях служит кадровая система: приём, перевод, увольнение порождают события, которые запускают процессы в каталоге и приложениях. Правила «роль → права» хранят в одном месте (модели авторизации); индивидуальные исключения — с владельцем и сроком.

## Роли и их жизненный цикл

Не только люди: роли, группы и права тоже устаревают. Пересматривайте состав ролей; удаляйте неиспользуемые права; не допускайте «взрыва ролей» ([модели авторизации](../05-authorization-models/advanced.ru.md)).

## Привилегированный доступ

- отдельные административные учётные записи, не повседневные;
- JIT с одобрением и причиной; срок минимален;
- запись сеансов и журнал действий;
- секреты (пароли, ключи) выдаются временно и ротируются после использования ([управление ключами](../../../cryptography/modules/10-key-management/advanced.ru.md)).

## Сервисные учётные записи

Они переживают людей и проекты. У каждой — владелец, назначение, срок пересмотра и ротация секретов; предпочтительна идентичность рабочей нагрузки вместо долгоживущих секретов ([сервисная аутентификация](../10-service-authentication/advanced.ru.md)).

## Журнал и соответствие

Журнал: кто (субъект, сервис), что (действие, объект), когда, результат; без секретов. Хранить отдельно от тех, кто его пишет, с ограниченным доступом и сроком хранения. Для доказательства соответствия нужны не только журналы, но и протоколы пересмотров: кто и когда подтвердил права.

## Метрики

Время отключения после увольнения; доля учётных записей без владельца; число расхождений по пересмотру; доля постоянных административных прав. Эти числа показывают здоровье процесса.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · логирование](../../../application-security/modules/13-logging-and-errors/basics.ru.md).

## Источники

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [NIST SP 800-63B-4: Digital Identity Guidelines, Authentication and Authenticator Management](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
