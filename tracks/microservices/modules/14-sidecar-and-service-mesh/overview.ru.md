---
title: "Sidecar и service mesh"
lang: ru
track: microservices
kind: module
doc: overview
slug: 14-sidecar-and-service-mesh
part: 3
levels: [1, 2, 3, 4]
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sidecar и service mesh

🌐 **Русский** · [English](overview.en.md)

## Коротко

Повторы, шифрование, метрики, маршрутизацию нужны каждому сервису. Писать их в каждом сервисе на каждом языке дорого и приводит к расхождениям. Паттерн sidecar выносит их в прокси рядом с сервисом, а service mesh объединяет такие прокси под общим управлением: политика меняется в одном месте и доходит до всех. Платой становятся дополнительная задержка, ресурсы и сложность эксплуатации.

## Ключевые идеи

- Сквозные задачи (повторы, таймауты, mTLS, метрики) не относятся к бизнес-логике.
- Sidecar — отдельный процесс-прокси рядом с каждым экземпляром сервиса.
- Сервис общается с прокси, а прокси — с другими прокси; код сервиса остаётся простым.
- Service mesh = плоскость данных (прокси) + плоскость управления (политики).
- Политику (mTLS, повторы, маршруты) меняют централизованно, без пересборки сервисов.
- Цена: задержка на каждом переходе, память на прокси, новая сложность.
- Mesh оправдан при многих сервисах и языках; для малой системы хватит библиотеки.

## Минимальный пример

```python
# Sidecar: a proxy next to the service handles retries and telemetry, so the service code stays plain.
import random
random.seed(5)

class Payment:                              # business code: knows nothing about retries or metrics
    def __init__(self): self.calls = 0
    def charge(self, amount):
        self.calls += 1
        if random.random() < 0.4:
            raise ConnectionError("temporary failure")
        return f"charged {amount}"

class Sidecar:                              # cross-cutting concerns live here
    def __init__(self, target, retries=3):
        self.target, self.retries = target, retries
        self.metrics = {"requests": 0, "retries": 0, "errors": 0}
    def call(self, method, *args):
        self.metrics["requests"] += 1
        for attempt in range(self.retries + 1):
            try:
                return getattr(self.target, method)(*args)
            except ConnectionError:
                if attempt < self.retries:
                    self.metrics["retries"] += 1
        self.metrics["errors"] += 1
        return "failed"

svc = Payment()
proxy = Sidecar(svc)
results = [proxy.call("charge", 10) for _ in range(20)]
print("ok:", sum(r.startswith("charged") for r in results), "of 20")
print("sidecar metrics:", proxy.metrics)
print("service saw calls:", svc.calls)
```

Вывод:

```text
ok: 20 of 20
sidecar metrics: {'requests': 20, 'retries': 12, 'errors': 0}
service saw calls: 32
```

## Когда применять, а когда нет

- ✅ Десятки сервисов на разных языках: единые повторы, mTLS и метрики без правки кода.
- ✅ Нужна централизованная политика безопасности и трафика.
- ❌ Малая система из нескольких сервисов: библиотека проще.
- ❌ Строгие требования к задержке: каждый переход через прокси добавляет время.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | sidecar и плоскость управления на моделях, цена прокси |
| [2. Продвинутая](advanced.ru.md) | ambassador, прокси без sidecar (ambient), сравнение с библиотекой, маршрутизация |
| [3. Экспертная](expert.ru.md) | подвохи mesh, эксплуатация, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: миграция с монолита](../13-migration/overview.ru.md)
- Следующий модуль: [15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)
- [Безопасность](../10-security/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
