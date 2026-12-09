---
title: "Словарь терминов: Облака"
lang: ru
track: cloud
kind: track
doc: glossary
slug: cloud
tags: [cloud, glossary]
versions: "Microsoft Azure; Azure CLI 2.90.0; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Облака

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Подписка

<!-- match: подписка, подписки, подписку, подпиской, подписок, subscription, subscriptions -->

Контейнер Azure для ресурсов и учёта затрат; граница доступа и квот. [Подробнее](modules/01-cloud-fundamentals/basics.ru.md)

## Группа ресурсов

<!-- match: группа ресурсов, группы ресурсов, группе ресурсов, группу ресурсов, группой ресурсов, resource group, resource groups -->

Логическая папка для ресурсов с общим жизненным циклом; удаление группы удаляет всё внутри. [Подробнее](modules/01-cloud-fundamentals/basics.ru.md)

## Регион

<!-- match: регион, региона, регионы, регионов, региону, регионом, регионе, region, regions -->

Географическая область с одним или несколькими дата-центрами. [Подробнее](modules/01-cloud-fundamentals/basics.ru.md)

## Зона доступности

<!-- match: зона доступности, зоны доступности, зону доступности, зон доступности, зонах доступности, availability zone, availability zones -->

Физически отдельный дата-центр внутри региона со своим питанием и сетью. [Подробнее](modules/13-reliability-and-disaster-recovery/basics.ru.md)

## Модель общей ответственности

<!-- match: модель общей ответственности, модели общей ответственности, shared responsibility -->

Провайдер отвечает за безопасность облака, клиент — за безопасность того, что в нём размещено. [Подробнее](modules/01-cloud-fundamentals/basics.ru.md)

## IaaS, PaaS, SaaS

<!-- match: =IaaS, =PaaS, =SaaS, =FaaS -->

Модели обслуживания: виртуальные машины, платформа для приложений, готовое ПО, функции. [Подробнее](modules/01-cloud-fundamentals/basics.ru.md)

## Entra ID

<!-- match: entra id, azure ad, azure active directory -->

Облачная служба идентификации Microsoft: пользователи, приложения, аутентификация. [Подробнее](modules/02-identity-and-access/basics.ru.md)

## RBAC

<!-- match: =RBAC, role-based access control -->

Доступ через роли: назначение связывает субъект, роль и область действия. [Подробнее](modules/02-identity-and-access/basics.ru.md)

## Управляемая идентичность

<!-- match: управляемая идентичность, управляемой идентичности, управляемую идентичность, управляемые идентичности, managed identity, managed identities -->

Идентичность, которую Azure сам создаёт и ротирует для ресурса; секреты в коде не нужны. [Подробнее](modules/02-identity-and-access/basics.ru.md)

## Service principal

<!-- match: service principal, service principals, субъект-служба, служебный субъект -->

Учётная запись приложения в каталоге, от имени которой оно получает доступ к ресурсам. [Подробнее](modules/02-identity-and-access/basics.ru.md)

## Виртуальная машина

<!-- match: виртуальная машина, виртуальной машины, виртуальные машины, виртуальных машин, виртуальную машину, virtual machine, virtual machines, =VM, =VMs -->

Эмулированный компьютер с собственной ОС, который вы администрируете сами. [Подробнее](modules/03-compute/basics.ru.md)

## Масштабирование

<!-- match: автомасштабирование, автомасштабирования, масштабирование, масштабирования, autoscale, autoscaling, scale set, scale sets, vmss -->

Автоматическое изменение числа экземпляров по нагрузке. [Подробнее](modules/03-compute/basics.ru.md)

## Blob Storage

<!-- match: blob storage, blob, blobs, контейнер blob -->

Объектное хранилище для больших неструктурированных данных: файлов, изображений, резервных копий. [Подробнее](modules/04-storage/basics.ru.md)

## Уровень доступа

<!-- match: уровень доступа, уровни доступа, access tier, access tiers -->

Горячий, холодный и архивный уровни: чем реже обращения, тем дешевле хранение и дороже доступ. [Подробнее](modules/04-storage/basics.ru.md)

## Избыточность

<!-- match: избыточность, избыточности, lrs, zrs, grs, gzrs, =LRS, =ZRS, =GRS -->

Сколько копий данных и где хранится: в одном дата-центре, в зонах или в другом регионе. [Подробнее](modules/04-storage/basics.ru.md)

## Виртуальная сеть

<!-- match: виртуальная сеть, виртуальной сети, виртуальные сети, виртуальных сетей, виртуальную сеть, virtual network, vnet, vnets -->

Изолированная частная сеть в облаке с подсетями и правилами маршрутизации. [Подробнее](modules/05-networking/basics.ru.md)

## Группа безопасности сети

<!-- match: =NSG, network security group, группа безопасности сети -->

Набор правил, разрешающих или запрещающих трафик к подсети или сетевому интерфейсу. [Подробнее](modules/05-networking/basics.ru.md)

## Private Endpoint

<!-- match: private endpoint, private endpoints, private link, приватная конечная точка -->

Частный IP-адрес в вашей сети для облачной службы, чтобы трафик не шёл через интернет. [Подробнее](modules/05-networking/basics.ru.md)

## Балансировщик нагрузки

<!-- match: балансировщик нагрузки, балансировщика нагрузки, балансировщики нагрузки, load balancer, application gateway, front door -->

