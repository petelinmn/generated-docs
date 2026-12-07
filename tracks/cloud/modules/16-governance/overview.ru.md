---
title: "16 · Управление и стандарты"
lang: ru
track: cloud
kind: module
doc: overview
slug: 16-governance
part: 3
levels: [1, 2, 3, 4]
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-07
---

# 16 · Управление и стандарты

🌐 **Русский** · [English](overview.en.md)

> Когда команд и подписок много, правила нельзя держать в головах. Management groups дают иерархию, RBAC отвечает «кто может», Azure Policy — «что разрешено создать», а landing zone задаёт готовое основание.

## Коротко

Правило Azure Policy вычислялось собственной маленькой моделью на C#, а не службой. Management groups, политики и блокировки не создавались.

## Ключевые идеи

- Политики и роли наследуются вниз по иерархии.
- RBAC ограничивает людей, Policy — свойства ресурсов.
- Новую политику начинают с `audit`, потом `deny`.
- `deny` не исправляет уже созданное.
- Блокировка защищает ресурс, но не данные в нём.

## Минимальный пример

```text
Tenant root group
├── Platform            identity, connectivity, management subscriptions
└── Workloads
    ├── Corp            internal applications
    └── Online          internet-facing applications
        └── subscription → resource group → resources
```

## Когда использовать и когда нет

| Нужно | Средство |
|---|---|
| Кто может действовать | RBAC |
| Какие ресурсы и настройки допустимы | Azure Policy |
| Не дать удалить важное | resource lock |
| Найти владельца и расходы | теги |
| Единое основание для новых команд | landing zone |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | иерархия, роли и политики, блокировки |
| [2. Продвинутая теория](advanced.ru.md) | эффекты, соответствие, теги, landing zones |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 16-governance level 5` |
| 6. Тесты | пока не создан — `/learn cloud 16-governance level 6` |

## Связанные материалы

- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [10 · Инфраструктура как код](../../modules/10-infrastructure-as-code/overview.ru.md)
- [14 · Безопасность](../../modules/14-security/overview.ru.md)
- [15 · Стоимость](../../modules/15-cost-management/overview.ru.md)
- [Namespaces и RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
