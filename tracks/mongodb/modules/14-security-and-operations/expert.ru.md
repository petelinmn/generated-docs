---
title: "Безопасность и эксплуатация: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Безопасность и эксплуатация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Механизмы аутентификации

По умолчанию SCRAM-SHA-256; также x.509, LDAP и OIDC (Enterprise/Atlas). Узлы набора проверяют друг друга через keyfile или x.509.

## Модель прав

Роль — набор привилегий «действие на ресурсе» плюс наследуемые роли. Встроенные: `read`, `readWrite`, `dbAdmin`, `userAdmin`, `clusterAdmin`, `root`. Для приложения делают свою роль с минимумом действий.

## Инъекции

Операторы в пользовательском вводе (`{$ne: null}`) и `$where` с JavaScript — основные пути; проверяйте типы и отключайте серверный JavaScript, если он не нужен (`security.javascriptEnabled: false`).

## Справочник

| Настройка | Смысл |
|---|---|
| `security.authorization: enabled` | включить права |
| `net.bindIp` | на каких адресах слушать |
| `net.tls` | TLS |
| `auditLog` | аудит (Enterprise/Atlas) |

| Команда | Назначение |
|---|---|
| `db.createUser`, `db.createRole`, `db.grantRolesToUser` | доступ |
| `mongodump`, `mongorestore` | логические копии |
| `db.currentOp()`, `db.killOp()` | текущие операции |

## Подвохи

### Подвох 1. `--bind_ip_all` и открытый порт

База без пароля в интернете — частая причина утечек.

### Подвох 2. `root` для приложения

Уязвимость приложения становится полным доступом к кластеру.

### Подвох 3. Пароль в строке подключения в репозитории

Секреты — через переменные окружения или vault.

## Чек-лист code review

- [ ] Аутентификация включена
- [ ] Роли минимальны
- [ ] TLS и закрытая сеть
- [ ] Секреты вне кода
- [ ] Восстановление из копии проверено
- [ ] Обновления и мониторинг запланированы

## Вопросы с собеседований

**1. Что включить в первую очередь?**

<details><summary>Ответ</summary>

Аутентификацию.

</details>

**2. Что такое RBAC?**

<details><summary>Ответ</summary>

Права через роли.

</details>

**3. Встроенные роли?**

<details><summary>Ответ</summary>

`read`, `readWrite`, `dbAdmin`, `root` и другие.

</details>

**4. Как узлы доверяют друг другу?**

<details><summary>Ответ</summary>

Keyfile или x.509.

</details>

**5. Подвох: достаточно ли репликации вместо бэкапа?**

<details><summary>Ответ</summary>

Нет: удаление тоже реплицируется.

</details>

**6. Что такое PITR?**

<details><summary>Ответ</summary>

Восстановление на момент времени.

</details>

**7. Что такое CSFLE?**

<details><summary>Ответ</summary>

Шифрование полей на стороне клиента.

</details>

**8. Где инъекции?**

<details><summary>Ответ</summary>

Операторы и `$where` из ввода.

</details>

**9. Чем плох `root` у приложения?**

<details><summary>Ответ</summary>

Избыточные права.

</details>

**10. Как обновлять без простоя?**

<details><summary>Ответ</summary>

Rolling upgrade: secondary по очереди, затем stepDown.

</details>

## Шпаргалка

```text
auth on, bindIp restricted, TLS, least-privilege roles
backup: dump (small) / snapshots + PITR (large); test restores
replication is not backup
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Security checklist](https://www.mongodb.com/docs/manual/administration/security-checklist/)
- [MongoDB Manual: Role-based access control](https://www.mongodb.com/docs/manual/core/authorization/)
- [MongoDB Manual: TLS/SSL](https://www.mongodb.com/docs/manual/tutorial/configure-ssl/)
- [MongoDB Manual: Backup methods](https://www.mongodb.com/docs/manual/core/backups/)
- [MongoDB Manual: Client-Side Field Level Encryption](https://www.mongodb.com/docs/manual/core/csfle/)
