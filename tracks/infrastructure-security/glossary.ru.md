---
title: "Словарь: безопасность инфраструктуры"
lang: ru
track: infrastructure-security
kind: track
doc: glossary
slug: infrastructure-security
tags: [infrastructure-security, hardening, glossary]
versions: "Ubuntu 24.04, OpenSSL 3.5, Kubernetes 1.36, Python 3.14"
status: draft
updated: 2026-12-15
---

# Словарь: безопасность инфраструктуры

🌐 **Русский** · [English](glossary.en.md)

Краткие объяснения понятий. На сайте эти слова слегка подсвечены в тексте, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Поверхность атаки

<!-- match: поверхность атаки, поверхности атаки, поверхностью атаки -->

Всё, до чего может добраться атакующий: открытые порты, интерфейсы, учётные записи, зависимости. Меньше поверхность — меньше способов проникнуть. [Подробнее](modules/01-fundamentals/basics.ru.md)

## Эшелонированная защита

<!-- match: эшелонированная защита, эшелонированной защиты, defence in depth -->

Несколько независимых слоёв защиты: обход одного не открывает систему целиком. [Подробнее](modules/01-fundamentals/basics.ru.md)

## Минимальные привилегии

<!-- match: минимальные привилегии, минимальных привилегий, least privilege -->

Каждому субъекту даются только права, нужные для его задачи, и только на нужное время. [Подробнее](modules/01-fundamentals/basics.ru.md)

## Общая ответственность

<!-- match: общая ответственность, общей ответственности -->

Модель облака: провайдер отвечает за платформу, вы — за конфигурацию, права и данные. [Подробнее](modules/07-cloud-security/basics.ru.md)

## Усиление (hardening)

<!-- match: hardening, усиление хоста, усиление защиты -->

Приведение системы к безопасной конфигурации: обновления, минимум сервисов, строгие права, безопасные параметры. [Подробнее](modules/02-host-hardening/basics.ru.md)

## setuid

<!-- match: setuid -->

Бит прав, при котором программа запускается с правами владельца файла (часто root). Такие программы — цель повышения привилегий. [Подробнее](modules/02-host-hardening/basics.ru.md)

## sysctl

<!-- match: sysctl -->

Интерфейс параметров ядра Linux: ASLR, ограничения журнала ядра, защита от SYN-флуда. Значения нужно сохранять в `/etc/sysctl.d/`. [Подробнее](modules/02-host-hardening/basics.ru.md)

## auditd

<!-- match: auditd -->

Подсистема аудита Linux: записывает выбранные события ядра (доступ к файлам, системные вызовы) по правилам. [Подробнее](modules/02-host-hardening/basics.ru.md)

## Сегментация сети

<!-- match: сегментация сети, сегментации сети, сегментация -->

Деление сети на зоны с разными правилами, чтобы взлом одного узла не открывал всю сеть. [Подробнее](modules/03-network-security/basics.ru.md)

## Запрет по умолчанию

<!-- match: запрет по умолчанию, запрещено по умолчанию, default deny, deny by default -->

Политика, при которой разрешён только явно описанный трафик или доступ; всё остальное запрещено. [Подробнее](modules/03-network-security/basics.ru.md)

## Бастион

<!-- match: бастион, бастионный хост, bastion -->

Усиленный узел — единый вход в управляющую зону с подробным журналом. [Подробнее](modules/03-network-security/basics.ru.md)

## WireGuard

<!-- match: WireGuard -->

Современный VPN на Curve25519 и ChaCha20-Poly1305; пиры идентифицируются открытыми ключами, `AllowedIPs` задаёт маршруты. [Подробнее](modules/03-network-security/basics.ru.md)

## Боковое перемещение

<!-- match: боковое перемещение, бокового перемещения, lateral movement -->

Переход атакующего от одного взломанного узла к другим внутри сети. [Подробнее](modules/03-network-security/basics.ru.md)

## Шифрование конвертом

<!-- match: шифрование конвертом, шифрования конвертом, envelope encryption -->

Данные шифруются ключом данных, а он — мастер-ключом; смена мастер-ключа не требует перешифровывать данные. [Подробнее](modules/04-secrets-management/basics.ru.md)

