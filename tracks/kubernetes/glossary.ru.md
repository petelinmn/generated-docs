---
title: "Словарь терминов Kubernetes"
lang: ru
track: kubernetes
kind: track
doc: glossary
slug: kubernetes
tags: [kubernetes, glossary]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-09
---

# Словарь терминов Kubernetes

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Pod

<!-- match: pod, pods, поды, пода, подов, поду, подом, поде, подам, подами, подах -->

Минимальная единица запуска в Kubernetes: один или несколько контейнеров с общими сетью и томами, всегда на одной ноде. [Подробнее](modules/04-pods/basics.ru.md)

## Контейнер

<!-- match: контейнер, контейнера, контейнеры, контейнеров, контейнеру, контейнером, контейнере, контейнерах, контейнерами -->

Процесс, изолированный от остальной системы: ядро показывает ему свою файловую систему, сеть и список процессов. Запускается из образа. [Подробнее](modules/01-containers/basics.ru.md)

## Образ

<!-- match: образ, образа, образы, образов, образе, image -->

Неизменяемый шаблон контейнера: файлы приложения и метаданные запуска. Скачивается из реестра. [Подробнее](modules/01-containers/basics.ru.md)

## Нода

<!-- match: нода, ноды, ноду, ноде, нодой, нод, нодам, нодах, нодами, node, nodes -->

Машина кластера (физическая или виртуальная), на которой работают поды. [Подробнее](modules/02-architecture/basics.ru.md)

## Кластер

<!-- match: кластер, кластера, кластере, кластеры, кластеров, кластеру, кластером, cluster -->

Набор нод и управляющие компоненты (control plane), которые вместе выполняют приложения. [Подробнее](modules/02-architecture/basics.ru.md)

## kubelet

<!-- match: kubelet -->

Агент на каждой ноде: получает описания назначенных на неё подов, запускает контейнеры и сообщает об их состоянии. [Подробнее](modules/02-architecture/basics.ru.md)

## Scheduler

<!-- match: scheduler, default-scheduler, планировщик, планировщика -->

Компонент control plane, который выбирает ноду для нового пода с учётом ресурсов и ограничений. [Подробнее](modules/02-architecture/basics.ru.md)

## Контроллер

<!-- match: контроллер, контроллера, контроллеры, контроллеров, контроллером, controller -->

Цикл, который сравнивает желаемое состояние объектов с фактическим и исправляет расхождения. [Подробнее](modules/02-architecture/basics.ru.md)

## Манифест

<!-- match: манифест, манифеста, манифесты, манифестов, манифесте, манифестом -->

Файл (обычно YAML) с описанием объекта Kubernetes: что должно существовать. Применяется командой `kubectl apply`.

## kubectl

<!-- match: kubectl -->

Клиент командной строки: отправляет запросы к API server кластера. [Подробнее](modules/03-local-cluster-and-kubectl/basics.ru.md)

## kind

<!-- match: ~kind -->

Инструмент для локального кластера Kubernetes: каждая нода — контейнер Docker. [Подробнее](modules/03-local-cluster-and-kubectl/basics.ru.md)

## Namespace

<!-- match: namespace, неймспейс -->

Раздел кластера для объектов: имена уникальны внутри него, на него назначают права и квоты. [Подробнее](modules/10-namespaces-and-rbac/basics.ru.md)

## Метки

<!-- match: метки, меток, метками, label, labels -->

Пары «ключ — значение» на объектах. По ним другие объекты (Service, Deployment) выбирают нужные поды.

## Планирование

<!-- match: планирования, планирование -->

Выбор ноды, на которой будет работать под. [Подробнее](modules/18-scheduling/basics.ru.md)

## Фаза пода

<!-- match: фаза, фазы, фаз, `status.phase` -->

Крупное состояние пода в `status.phase`: `Pending`, `Running`, `Succeeded`, `Failed` или `Unknown`.

## Условия пода

<!-- match: conditions, `conditions` -->

Список отметок «да/нет» о прохождении этапов: назначен на ноду, инициализирован, готов принимать трафик.

## CrashLoopBackOff

<!-- match: CrashLoopBackOff -->

Контейнер раз за разом завершается, и kubelet делает всё большую паузу перед следующим запуском. Причину ищут в логах и коде выхода.

