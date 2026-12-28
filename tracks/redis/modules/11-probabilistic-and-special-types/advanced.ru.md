---
title: "Вероятностные и специальные типы: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geosearch, bloom-filter, cuckoo-filter, count-min-sketch, top-k, t-digest, redis-py]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Вероятностные и специальные типы: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0.

## Погрешность и память HyperLogLog

HyperLogLog с точностью около 0,81% занимает не больше 12 КБ независимо от числа элементов. Для небольшого числа элементов он начинает с компактного «разреженного» представления и переходит к полному, когда оно вырастает. Проверка на разных объёмах (ключ растёт, пока в него добавляют элементы `user:0` … `user:N-1`):

```python
import redis
r = redis.Redis(decode_responses=True); r.flushall()
for n in (1000, 10000, 100000):
    r.delete("h")
    pipe = r.pipeline(transaction=False)
    for i in range(n):
        pipe.pfadd("h", f"user:{i}")
        if i % 5000 == 4999: pipe.execute()
    pipe.execute()
    c = r.pfcount("h")
    print(f"n={n:>8} pfcount={c:>8} error={(c-n)/n*100:+.2f}% strlen={r.strlen('h')} memory={r.memory_usage('h')}")
```

```text
n=    1000 pfcount=    1007 error=+0.70% strlen=1910 memory=2580
n=   10000 pfcount=   10089 error=+0.89% strlen=12304 memory=14356
n=  100000 pfcount=   99471 error=-0.53% strlen=12304 memory=14356
```

Погрешность остаётся в пределах процента, а размер — 12 304 байта строки (14 356 байт с учётом накладных расходов) при объёмах от десяти тысяч. Для сравнения: множество из 100 000 таких элементов заняло 4 361 830 байт, то есть в 300 раз больше.

Практические следствия:

- Для ежедневных уникальных посетителей храните по HLL на день (`visitors:2026-12-08`) и объединяйте за неделю `PFCOUNT` с несколькими ключами или `PFMERGE`.
- HLL не умеет пересечения. Для «были и вчера, и сегодня» нужны битовые карты (если идентификаторы числовые) или множества.
- Разреженное представление действует, пока строка не превысит `hll-sparse-max-bytes` (по умолчанию 3000 байт).

## Аналитика на битовых картах

Битовые карты хорошо подходят для метрик «по дням». Один ключ на день, бит по числовому идентификатору пользователя:

```text
> BITOP AND retained active:2026-12-08 active:2026-12-09        (были оба дня)
> BITOP OR  any      active:2026-12-08 active:2026-12-09        (были хотя бы раз)
> BITOP XOR onlyone  active:2026-12-08 active:2026-12-09        (были ровно в один из дней)
> BITCOUNT retained
(integer) 1
> BITCOUNT any
(integer) 4
> BITCOUNT onlyone
(integer) 3
```

Из них получается аналитика: удержание (`AND`), охват (`OR`), прирост и отток (`XOR`). Миллион пользователей занимает 125 КБ на день.

`BITCOUNT` умеет считать по диапазону. По умолчанию границы — **в байтах**; режим `BIT` задаёт границы в битах:

```text
> BITCOUNT active:2026-12-08 0 0
(integer) 2
> BITCOUNT active:2026-12-08 1 1 BIT
(integer) 1
> BITCOUNT active:2026-12-08 0 5 BIT
(integer) 2
```

`0 0` — первый байт целиком (биты 0–7, там пользователи 1 и 5), `1 1 BIT` — только бит 1.

### Новые операции `BITOP` (Redis 8.2+)

К `AND`, `OR`, `XOR` и `NOT` добавлены `DIFF`, `DIFF1`, `ANDOR` и `ONE` (множественные формы с несколькими источниками). Пример для карт `a = {1, 5, 9}`, `b = {5, 7}`, `c = {1, 7}`:

```text
> BITOP DIFF d a b            (в a, но не в b)
> BITRANGEINTARRAY d 0 -1 BIT
1) (integer) 1
2) (integer) 9
> BITOP DIFF1 d1 a b          (в b, но не в a)
> BITRANGEINTARRAY d1 0 -1 BIT
1) (integer) 7
> BITOP ANDOR ao a b c        (в a и хотя бы в одной из b, c)
> BITRANGEINTARRAY ao 0 -1 BIT
1) (integer) 1
2) (integer) 5
> BITOP ONE one a b c         (ровно в одной из карт)
> BITRANGEINTARRAY one 0 -1 BIT
1) (integer) 9
```

