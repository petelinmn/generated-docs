---
title: "05 · Networking: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 05 · Networking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Outbound traffic, troubleshooting and equivalents.

## Outbound internet access

A machine without a public address used to reach the internet anyway through an implicit Microsoft address that could change without notice. For new virtual networks created with API versions released after 31 March 2026, subnets are private by default (`defaultOutboundAccess` = false). Define the outbound path explicitly: NAT gateway, load balancer outbound rules or a public IP. A NAT gateway gives stable addresses that partners can put on their allow lists.

> ⚠️ Check: The change concerns new networks; the behaviour was not verified on a real subscription.

## Troubleshooting connectivity

1. What does the name resolve to: a public or a private address?
2. Is there a route (peering, route table, gateway)?
3. Which NSG rule matches on the subnet and on the interface? Network Watcher can check it.
4. Is the service's or application's own firewall blocking?
5. Is the application listening on the right port and address?

> ⚠️ Check: Network Watcher was not used.

## Design choices and equivalents

- Separate subnets for web, application and data with NSGs between them.
- Only the entry point faces outwards; databases and queues are private.
- One address plan for the whole organisation.
- The network is not the only defence: identity and permissions are still needed.

| Azure | AWS | Google Cloud |
|---|---|---|
| Virtual Network | VPC | VPC |
| NSG | security groups | firewall rules |
| Load Balancer | Network Load Balancer | Network Load Balancing |
| Application Gateway | Application Load Balancer | Cloud Load Balancing |
| Front Door | CloudFront, Global Accelerator | Cloud CDN, Cloud Load Balancing |
| Azure DNS | Route 53 | Cloud DNS |

An important difference: a Google Cloud VPC is global, while a VNet and an AWS VPC are regional.

> ⚠️ Check: The mappings are approximate; the global scope of Google Cloud VPCs was not checked against Google's documentation.

## Interview questions

<details><summary>1. How many usable addresses in a `/24`?</summary>

251\.

→ [basics](basics.en.md#vnets-and-the-address-plan)

</details>

<details><summary>2. Can a VNet span two regions?</summary>

No.

→ [basics](basics.en.md#vnets-and-the-address-plan)

</details>

<details><summary>3. Which wins: 100 allow or 200 deny?</summary>

100\.

→ [basics](basics.en.md#network-security-groups)

</details>

<details><summary>4. What does stateful mean?</summary>

Reply traffic is allowed automatically.

→ [basics](basics.en.md#statefulness-and-two-filtering-levels)

</details>

<details><summary>5. Is peering transitive?</summary>

No.

→ [advanced](advanced.en.md#peering-and-hybrid-connections)

</details>

<details><summary>6. Private versus service endpoint?</summary>

It gives a private IP in your network.

→ [advanced](advanced.en.md#private-access-to-paas)

</details>

<details><summary>7. Why does the app still use the public address after creating a private endpoint?</summary>

DNS is not configured.

→ [advanced](advanced.en.md#private-access-to-paas)

</details>

<details><summary>8. Front Door or Application Gateway?</summary>

Global or regional entry.

→ [advanced](advanced.en.md#load-balancers)

</details>

<details><summary>9. Why a NAT gateway?</summary>

An explicit outbound path with stable addresses.

→ [expert](expert.en.md#outbound-internet-access)

</details>

<details><summary>10. Where to start troubleshooting?</summary>

Name resolution.

→ [expert](expert.en.md#troubleshooting-connectivity)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Linux networking](../../../linux/modules/10-networking/overview.en.md)
- [Kubernetes Services](../../../kubernetes/modules/06-services/overview.en.md)
- [YARP](../../../system-design/libraries/yarp/overview.en.md)

## Sources

- [Virtual network FAQ](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-networks-faq)
- [Network security groups](https://learn.microsoft.com/en-us/azure/virtual-network/network-security-groups-overview)
- [Virtual network peering](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-peering-overview)
- [Private endpoints](https://learn.microsoft.com/en-us/azure/private-link/private-endpoint-overview)
- [Service endpoints](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-service-endpoints-overview)
- [Load balancing options](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/load-balancing-overview)
- [Default outbound access](https://learn.microsoft.com/en-us/azure/virtual-network/ip-services/default-outbound-access)