## restartPolicy

<!-- match: restartPolicy -->

Правило перезапуска контейнеров пода: `Always` (по умолчанию), `OnFailure` или `Never`.

## Init-контейнер

<!-- match: init-контейнер, init-контейнеры, init-контейнеров, init-контейнера -->

Контейнер, который выполняется до основных и должен успешно завершиться: подготовка файлов, ожидание зависимостей. [Подробнее](modules/04-pods/advanced.ru.md#init-контейнеры)

## Sidecar

<!-- match: sidecar, sidecar-контейнер -->

Вспомогательный контейнер рядом с основным в том же поде: сбор логов, прокси. [Подробнее](modules/04-pods/advanced.ru.md#нативный-sidecar)

## Probe

<!-- match: probe, probes, readiness probe, liveness probe, startup probe -->

Проверка, которую kubelet регулярно выполняет в контейнере: жив ли он, запустился ли, готов ли принимать трафик. [Подробнее](modules/11-probes-and-resources/basics.ru.md)

## Requests и limits

<!-- match: requests, limits -->

`requests` — сколько ресурсов зарезервировать при выборе ноды; `limits` — верхняя граница, которую контейнеру не дадут превысить. [Подробнее](modules/11-probes-and-resources/basics.ru.md)

## QoS-класс

<!-- match: QoS, BestEffort, Burstable, Guaranteed -->

Класс пода (`Guaranteed`, `Burstable`, `BestEffort`), который определяется по requests и limits и влияет на то, кого выселят первым при нехватке памяти. [Подробнее](modules/11-probes-and-resources/basics.ru.md)

## Service

<!-- match: Service -->

Постоянный адрес и DNS-имя для группы подов, выбранных по меткам. [Подробнее](modules/06-services/basics.ru.md)

## Deployment

<!-- match: Deployment -->

Объект, который держит заданное число одинаковых подов и обновляет их постепенно. [Подробнее](modules/05-deployments/basics.ru.md)

## ReplicaSet

<!-- match: ReplicaSet -->

Поддерживает заданное число копий пода. Обычно создаётся не вручную, а через Deployment. [Подробнее](modules/05-deployments/basics.ru.md)

## Job

<!-- match: Job -->

Объект для задачи, которая должна выполниться и завершиться; неудачные запуски повторяются. [Подробнее](modules/12-workloads/basics.ru.md)

## Volume

<!-- match: volume, volumes, тома, томов, emptyDir -->

Каталог, доступный контейнерам пода; переживает перезапуск контейнера. `emptyDir` живёт, пока существует под. [Подробнее](modules/08-storage/basics.ru.md)

## SIGTERM и SIGKILL

<!-- match: SIGTERM, SIGKILL -->

Сигналы остановки процесса: `SIGTERM` просит завершиться самому, `SIGKILL` убивает немедленно и не перехватывается.

## Grace period

<!-- match: terminationGracePeriodSeconds, grace period -->

Время, которое даётся поду на корректное завершение после `SIGTERM`; потом контейнеры убивают. По умолчанию 30 секунд.

## etcd

<!-- match: etcd -->

Хранилище «ключ — значение», где лежат все объекты кластера. [Подробнее](modules/02-architecture/basics.ru.md)

## API server

<!-- match: API server, kube-apiserver -->

Входная точка control plane: через него читают и изменяют все объекты кластера. [Подробнее](modules/02-architecture/basics.ru.md)

## cgroups

<!-- match: cgroup, cgroups -->

Механизм ядра Linux, который ограничивает и учитывает CPU, память и другие ресурсы группы процессов.

## containerd

<!-- match: containerd -->

Среда выполнения контейнеров на ноде: скачивает образы и запускает контейнеры по командам kubelet.

## Control plane

<!-- match: control plane -->

Управляющая часть кластера: API server, etcd, scheduler и controller manager. Решает, что и где должно работать. [Подробнее](modules/02-architecture/basics.ru.md)

## kube-proxy

<!-- match: kube-proxy -->

Компонент на каждой ноде, который настраивает сетевые правила, чтобы обращения к Service доходили до подов. [Подробнее](modules/06-services/basics.ru.md)

## kubeconfig

<!-- match: kubeconfig -->

Файл с адресами кластеров, учётными данными и контекстами, который читает `kubectl`. [Подробнее](modules/03-local-cluster-and-kubectl/basics.ru.md)

## Контекст kubectl

<!-- match: контекст, контекста, контексты, контекстов, контекстом -->
<!-- in: modules/03-local-cluster-and-kubectl, tools/kubectx-kubens, tools/k9s -->

Сочетание кластера, пользователя и namespace из kubeconfig, с которым сейчас работает `kubectl`. [Подробнее](modules/03-local-cluster-and-kubectl/basics.ru.md)

## Реестр образов

<!-- match: реестр, реестра, реестре, реестры, реестров, registry -->

Сервис, где хранят и откуда скачивают образы: Docker Hub, GitHub Container Registry и другие. [Подробнее](modules/01-containers/basics.ru.md)

## Слой образа

<!-- match: слой, слои, слоёв, слоя -->
<!-- in: modules/01-containers -->

Набор изменений файловой системы, из таких наборов складывается образ. Неизменившиеся слои берутся из кэша. [Подробнее](modules/01-containers/basics.ru.md)

## Dockerfile

<!-- match: Dockerfile -->

Текстовый рецепт сборки образа: базовый образ и шаги поверх него. [Подробнее](modules/01-containers/basics.ru.md)

## Rolling update

<!-- match: rolling update -->

Постепенная замена старых подов новыми, чтобы приложение оставалось доступным. [Подробнее](modules/05-deployments/basics.ru.md)

## Rollback

<!-- match: rollback, откат, отката -->

Возврат Deployment к одной из предыдущих ревизий. [Подробнее](modules/05-deployments/basics.ru.md)

## ClusterIP

<!-- match: ClusterIP -->

Тип Service по умолчанию: виртуальный IP, доступный только внутри кластера. [Подробнее](modules/06-services/basics.ru.md)

## NodePort

<!-- match: NodePort -->

Тип Service, который открывает один и тот же порт на всех нодах. [Подробнее](modules/06-services/basics.ru.md)

## LoadBalancer

<!-- match: LoadBalancer -->

Тип Service, для которого облако или аналог в кластере выдаёт внешний балансировщик с адресом. [Подробнее](modules/06-services/basics.ru.md)

## Headless Service

<!-- match: headless Service, headless-сервис -->

Service без общего IP (`clusterIP: None`): DNS отдаёт адреса самих подов. [Подробнее](modules/06-services/basics.ru.md)

## EndpointSlice

<!-- match: EndpointSlice, EndpointSlices -->

Список адресов подов, стоящих за Service. Его поддерживает контроллер по меткам и готовности подов. [Подробнее](modules/06-services/basics.ru.md)

## CoreDNS

<!-- match: CoreDNS -->

DNS-сервер кластера: даёт имена сервисам вида `service.namespace.svc.cluster.local`. [Подробнее](modules/06-services/basics.ru.md)

## ConfigMap

<!-- match: ConfigMap, ConfigMaps -->

Объект с несекретной конфигурацией, которую поды получают через переменные окружения или файлы. [Подробнее](modules/07-config-and-secrets/basics.ru.md)

## Secret

<!-- match: Secret, Secrets -->

Объект для паролей, токенов и ключей. Значения закодированы base64, а это не шифрование. [Подробнее](modules/07-config-and-secrets/basics.ru.md)

## PersistentVolume

<!-- match: PersistentVolume -->

Участок постоянного хранилища в кластере, живущий независимо от подов. [Подробнее](modules/08-storage/basics.ru.md)

## PersistentVolumeClaim

<!-- match: PersistentVolumeClaim, PVC -->

Заявка на хранилище: размер и режим доступа. Под использует том через неё. [Подробнее](modules/08-storage/basics.ru.md)

## StorageClass

<!-- match: StorageClass -->

Описание вида хранилища; по нему тома создаются автоматически. [Подробнее](modules/08-storage/basics.ru.md)

## CSI

<!-- match: CSI -->

Container Storage Interface — стандартный интерфейс, через который подключают драйверы хранилищ. [Подробнее](modules/08-storage/basics.ru.md)

## CNI

<!-- match: CNI -->

Container Network Interface — интерфейс сетевых плагинов, которые дают подам сеть и адреса. [Подробнее](modules/02-architecture/basics.ru.md)

## Ingress

<!-- match: Ingress -->

Правила HTTP-маршрутизации снаружи к сервисам по хосту и пути. Работают, только если в кластере есть Ingress-контроллер. [Подробнее](modules/09-ingress-and-gateway-api/basics.ru.md)

## Gateway API

<!-- match: Gateway API, HTTPRoute -->

Более новый набор объектов для маршрутизации трафика (`Gateway`, `HTTPRoute`), развитие идеи Ingress. [Подробнее](modules/09-ingress-and-gateway-api/basics.ru.md)

## RBAC

<!-- match: RBAC -->

Управление доступом на основе ролей: роль перечисляет разрешённые действия, привязка выдаёт её пользователю или ServiceAccount. [Подробнее](modules/10-namespaces-and-rbac/basics.ru.md)

## Role и ClusterRole

<!-- match: Role, ClusterRole, RoleBinding, ClusterRoleBinding -->
<!-- in: modules/10-namespaces-and-rbac -->

`Role` — набор прав в одном namespace, `ClusterRole` — на весь кластер или для переиспользования. Binding назначает роль субъекту. [Подробнее](modules/10-namespaces-and-rbac/basics.ru.md)

## ServiceAccount

<!-- match: ServiceAccount, ServiceAccounts -->

Учётная запись для программ внутри кластера: с ней под обращается к API. [Подробнее](modules/10-namespaces-and-rbac/basics.ru.md)

## ResourceQuota и LimitRange

<!-- match: ResourceQuota, LimitRange -->

`ResourceQuota` ограничивает суммарные ресурсы namespace, `LimitRange` задаёт границы и значения по умолчанию для отдельных подов и контейнеров. [Подробнее](modules/10-namespaces-and-rbac/basics.ru.md)

## OOMKilled

<!-- match: OOMKilled, OOM -->

Процесс убит ядром из-за нехватки памяти, обычно при превышении лимита контейнера. [Подробнее](modules/11-probes-and-resources/basics.ru.md)

## Throttling

<!-- match: throttling, троттлинг -->

Принудительное притормаживание контейнера, который упёрся в лимит CPU. [Подробнее](modules/11-probes-and-resources/basics.ru.md)

## StatefulSet

<!-- match: StatefulSet -->

Управляет подами с постоянными именами и собственными томами: базы данных, брокеры. [Подробнее](modules/12-workloads/basics.ru.md)

## DaemonSet

<!-- match: DaemonSet -->

Запускает по копии пода на каждой (или на выбранных) ноде: агенты логов и мониторинга. [Подробнее](modules/12-workloads/basics.ru.md)

## CronJob

<!-- match: CronJob -->

Создаёт Job по расписанию в формате cron. [Подробнее](modules/12-workloads/basics.ru.md)

## Helm-чарт

<!-- match: чарт, чарта, чарты, чартов, чарте, чартом, chart -->

Пакет Helm: шаблоны манифестов и значения по умолчанию. [Подробнее](modules/13-helm/basics.ru.md)

## Релиз Helm

<!-- match: релиз, релиза, релизы, релизов, release -->
<!-- in: modules/13-helm -->

Установленный в кластер экземпляр чарта; у него есть имя и история ревизий. [Подробнее](modules/13-helm/basics.ru.md)

## values

<!-- match: values.yaml -->

Параметры чарта Helm, которыми заполняются шаблоны. [Подробнее](modules/13-helm/basics.ru.md)

## Kustomize: base и overlay

<!-- match: overlay, overlays, оверлей, base -->
<!-- in: modules/14-kustomize -->

Base — общие манифесты, overlay — изменения поверх них для конкретного окружения. Без шаблонов. [Подробнее](modules/14-kustomize/basics.ru.md)

## HPA

<!-- match: HPA, HorizontalPodAutoscaler -->

HorizontalPodAutoscaler меняет число реплик по метрикам, например по загрузке CPU. [Подробнее](modules/15-autoscaling/basics.ru.md)

## VPA

<!-- match: VPA -->

VerticalPodAutoscaler подбирает requests и limits подов. Устанавливается отдельно. [Подробнее](modules/15-autoscaling/basics.ru.md)

## metrics-server

<!-- match: metrics-server -->

Собирает текущее потребление CPU и памяти для `kubectl top` и автомасштабирования. [Подробнее](modules/15-autoscaling/basics.ru.md)

## Prometheus

<!-- match: Prometheus -->

Система мониторинга, которая сама опрашивает приложения и хранит метрики; запросы пишут на PromQL. [Подробнее](modules/16-observability/basics.ru.md)

## NetworkPolicy

<!-- match: NetworkPolicy, NetworkPolicies -->

Правила, какой сетевой трафик подов разрешён. Действуют, только если их поддерживает сетевой плагин. [Подробнее](modules/17-security/basics.ru.md)

## securityContext

<!-- match: securityContext -->

Настройки прав пода или контейнера: пользователь, привилегии, capabilities, файловая система только для чтения. [Подробнее](modules/17-security/basics.ru.md)

## Pod Security Standards

<!-- match: Pod Security Standards, Pod Security Admission -->

Три уровня строгости для подов (`privileged`, `baseline`, `restricted`), которые можно применить к namespace. [Подробнее](modules/17-security/basics.ru.md)

## Taint и toleration

<!-- match: taint, taints, toleration, tolerations -->

Taint на ноде отталкивает поды, toleration в поде разрешает ему этот taint стерпеть. [Подробнее](modules/18-scheduling/basics.ru.md)

## Affinity

<!-- match: affinity, anti-affinity, podAntiAffinity, nodeAffinity -->

Правила притяжения (или отталкивания) подов к нодам и друг к другу. [Подробнее](modules/18-scheduling/basics.ru.md)

## Eviction

<!-- match: eviction, выселение, выселения -->

Выселение пода с ноды: при нехватке ресурсов или по запросу, например при обслуживании ноды. [Подробнее](modules/18-scheduling/basics.ru.md)

## Drain

<!-- match: drain -->

Освобождение ноды перед обслуживанием: её помечают недоступной и выселяют поды. [Подробнее](modules/18-scheduling/basics.ru.md)

## PodDisruptionBudget

<!-- match: PodDisruptionBudget, PDB -->

Ограничивает, сколько подов приложения можно одновременно выселить по плану. [Подробнее](modules/18-scheduling/basics.ru.md)

## CRD

<!-- match: CRD, CustomResourceDefinition, custom resource -->

CustomResourceDefinition добавляет в API свой тип объектов. [Подробнее](modules/19-crd-and-operators/basics.ru.md)

## Оператор

<!-- match: оператор, оператора, операторы, операторов, operator -->
<!-- in: modules/19-crd-and-operators -->

Контроллер для своих ресурсов, который автоматизирует эксплуатацию конкретной системы. [Подробнее](modules/19-crd-and-operators/basics.ru.md)

## Reconcile

<!-- match: reconcile, reconciliation, согласование -->

Один проход контроллера: прочитать желаемое и фактическое состояние и приблизить второе к первому. [Подробнее](modules/19-crd-and-operators/basics.ru.md)

## Finalizer

<!-- match: finalizer, finalizers -->

Отметка на объекте, не дающая удалить его, пока контроллер не выполнит очистку. [Подробнее](modules/21-troubleshooting/basics.ru.md)

## GitOps

<!-- match: GitOps -->

Подход, при котором желаемое состояние кластера хранится в Git, а агент в кластере применяет его. [Подробнее](modules/20-gitops/basics.ru.md)

## Argo CD

<!-- match: Argo CD -->

Инструмент GitOps: следит за репозиторием и синхронизирует с ним кластер. [Подробнее](modules/20-gitops/basics.ru.md)

## ImagePullBackOff

<!-- match: ImagePullBackOff, ErrImagePull -->

Ноде не удаётся скачать образ (неверное имя, нет доступа), и kubelet повторяет попытки с паузами. [Подробнее](modules/21-troubleshooting/basics.ru.md)

## kubeadm

<!-- match: kubeadm -->

Инструмент установки и обновления кластера Kubernetes на подготовленных машинах. [Подробнее](modules/21a-cluster-administration/basics.ru.md)

## Статический под

<!-- match: статический под, статические поды, статических подов, статического пода, статическими подами -->

Под, который kubelet запускает из файла на ноде без участия API server. [Подробнее](modules/21a-cluster-administration/basics.ru.md)
