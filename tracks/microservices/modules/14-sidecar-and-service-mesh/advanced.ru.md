---
title: "Sidecar и service mesh: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Sidecar и service mesh: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): sidecar, плоскость данных и управления, цена.

## Ambassador и адаптер

Родственные паттерны прокси рядом с сервисом:

| Паттерн | Роль |
|---|---|
| sidecar | расширяет сервис: сквозные задачи, трафик в обе стороны |
| ambassador | представляет клиента: обслуживает его исходящие вызовы (повторы, маршрутизация) |
| adapter | приводит интерфейс сервиса к ожидаемому (формат метрик, протокол) |

## Что даёт mesh

| Возможность | Описание |
|---|---|
| mTLS и идентичность | сертификаты выдаёт и обновляет плоскость управления ([10 · Безопасность](../10-security/overview.ru.md)) |
| повторы и таймауты | политика на уровне маршрута ([06 · Устойчивость](../06-resilience/overview.ru.md)) |
| маршрутизация | веса, канарейка, зеркалирование трафика ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)) |
| наблюдаемость | метрики и трассы без инструментирования кода ([09 · Наблюдаемость](../09-observability/overview.ru.md)) |
| авторизация | правила «кто кого может вызывать» ([10 · Безопасность](../10-security/overview.ru.md)) |

Трассы всё равно требуют передачи контекста приложением: прокси не знает, какой входящий запрос породил исходящий.

## Режимы развёртывания

- **Sidecar на каждом поде**: изоляция и простота модели, но память и задержка на каждый экземпляр.
- **Прокси на узле или без sidecar (ambient)**: меньше ресурсов, другая модель изоляции и отказов; зрелость зависит от реализации (⚠️ Проверить: состояние в вашей версии).

## Mesh и шлюз

Шлюз ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)) обрабатывает трафик «север–юг» (извне к системе), mesh — «восток–запад» (между сервисами). Они дополняют друг друга.

## Исключение сбоящих экземпляров

Прокси видит ответы каждого экземпляра и может перестать слать запросы тому, кто подряд отвечает ошибками (outlier detection).

```python
# Outlier ejection: a proxy stops sending requests to an instance that keeps failing.
def run(eject_after, max_ejected):
    failures = {"a": 0, "b": 0, "c": 0}
    ejected, errors, turn = set(), 0, 0
    for _ in range(300):
        pool = [i for i in failures if i not in ejected]
        instance = pool[turn % len(pool)]
        turn += 1
        if instance in broken:
            errors += 1
            failures[instance] += 1
            if failures[instance] >= eject_after and len(ejected) < max_ejected:
                ejected.add(instance)
        else:
            failures[instance] = 0      # only consecutive failures count
    return errors, sorted(ejected)

broken = {"b"}
print("no ejection    :", run(eject_after=10**9, max_ejected=0))
print("eject after 5  :", run(eject_after=5, max_ejected=1))
broken = {"a", "b", "c"}                # a shared dependency is down
print("all fail, cap 2:", run(eject_after=5, max_ejected=2))
```

Вывод:

```text
no ejection    : (100, [])
eject after 5  : (5, ['b'])
all fail, cap 2: (300, ['a', 'c'])
```

Без исключения ошибается каждый третий запрос. С исключением после пяти ошибок подряд пользователи видят только эти пять. Последняя строка — случай, когда сломана общая зависимость: исключение не помогает, все 300 запросов неудачны, а нагрузка сосредоточилась на одном экземпляре. Поэтому долю исключённых ограничивают.

Настоящие прокси возвращают экземпляр в пул через некоторое время и увеличивают паузу при повторном исключении; в модели этого нет. Названия настроек и значения по умолчанию различаются между mesh, их берут из документации своего.

## Когда использовать

| Ситуация | Подход |
|---|---|
| нужна единая политика mTLS | mesh |
| постепенный выпуск по весам | маршрутизация mesh |
| есть шлюз, но нет сервис-сервис политики | добавить mesh или библиотеку |
| ресурсы ограничены | прокси на узле или библиотека |
| не подходит: полагаться на mesh вместо идемпотентности | повторы в прокси опасны для неидемпотентных операций |

## Попробуйте сами

1. Чем ambassador отличается от sidecar?
2. Почему трассировка не работает целиком только на прокси?
3. Какой трафик обрабатывает шлюз, а какой mesh?

<details><summary>Ответы</summary>

1. Ambassador представляет клиента и обслуживает исходящие вызовы, sidecar шире: трафик в обе стороны и любые вспомогательные функции.
2. Прокси не знает, какой входящий запрос породил исходящий: контекст передаёт приложение.
3. Шлюз — внешний трафик в систему, mesh — трафик между сервисами.

</details>

## Типичные ошибки

- ❌ Повторы в прокси для неидемпотентных операций.
- ❌ Ожидать трассировку без передачи контекста.
- ❌ Не планировать обновление прокси.

## Связанные материалы

- [Предыдущий модуль: миграция с монолита](../13-migration/overview.ru.md)
- Следующий модуль: [15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)
- [Безопасность](../10-security/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Microsoft. Sidecar pattern](https://learn.microsoft.com/azure/architecture/patterns/sidecar)
- [Microsoft. Ambassador pattern](https://learn.microsoft.com/azure/architecture/patterns/ambassador)
- [Istio. What is Istio?](https://istio.io/latest/about/service-mesh/)
- [Linkerd. What is a service mesh?](https://linkerd.io/what-is-a-service-mesh/)