## Схема Шамира

<!-- match: схема Шамира, разделение секрета, Shamir -->

Разделение секрета на n долей, из которых любые k восстанавливают его, а меньше k не дают ничего. [Подробнее](modules/04-secrets-management/basics.ru.md)

## Динамический секрет

<!-- match: динамический секрет, динамические секреты, динамических секретов -->

Учётные данные, создаваемые по запросу с ограниченным сроком (арендой) и отзываемые по его истечении. [Подробнее](modules/04-secrets-management/basics.ru.md)

## Ротация секретов

<!-- match: ротация, ротации секретов, ротация секретов -->

Плановая или внеплановая смена секрета без простоя; ограничивает окно использования утёкшего значения. [Подробнее](modules/04-secrets-management/basics.ru.md)

## Пространства имён (namespaces)

<!-- match: пространства имён, пространство имён, namespaces -->

Механизм ядра Linux, дающий процессу собственный вид PID, сети, монтирований и пользователей; основа контейнеров. [Подробнее](modules/05-container-security/basics.ru.md)

## Возможности (capabilities)

<!-- match: возможности ядра, capabilities, `CapEff` -->

Разбиение прав root на отдельные привилегии; процессу оставляют только нужные. [Подробнее](modules/05-container-security/basics.ru.md)

## seccomp

<!-- match: seccomp -->

Фильтр системных вызовов процесса; запрещает вызовы, не нужные приложению. [Подробнее](modules/05-container-security/basics.ru.md)

## no_new_privs

<!-- match: no_new_privs, NoNewPrivs -->

Флаг процесса, запрещающий получать новые права через setuid и файловые возможности; наследуется потомками. [Подробнее](modules/05-container-security/basics.ru.md)

## Rootless

<!-- match: rootless -->

Режим, в котором демон и контейнеры работают от обычного пользователя; root внутри контейнера отображается на непривилегированный UID. [Подробнее](modules/05-container-security/basics.ru.md)

## Pod Security Standards

<!-- match: Pod Security Standards, Pod Security Admission -->

Три профиля безопасности Pod'ов в Kubernetes: privileged, baseline, restricted; применяются метками пространства имён. [Подробнее](modules/06-kubernetes-security/basics.ru.md)

## NetworkPolicy

<!-- match: NetworkPolicy -->

Объект Kubernetes, ограничивающий сетевые соединения Pod'ов; работает только при поддержке CNI. [Подробнее](modules/06-kubernetes-security/basics.ru.md)

## Admission control

<!-- match: admission control, контроллер допуска, контроллеры допуска -->

Проверка и изменение объектов Kubernetes до записи в etcd; на нём строятся политики (Kyverno, Gatekeeper). [Подробнее](modules/06-kubernetes-security/basics.ru.md)

## IAM

<!-- match: IAM -->

Управление идентичностями и доступом в облаке: кто какие действия может выполнять над какими ресурсами. [Подробнее](modules/07-cloud-security/basics.ru.md)

## CSPM

<!-- match: CSPM -->

Cloud Security Posture Management: постоянная сверка конфигурации облака с эталонами. [Подробнее](modules/07-cloud-security/basics.ru.md)

## Инфраструктура как код (IaC)

<!-- match: IaC, инфраструктура как код, инфраструктуры как кода -->

Описание серверов, сетей и прав файлами, которые ревьюятся и применяются конвейером. [Подробнее](modules/08-iac-security/basics.ru.md)

## Дрейф (drift)

<!-- match: дрейф конфигурации, дрейф, drift -->

Расхождение реального состояния инфраструктуры и описывающего её кода. [Подробнее](modules/08-iac-security/basics.ru.md)

## Политика как код

<!-- match: политика как код, политики как код, policy as code -->

Правила безопасности, записанные кодом (например, Rego) и проверяемые автоматически. [Подробнее](modules/08-iac-security/basics.ru.md)

## SBOM

<!-- match: SBOM -->

Software Bill of Materials: машинный перечень компонентов артефакта; по нему находят системы, затронутые уязвимостью. [Подробнее](modules/09-supply-chain-and-artifacts/basics.ru.md)

