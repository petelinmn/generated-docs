---
title: "02 · Identity and access: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 02 · Identity and access: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Who, what and where.

## Principals

| Principal | For whom |
|---|---|
| User | a person |
| Group | a set of users; easier to grant access to |
| Service principal | an application or automation with its own credentials |
| Managed identity | an Azure resource's identity whose secrets the platform handles |

They all live in Microsoft Entra ID (formerly Azure Active Directory). Authentication answers "who is it", authorization answers "what may it do".

## Roles and scopes

A role assignment binds a principal, a role definition and a scope: management group, subscription, resource group or resource. Permissions are inherited downwards.

| Role | May |
|---|---|
| `Owner` | everything, including assigning roles |
| `Contributor` | manage resources but not assign roles |
| `Reader` | only read |
| `User Access Administrator` | read and manage access |

Assign the narrowest role at the narrowest scope: least privilege.

## Managed identity

| | System-assigned | User-assigned |
|---|---|---|
| Created | together with the resource | as a separate resource |
| Deleted | with the resource | only explicitly |
| Resources | one | may be several |

User-assigned is convenient when access must be granted in advance or shared between instances: the identity and its roles survive recreating the application.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Secrets and environments in CI](../../../cicd/modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Azure RBAC overview](https://learn.microsoft.com/en-us/azure/role-based-access-control/overview)
- [Role definitions](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-definitions)
- [Privileged built-in roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles/privileged)
- [RBAC limits](https://learn.microsoft.com/en-us/azure/role-based-access-control/troubleshoot-limits)
- [Managed identities](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/overview)
- [Credential chains in .NET](https://learn.microsoft.com/en-us/dotnet/azure/sdk/authentication/credential-chains)
- [Workload identity federation](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation)