`BITRANGEINTARRAY ключ начало конец [BYTE|BIT] [LIMIT n] [ZEROS]` (Redis 8.12) возвращает **номера** установленных битов (с `ZEROS` — сброшенных) в диапазоне. Это позволяет получить список идентификаторов, а не только их число:

```text
> BITRANGEINTARRAY a 0 -1 BIT
1) (integer) 1
2) (integer) 5
3) (integer) 9
> BITRANGEINTARRAY a 0 -1 BIT ZEROS LIMIT 4
1) (integer) 0
2) (integer) 2
3) (integer) 3
4) (integer) 4
```

## `BITFIELD`: целые числа внутри строки

`BITFIELD` читает и пишет **целые числа произвольной ширины** в произвольных местах строки: `u8` — беззнаковое 8-битное, `i5` — знаковое 5-битное. Это позволяет упаковать много маленьких счётчиков в один ключ. `#N` вместо смещения означает «N-й элемент данной ширины».

```text
> BITFIELD hits INCRBY u16 #0 1 INCRBY u16 #1 1
1) (integer) 1
2) (integer) 1
> BITFIELD hits INCRBY u16 #0 1 GET u16 #0 GET u16 #1
1) (integer) 2
2) (integer) 2
3) (integer) 1
```

Два 16-битных счётчика лежат рядом в одном ключе. Поведение при переполнении задаёт `OVERFLOW`:

```text
> BITFIELD c SET u8 0 250
1) (integer) 0
> BITFIELD c INCRBY u8 0 10                      (WRAP — по умолчанию)
1) (integer) 4
> BITFIELD c SET u8 0 250
> BITFIELD c OVERFLOW SAT INCRBY u8 0 10         (насыщение)
1) (integer) 255
> BITFIELD c SET u8 0 250
> BITFIELD c OVERFLOW FAIL INCRBY u8 0 10        (отказ)
1) (nil)
> BITFIELD c GET u8 0
1) (integer) 250
```

`WRAP` переходит через максимум (250 + 10 = 4 для `u8`), `SAT` упирается в 255, `FAIL` отказывается менять значение и возвращает `nil`. Для чтения без записи есть `BITFIELD_RO`.

## Гео-индекс: поиск и сохранение результата

`GEOSEARCH` ищет по кругу (`BYRADIUS`) или прямоугольнику (`BYBOX`) от точки (`FROMLONLAT`) или от члена индекса (`FROMMEMBER`):

```text
> GEOSEARCH cities FROMMEMBER Palermo BYRADIUS 300 km ASC COUNT 1 WITHDIST
1) 1) "Palermo"
   2) "0.0000"
> GEOSEARCH cities FROMLONLAT 14 38 BYBOX 400 400 km ASC
1) "Palermo"
2) "Catania"
```

Модификаторы: `ASC`/`DESC`, `COUNT n [ANY]`, `WITHCOORD`, `WITHDIST`, `WITHHASH`. Заметьте, что поиск `FROMMEMBER Palermo` включает сам `Palermo` с расстоянием 0.

`GEOSEARCHSTORE приёмник источник ...` записывает результат в сортированное множество; с `STOREDIST` в счёт кладётся расстояние, а не закодированная точка:

```text
> GEOSEARCHSTORE near cities FROMMEMBER Palermo BYRADIUS 300 km STOREDIST
(integer) 2
> ZRANGE near 0 -1 WITHSCORES
1) "Palermo"
2) "0"
3) "Catania"
4) "166.27415156960032"
```

Старые `GEORADIUS` и `GEORADIUSBYMEMBER` работают, но заменены на `GEOSEARCH`. Долгота ограничена диапазоном от −180 до 180, широта — примерно ±85,05; за границами `GEOADD` отвечает ошибкой:

```text
> GEOADD g 10 86 pole
(error) ERR invalid longitude,latitude pair 10.000000,86.000000
```

Флаги `GEOADD`: `NX` (только новые), `XX` (только существующие), `CH` (считать изменённые).

## Фильтры, счётчики частот, Top-K и t-digest

Эти структуры входят в Redis 8 и управляются командами с префиксами `BF.`, `CF.`, `CMS.`, `TOPK.`, `TDIGEST.`. В redis-py к ним ведут `r.bf()`, `r.cf()`, `r.cms()`, `r.topk()` и `r.tdigest()`:

```python
bf = r.bf(); bf.create("b", 0.01, 1000)
print(bf.add("b", "x"), bf.exists("b", "x"), bf.exists("b", "y"), bf.madd("b", "p", "q"), bf.info("b").capacity)
cf = r.cf(); cf.create("c", 1000); print(cf.add("c", "x"), cf.count("c", "x"))
cms = r.cms(); cms.initbydim("m", 2000, 5); print(cms.incrby("m", ["a"], [3]), cms.query("m", "a"))
tk = r.topk(); tk.reserve("t", 2, 50, 3, 0.9); tk.add("t", "a", "a", "b"); print(tk.list("t"), tk.list("t", withcount=True))
td = r.tdigest(); td.create("d"); td.add("d", [1, 2, 3, 4, 5]); print(td.quantile("d", 0.5))
```

```text
True True False [True, True] 1000
True 1
[3] [3]
['a', 'b'] ['a', 2, 'b', 1]
[3.0]
```

### Фильтр Блума

Реальная частота ложных срабатываний при заданных 1%: фильтр на 10 000 элементов (ошибка 0,01) наполнили 10 000 элементами и проверили 100 000 заведомо отсутствующих:

```text
false positives out of 100000 absent items: 521 (0.52%)
bloom size bytes: 13912
```

Фактическая ошибка (0,52%) не превысила заданную. Размер — около 14 КБ на 10 000 элементов, то есть ~11 бит на элемент.

Если элементов добавлено больше, чем заказанная ёмкость, фильтр по умолчанию **масштабируется**: добавляет новый слой (подслой), и размер растёт. С `NONSCALING` фильтр отказывается принимать лишнее:

```text
> BF.RESERVE bf2 0.01 100 NONSCALING
> BF.ADD bf2 i100
(error) non scaling filter is full
```

`BF.ADD` для несуществующего ключа создаёт фильтр с параметрами по умолчанию (ёмкость 100, ошибка 1%). `BF.INSERT` создаёт и наполняет за один вызов (`CAPACITY`, `ERROR`, `ITEMS`).

### Фильтр кукушки

**Фильтр кукушки** (cuckoo filter) умеет **удалять** элементы и считать повторные добавления:

```text
> CF.RESERVE cf 1000
> CF.ADD cf apple
> CF.ADD cf apple
(integer) 1
> CF.COUNT cf apple
(integer) 2
> CF.DEL cf apple
(integer) 1
> CF.COUNT cf apple
(integer) 1
> CF.ADDNX cf pear
(integer) 1
> CF.ADDNX cf pear
(integer) 0
```

`CF.ADD` позволяет добавлять один элемент много раз (счёт растёт), `CF.ADDNX` добавляет, только если элемента ещё нет. Расплата за удаление — немного больше памяти и риск удалить чужой элемент, если дважды удалить то, чего не добавляли.

### Count-Min Sketch

**Count-Min Sketch** (CMS) оценивает, сколько раз встретился элемент, в фиксированной памяти. Он **никогда не занижает** счёт, но может завысить.

```text
> CMS.INITBYDIM votes 2000 5
> CMS.INCRBY votes a 5 b 3
1) (integer) 5
2) (integer) 3
> CMS.INCRBY votes a 2
1) (integer) 7
> CMS.QUERY votes a b zzz
1) (integer) 7
2) (integer) 3
3) (integer) 0
```

Размер задают шириной и глубиной (`CMS.INITBYDIM`) или допустимой ошибкой и вероятностью (`CMS.INITBYPROB 0.001 0.01` создал таблицу шириной 2000 и глубиной 7). Несколько таблиц одинакового размера складывают командой `CMS.MERGE приёмник n источники... [WEIGHTS ...]`; приёмник должен **уже существовать** и иметь тот же размер:

```text
> CMS.INITBYDIM all 2000 5
> CMS.MERGE all 2 votes votes3
OK
> CMS.QUERY all a b
1) (integer) 17
2) (integer) 3
> CMS.MERGE all 2 votes votes3 WEIGHTS 1 2
OK
> CMS.QUERY all a
1) (integer) 27
```

Здесь у `votes` счёт `a` равен 7, у `votes3` — 10. Простое слияние даёт 17, с весами 1 и 2 — 7 + 2·10 = 27.

### Top-K

**Top-K** держит `k` самых частых элементов потока:

```text
> TOPK.RESERVE hot 3 50 3 0.9
OK
> TOPK.ADD hot a a a a b b b c c d e
1) (nil)   (и так для каждого из 11 элементов)
> TOPK.LIST hot WITHCOUNT
1) "a"
2) (integer) 4
3) "b"
4) (integer) 3
5) "c"
6) (integer) 2
> TOPK.QUERY hot a e
1) (integer) 1
2) (integer) 0
> TOPK.INCRBY hot z 10
1) "c"
```

`TOPK.RESERVE ключ k ширина глубина затухание` создаёт структуру. `TOPK.ADD` для каждого элемента возвращает вытесненный из списка элемент или `nil`, если вытеснения не было; `TOPK.INCRBY` возвращает вытесненные: добавление `z` с весом 10 выкинуло `c`. Счёт в Top-K тоже приблизителен.

### t-digest

**t-digest** оценивает **квантили** (процентили) потока чисел, например задержек:

```text
> TDIGEST.CREATE lat COMPRESSION 100
> TDIGEST.ADD lat 10 12 15 20 25 30 40 50 80 200
> TDIGEST.QUANTILE lat 0.5 0.9 0.99
1) "30"
2) "200"
3) "200"
> TDIGEST.CDF lat 30 100
1) "0.55"
2) "0.9"
> TDIGEST.MIN lat
"10"
> TDIGEST.MAX lat
"200"
> TDIGEST.TRIMMED_MEAN lat 0.1 0.9
"34"
```

`QUANTILE` отвечает «значение, ниже которого лежит доля q наблюдений», `CDF` — обратное: какая доля наблюдений не больше значения. `TRIMMED_MEAN` — среднее без крайних 10% с каждой стороны, устойчивое к выбросам. Несколько дайджестов объединяет `TDIGEST.MERGE`. Параметр `COMPRESSION` (по умолчанию 100) уравновешивает точность и память: чем он больше, тем точнее и тяжелее дайджест.

## Лучшие практики

- Выбирайте структуру под вопрос: «сколько» — HyperLogLog, «был ли» — фильтр Блума, «сколько раз» — CMS, «кто чаще» — Top-K, «какой процентиль» — t-digest.
- Для HyperLogLog делайте ключи по окнам времени и объединяйте их.
- Битовые карты — только для компактных числовых идентификаторов; для разреженных используйте множества.
- Фильтр Блума ёмкостью с запасом заказывайте заранее, а ложные «да» перепроверяйте.
- Не рассчитывайте на точные значения: закладывайте допустимую ошибку в требования.
- Структуры с префиксами `BF.`, `CF.` и другими входят в Redis 8; в старых версиях они требовали модуль (проверьте версию).

## Частые ошибки

- ❌ Ждать от HyperLogLog пересечения → ✅ битовые карты или множества.
- ❌ Считать, что `BITCOUNT a 0 5` считает биты 0–5 → ✅ по умолчанию границы в байтах (`BIT` меняет единицу).
- ❌ `CMS.MERGE` в несуществующий ключ → ✅ сначала создать приёмник того же размера.
- ❌ Ограничиться `BF.RESERVE` с маленькой ёмкостью и не следить за ростом → ✅ закладывайте запас.
- ❌ Удалять из фильтра Блума → ✅ фильтр кукушки.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md); [04 · Сортированные множества](../04-sorted-sets/overview.ru.md); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- [Вероятностные структуры в алгоритмах](../../../algorithms/modules/15-probabilistic-structures/overview.ru.md).

## Источники

- [HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/), [Bitmaps](https://redis.io/docs/latest/develop/data-types/bitmaps/), [Geospatial](https://redis.io/docs/latest/develop/data-types/geospatial/)
- [Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/), [Cuckoo filter](https://redis.io/docs/latest/develop/data-types/probabilistic/cuckoo-filter/), [Count-min sketch](https://redis.io/docs/latest/develop/data-types/probabilistic/count-min-sketch/), [Top-K](https://redis.io/docs/latest/develop/data-types/probabilistic/top-k/), [t-digest](https://redis.io/docs/latest/develop/data-types/probabilistic/t-digest/)
- [`BITOP`](https://redis.io/docs/latest/commands/bitop/), [`BITFIELD`](https://redis.io/docs/latest/commands/bitfield/), [`GEOSEARCH`](https://redis.io/docs/latest/commands/geosearch/)