## Provenance и SLSA

<!-- match: provenance, SLSA -->

Подписанное описание, из чего, где и кем собран артефакт; SLSA — уровни зрелости сборки. [Подробнее](modules/09-supply-chain-and-artifacts/basics.ru.md)

## Подмена зависимости

<!-- match: подмена зависимости, подмены зависимости, dependency confusion -->

Атака: во внешнем реестре публикуется пакет с внутренним именем и большей версией, и сборка берёт его. [Подробнее](modules/09-supply-chain-and-artifacts/basics.ru.md)

## Digest

<!-- match: digest, дайджест -->

Хэш содержимого артефакта; в отличие от тега, неизменяем. [Подробнее](modules/09-supply-chain-and-artifacts/basics.ru.md)

## CVE

<!-- match: CVE -->

Публичный идентификатор уязвимости (`CVE-ГОД-НОМЕР`); не оценка тяжести. [Подробнее](modules/10-vulnerability-management/basics.ru.md)

## CVSS

<!-- match: CVSS -->

Система оценки тяжести уязвимости от 0 до 10 по вектору метрик; описывает уязвимость, а не риск вашей среды. [Подробнее](modules/10-vulnerability-management/basics.ru.md)

## EPSS и KEV

<!-- match: EPSS, KEV -->

EPSS — вероятность эксплуатации в ближайшие 30 дней; KEV — каталог CISA уязвимостей, которые уже эксплуатируют. [Подробнее](modules/10-vulnerability-management/basics.ru.md)

## SIEM

<!-- match: SIEM -->

Система сбора, корреляции и анализа журналов с оповещениями. [Подробнее](modules/11-detection-and-monitoring/basics.ru.md)

## Falco

<!-- match: Falco -->

Детектор поведения процессов и контейнеров во время выполнения по правилам над системными вызовами. [Подробнее](modules/11-detection-and-monitoring/basics.ru.md)

## EDR

<!-- match: EDR -->

Endpoint Detection and Response: наблюдение за процессами и файлами на хостах и возможность изолировать узел. [Подробнее](modules/11-detection-and-monitoring/basics.ru.md)

## Precision правила

<!-- match: precision, точность правила -->

Доля истинных срабатываний среди всех срабатываний правила; низкая точность — шум. [Подробнее](modules/11-detection-and-monitoring/basics.ru.md)

## Сдерживание

<!-- match: сдерживание, сдерживания, containment -->

Этап реагирования: остановить распространение (изоляция, отзыв доступа), не теряя доказательства. [Подробнее](modules/12-incident-response/basics.ru.md)

## Цепочка хранения

<!-- match: цепочка хранения, цепочки хранения, chain of custody -->

Запись о том, кто, когда и что делал с доказательством; хэш-цепочка делает правку заметной. [Подробнее](modules/12-incident-response/basics.ru.md)

## mTLS

<!-- match: mTLS -->

Взаимный TLS: обе стороны предъявляют сертификаты; основа идентичности сервисов. [Подробнее](modules/13-pki-operations/basics.ru.md)

## SAN

<!-- match: SAN, Subject Alternative Name -->

Поле сертификата со списком допустимых имён; имя узла проверяется по нему, а не по CN. [Подробнее](modules/13-pki-operations/basics.ru.md)

## cert-manager

<!-- match: cert-manager -->

Контроллер Kubernetes, автоматически выпускающий и продлевающий сертификаты. [Подробнее](modules/13-pki-operations/basics.ru.md)

## Контроль и доказательство

<!-- match: доказательство аудита, доказательства аудита, evidence -->

Контроль — мера с владельцем и проверкой; доказательство — свежий артефакт, что она работает. [Подробнее](modules/14-compliance/basics.ru.md)

## SOC 2

<!-- match: SOC 2 -->

Отчёт аудитора о соответствии мер организации критериям доверия (безопасность и др.). [Подробнее](modules/14-compliance/basics.ru.md)

## ISO/IEC 27001

<!-- match: ISO 27001, ISO/IEC 27001 -->

Стандарт системы управления информационной безопасностью (ISMS) с сертификацией. [Подробнее](modules/14-compliance/basics.ru.md)