Распределяет входящий трафик по нескольким экземплярам. [Подробнее](modules/05-networking/basics.ru.md)

## Cosmos DB

<!-- match: cosmos db, cosmosdb -->

Глобально распределённая многомодельная NoSQL-база Azure с настраиваемой согласованностью. [Подробнее](modules/06-databases/basics.ru.md)

## Единицы запросов

<!-- match: единицы запросов, единиц запросов, request units, request unit, =RU, =RUs -->

Условная валюта производительности Cosmos DB: стоимость операции выражается в RU. [Подробнее](modules/06-databases/basics.ru.md)

## Service Bus

<!-- match: service bus, event grid, event hubs, storage queue -->

Службы обмена сообщениями Azure: очереди и топики (Service Bus), события (Event Grid), потоки (Event Hubs). [Подробнее](modules/07-messaging/basics.ru.md)

## Dead-letter queue

<!-- match: dead-letter queue, dead-letter, dlq, очередь недоставленных -->

Подочередь для сообщений, которые не удалось обработать. [Подробнее](modules/07-messaging/basics.ru.md)

## Бессерверные вычисления

<!-- match: бессерверные вычисления, бессерверных вычислений, serverless, azure functions -->

Платформа сама управляет серверами и масштабом, вы платите за выполнение. [Подробнее](modules/08-serverless/basics.ru.md)

## Холодный старт

<!-- match: холодный старт, холодного старта, холодному старту, cold start, cold starts -->

Задержка первого вызова, пока платформа подготавливает новый экземпляр. [Подробнее](modules/08-serverless/basics.ru.md)

## Триггер и привязка

<!-- match: триггер, триггера, триггеры, триггеров, trigger, triggers, `binding`, bindings -->

Триггер запускает функцию по событию; привязка подключает входные и выходные данные. [Подробнее](modules/08-serverless/basics.ru.md)

## Container Apps

<!-- match: container apps, azure container apps, aks, azure kubernetes service -->

Управляемые платформы Azure для контейнеров: Container Apps — проще, AKS — полноценный Kubernetes. [Подробнее](modules/09-containers/basics.ru.md)

## Реестр контейнеров

<!-- match: реестр контейнеров, реестра контейнеров, container registry, acr -->

Хранилище образов контейнеров (Azure Container Registry). [Подробнее](modules/09-containers/basics.ru.md)

## Инфраструктура как код

<!-- match: инфраструктура как код, инфраструктуры как код, инфраструктуру как код, infrastructure as code, =IaC -->

Описание инфраструктуры в файлах, которые версионируются и применяются автоматически. [Подробнее](modules/10-infrastructure-as-code/basics.ru.md)

## Bicep

<!-- match: bicep, arm-шаблон, arm template, arm templates, terraform -->

Декларативный язык Azure для описания ресурсов; транслируется в ARM-шаблоны. Terraform — кросс-облачная альтернатива. [Подробнее](modules/10-infrastructure-as-code/basics.ru.md)

## Key Vault

<!-- match: key vault -->

Служба хранения секретов, ключей и сертификатов с аудитом доступа. [Подробнее](modules/11-secrets-and-configuration/basics.ru.md)

## App Configuration

<!-- match: app configuration, feature flag, feature flags -->

Централизованное хранилище настроек и флагов функций, изменяемых без развёртывания. [Подробнее](modules/11-secrets-and-configuration/basics.ru.md)

## Azure Monitor

<!-- match: azure monitor, application insights, log analytics, kql -->

Сбор метрик и логов, трассировки и оповещения; запросы пишутся на языке KQL. [Подробнее](modules/12-observability/basics.ru.md)

## SLA, RTO и RPO

<!-- match: =SLA, =RTO, =RPO -->

SLA — обещанная доступность; RTO — допустимое время восстановления; RPO — допустимая потеря данных по времени. [Подробнее](modules/13-reliability-and-disaster-recovery/basics.ru.md)

## Аварийное восстановление

<!-- match: аварийное восстановление, аварийного восстановления, disaster recovery, =DR, failover -->

План и механизмы возврата к работе после потери региона или службы. [Подробнее](modules/13-reliability-and-disaster-recovery/basics.ru.md)

## Microsoft Defender

<!-- match: defender for cloud, microsoft defender, zero trust, нулевое доверие -->

Defender for Cloud оценивает защищённость и ищет угрозы; нулевое доверие — подход «не доверять по умолчанию». [Подробнее](modules/14-security/basics.ru.md)

## Управление затратами

<!-- match: управление затратами, управления затратами, cost management, budget, budgets, reserved instances, резервирование -->

Бюджеты, оповещения и анализ расходов; резервирование снижает цену за обязательство на срок. [Подробнее](modules/15-cost-management/basics.ru.md)

## Azure Policy

<!-- match: azure policy, политика azure, management group, management groups, группа управления, landing zone -->

Правила, проверяющие и ограничивающие конфигурацию ресурсов; группы управления объединяют подписки. [Подробнее](modules/16-governance/basics.ru.md)

## Мультиоблако

<!-- match: мультиоблако, мультиоблака, мультиоблачный, multicloud, multi-cloud, lift and shift -->

Использование нескольких облачных провайдеров; lift and shift — перенос приложения без переделки. [Подробнее](modules/17-multicloud-and-migration/basics.ru.md)
