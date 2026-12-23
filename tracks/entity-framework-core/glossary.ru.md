---
title: "Словарь терминов: Entity Framework Core"
lang: ru
track: entity-framework-core
kind: track
doc: glossary
slug: entity-framework-core
tags: [ef-core, orm, glossary]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-23
---

# Словарь терминов: Entity Framework Core

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## ORM

<!-- match: ORM, объектно-реляционное отображение, объектно-реляционного отображения -->

Библиотека, которая связывает объекты программы со строками таблиц: строит SQL и собирает объекты из результата. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## DbContext

<!-- match: DbContext, DbContext-а, контекст базы данных -->

Центральный класс EF Core: сеанс работы с базой, единица работы; выполняет запросы, отслеживает изменения и сохраняет их. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## DbSet

<!-- match: DbSet -->

Вход в запросы к одному типу сущности и таблица в модели; имя таблицы по умолчанию берётся из имени свойства. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Сущность

<!-- match: сущность, сущности, сущностей, сущностью, entity, entities -->

Класс, который EF Core отображает на таблицу; его экземпляр соответствует строке. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Провайдер

<!-- match: провайдер, провайдера, провайдеры, провайдеров, provider -->

Пакет, который подключает EF Core к конкретной СУБД (SQLite, PostgreSQL, SQL Server) и генерирует её диалект SQL. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Единица работы

<!-- match: единица работы, единицу работы, единицы работы, unit of work -->

Набор операций, которые выполняются как одно целое: изменения копятся и сохраняются одной транзакцией. [Подробнее](modules/01-orm-and-dbcontext/advanced.ru.md)

## Пулинг контекстов

<!-- match: пулинг контекстов, пулинг DbContext, пул контекстов, пула контекстов, `AddDbContextPool`, `AddPooledDbContextFactory`, context pooling, DbContext pooling -->

Повторное использование экземпляров `DbContext`: после освобождения состояние сбрасывается, и объект возвращается в пул. [Подробнее](modules/01-orm-and-dbcontext/advanced.ru.md)

## Соглашения модели

<!-- match: соглашения, соглашений, соглашениям, соглашениями, convention -->

Конвенции построителя модели: правила, по которым EF Core выводит ключи, имена и обязательность без настройки. [Подробнее](modules/02-modeling-basics/basics.ru.md)

## Fluent API

<!-- match: Fluent API -->

Настройка модели вызовами `ModelBuilder` в `OnModelCreating`; сильнее соглашений и атрибутов. [Подробнее](modules/02-modeling-basics/basics.ru.md)

## Атрибуты данных

<!-- match: data annotations, атрибуты данных -->

Атрибуты на классах и свойствах (`[Key]`, `[Required]`, `[MaxLength]`), которые настраивают модель. [Подробнее](modules/02-modeling-basics/basics.ru.md)

## Составной ключ

<!-- match: составной ключ, составного ключа, составным ключом, composite key -->

Первичный ключ из нескольких столбцов, например `(OrderId, LineNumber)`. [Подробнее](modules/02-modeling-basics/advanced.ru.md)

## Альтернативный ключ

<!-- match: альтернативный ключ, альтернативного ключа, alternate key -->

Уникальное ограничение, которое EF Core считает ключом: на него можно ссылаться внешним ключом. [Подробнее](modules/02-modeling-basics/advanced.ru.md)

## IQueryable

<!-- match: IQueryable -->

Описание запроса в виде дерева выражений: выполняется при перечислении, а не при построении. [Подробнее](modules/03-querying-with-linq/basics.ru.md)

## Отложенное выполнение

<!-- match: отложенное выполнение, отложенного выполнения, отложенным выполнением, deferred execution -->

Запрос выполняется при перечислении (`ToList`, `foreach`, `Count`), а не при построении цепочки операторов. [Подробнее](modules/03-querying-with-linq/basics.ru.md)

## Проекция

<!-- match: проекция, проекции, проекцию, проекцией, projection -->

`Select` в новый тип: выбираются только нужные столбцы, объекты не отслеживаются. [Подробнее](modules/03-querying-with-linq/basics.ru.md)

## Дерево выражений

<!-- match: дерево выражений, дерева выражений, деревья выражений, expression tree -->

Структура данных, в которую компилятор превращает лямбду для `IQueryable`; провайдер разбирает её и строит SQL. [Подробнее](modules/03-querying-with-linq/expert.ru.md)

## Клиентская оценка

<!-- match: клиентская оценка, клиентской оценки, client evaluation -->

Выполнение части запроса в памяти приложения, а не в базе; допустимо только во внешней проекции или после `AsEnumerable()`. [Подробнее](modules/03-querying-with-linq/advanced.ru.md)

## SaveChanges

<!-- match: SaveChanges -->

Метод контекста: отправляет накопленные изменения в базу одной транзакцией и возвращает число затронутых строк. [Подробнее](modules/04-saving-data/basics.ru.md)

## Состояние сущности

<!-- match: состояние сущности, состояния сущностей, `EntityState` -->

Одно из значений Detached, Unchanged, Added, Modified, Deleted: по нему трекер решает, какую команду отправить. [Подробнее](modules/04-saving-data/basics.ru.md)

## ExecuteUpdate / ExecuteDelete

<!-- match: `ExecuteUpdate`, `ExecuteDelete` -->

Массовые UPDATE и DELETE одной командой, мимо трекера и без SaveChanges. [Подробнее](modules/04-saving-data/advanced.ru.md)

## Внешний ключ

<!-- match: внешний ключ, внешнего ключа, внешние ключи, `HasForeignKey` -->

Столбец зависимой таблицы, ссылающийся на ключ главной; в EF Core это свойство вроде CustomerId. [Подробнее](modules/05-relationships/basics.ru.md)

## Навигационное свойство

<!-- match: навигация, навигации, навигационное свойство, навигационные свойства -->

Свойство класса, ссылающееся на связанную сущность или коллекцию (Order.Customer, Customer.Orders). [Подробнее](modules/05-relationships/basics.ru.md)

## Fix-up

<!-- match: fix-up -->

Автоматическое согласование навигаций и ключей отслеживаемых объектов без запросов к базе. [Подробнее](modules/05-relationships/basics.ru.md)

## Каскадное удаление

<!-- match: каскадное удаление, каскадного удаления, `Cascade`, `OnDelete` -->

Удаление зависимых строк вместе с главной; поведение задаётся OnDelete (Cascade, Restrict, SetNull). [Подробнее](modules/05-relationships/advanced.ru.md)

## Миграция

<!-- match: миграция, миграции, миграцию, миграций, `Migrate` -->

Версионированное изменение схемы базы в виде кода: Up применяет, Down откатывает; применённые хранятся в __EFMigrationsHistory. [Подробнее](modules/06-migrations/basics.ru.md)

## Снимок модели

<!-- match: снимок модели, снимка модели, `ModelSnapshot` -->

Код, описывающий модель на момент последней миграции; новая миграция строится как разница с ним, а не с базой. [Подробнее](modules/06-migrations/expert.ru.md)

## Жадная загрузка

<!-- match: жадная загрузка, жадную загрузку, `Include`, `ThenInclude` -->

Загрузка связанных данных тем же запросом через JOIN: Include и ThenInclude. [Подробнее](modules/07-loading-related-data/basics.ru.md)

## Проблема N+1

<!-- match: N+1, проблема N+1 -->

Один запрос списка и ещё по запросу на каждый элемент; лечится Include, проекцией или агрегатом. [Подробнее](modules/07-loading-related-data/advanced.ru.md)

## Раздельный запрос

<!-- match: `AsSplitQuery`, раздельный запрос, раздельные запросы -->

Режим, в котором каждая включённая коллекция загружается отдельной командой, без умножения строк. [Подробнее](modules/07-loading-related-data/advanced.ru.md)

## Ленивая загрузка

<!-- match: ленивая загрузка, ленивой загрузки, `UseLazyLoadingProxies` -->

Загрузка навигации при первом обращении к ней через прокси; удобно, но легко даёт N+1. [Подробнее](modules/07-loading-related-data/advanced.ru.md)

## Трекер изменений

<!-- match: трекер изменений, трекера изменений, `ChangeTracker`, трекер, трекера -->

Компонент контекста, хранящий отслеживаемые сущности, их состояния и снимки значений; по нему SaveChanges строит команды. [Подробнее](modules/08-change-tracking/basics.ru.md)

## Разрешение идентичности

<!-- match: идентичность, разрешение идентичности, identity resolution, `AsNoTracking` -->

Гарантия, что одна строка в одном контексте представлена одним объектом; AsNoTracking её не даёт без WithIdentityResolution. [Подробнее](modules/08-change-tracking/basics.ru.md)

## DetectChanges

<!-- match: `DetectChanges` -->

Сравнение текущих значений сущностей со снимками исходных; вызывается автоматически при SaveChanges и Entry. [Подробнее](modules/08-change-tracking/expert.ru.md)

## Оптимистичная конкуренция

<!-- match: оптимистичная конкуренция, оптимистичной конкуренции, оптимистичный подход, optimistic concurrency -->

Подход без блокировок: конфликт обнаруживается при записи по маркеру в WHERE и вызывает DbUpdateConcurrencyException. [Подробнее](modules/09-concurrency/basics.ru.md)

## Маркер конкурентности

<!-- match: маркер конкурентности, маркера конкурентности, `IsConcurrencyToken`, `ConcurrencyCheck`, concurrency token -->

Свойство, исходное значение которого добавляется в WHERE при UPDATE и DELETE, чтобы заметить чужое изменение. [Подробнее](modules/09-concurrency/basics.ru.md)

## rowversion

<!-- match: `rowversion`, `IsRowVersion`, `Timestamp` -->

Версия строки, которую база сама обновляет при каждой записи (SQL Server); в EF Core используется как маркер конкурентности. [Подробнее](modules/09-concurrency/expert.ru.md)

## Транзакция

<!-- match: транзакция, транзакции, транзакцию, транзакций, `BeginTransaction`, `Commit`, `Rollback` -->

Группа операций, выполняемых как единое целое: либо все применяются (Commit), либо ни одна (Rollback). [Подробнее](modules/10-transactions/basics.ru.md)

## Точка сохранения

<!-- match: точка сохранения, точки сохранения, savepoint, `CreateSavepoint` -->

Метка внутри транзакции, к которой можно откатиться, не отменяя предыдущую работу. [Подробнее](modules/10-transactions/advanced.ru.md)

## Стратегия выполнения

<!-- match: стратегия выполнения, стратегии выполнения, `ExecutionStrategy`, `EnableRetryOnFailure` -->

Объект, повторяющий единицу работы целиком при временных сбоях соединения; нужен для облачных баз. [Подробнее](modules/10-transactions/expert.ru.md)

## Владеемый тип

<!-- match: владеемый тип, владеемые типы, владеемого типа, `OwnsOne`, owned type -->

Тип без собственной идентичности, хранящийся в таблице владельца или JSON-столбце; подходит для объектов-значений. [Подробнее](modules/11-advanced-modeling/basics.ru.md)

## Конвертер значений

<!-- match: конвертер значений, конвертеры значений, `HasConversion`, value converter -->

Преобразование значения свойства при записи в базу и чтении, например enum в строку. [Подробнее](modules/11-advanced-modeling/basics.ru.md)

## TPH, TPT, TPC

<!-- match: TPH, TPT, TPC -->

Стратегии отображения наследования: одна таблица на иерархию, таблица на тип, таблица на конкретный тип. [Подробнее](modules/11-advanced-modeling/advanced.ru.md)

## Глобальный фильтр запросов

<!-- match: глобальный фильтр, глобальные фильтры, `HasQueryFilter`, `IgnoreQueryFilters`, query filter -->

Условие, автоматически добавляемое в каждый запрос по сущности; применяют для мягкого удаления и мультиарендности. [Подробнее](modules/11-advanced-modeling/expert.ru.md)

## Сырой SQL

<!-- match: сырой SQL, сырого SQL, `FromSql`, `FromSqlRaw`, `FromSqlInterpolated`, raw SQL -->

Запросы, написанные на SQL вручную и выполняемые через FromSql, SqlQuery и ExecuteSql; значения передаются параметрами. [Подробнее](modules/12-raw-sql/basics.ru.md)

## SQL-инъекция

<!-- match: SQL-инъекция, SQL-инъекции, SQL-инъекцию, инъекция, SQL injection -->

Атака, при которой пользовательский ввод становится частью текста SQL; предотвращается параметрами. [Подробнее](modules/12-raw-sql/basics.ru.md)

## Бесключевая сущность

<!-- match: бесключевая сущность, бесключевые сущности, `HasNoKey`, keyless entity -->

Тип без ключа для чтения из представления или запроса; не отслеживается и не изменяется. [Подробнее](modules/12-raw-sql/expert.ru.md)

## Производительность запросов

<!-- match: производительность, `AsNoTracking`, проекция, проекции, `ToQueryString`, performance, projection -->

Измерение и сокращение числа и объёма запросов к базе: проекции, отсутствие трекинга, один запрос вместо цикла. [Подробнее](modules/13-performance/basics.ru.md)

## Кэш запросов

<!-- match: кэш запросов, кэша запросов, `EF.CompileQuery`, скомпилированный запрос, скомпилированные запросы, query cache, compiled query -->

Кэш результата трансляции LINQ в SQL по форме запроса; `EF.CompileQuery` создаёт делегат, минующий поиск в кэше. [Подробнее](modules/13-performance/advanced.ru.md)

## Пагинация по ключу

<!-- match: пагинация по ключу, keyset paging, keyset-пагинация -->

Постраничная выдача условием `Id > last` вместо `Skip`: цена не растёт с номером страницы. [Подробнее](modules/13-performance/expert.ru.md)

## Провайдер InMemory

<!-- match: InMemory, провайдер InMemory, `UseInMemoryDatabase`, InMemory provider -->

Нереляционный провайдер EF Core, хранящий данные в памяти; не проверяет ограничения, не поддерживает транзакции и SQL. [Подробнее](modules/14-testing/basics.ru.md)

## SQLite in-memory

<!-- match: SQLite in-memory, `DataSource=:memory:` -->

База SQLite в памяти, живущая, пока открыто соединение; быстрый реляционный вариант для тестов. [Подробнее](modules/14-testing/basics.ru.md)

## TimeProvider

<!-- match: `TimeProvider`, `FixedClock` -->

Абстракция времени .NET: сервис принимает её, а тест подставляет фиксированные часы. [Подробнее](modules/14-testing/advanced.ru.md)

## Testcontainers

<!-- match: Testcontainers -->

Библиотека, поднимающая Docker-контейнер с боевой СУБД на время теста. [Подробнее](modules/14-testing/expert.ru.md)

## Модель EF Core

<!-- match: модель EF Core, `IModel`, `context.Model`, метаданные модели -->

Описание типов сущностей, свойств, ключей и связей, которое EF Core строит один раз на тип контекста. [Подробнее](modules/15-internals/advanced.ru.md)

## Снимок (snapshot)

<!-- match: снимок, снимка, снимки, snapshot, `DetectChanges` -->

Копия значений сущности при загрузке; `DetectChanges` сравнивает с ней текущие значения. [Подробнее](modules/15-internals/expert.ru.md)

## Перехватчик

<!-- match: перехватчик, перехватчика, перехватчики, перехватчиков, interceptor, interceptors, `SaveChangesInterceptor`, `DbCommandInterceptor` -->

Класс, который EF Core вызывает при сохранении, выполнении команды или работе с соединением; может изменить операцию или отменить её. [Подробнее](modules/16-interceptors-and-auditing/basics.ru.md)

## Мягкое удаление

<!-- match: мягкое удаление, мягкого удаления, мягко удалённ, soft delete -->

Вместо `DELETE` строка помечается флагом `IsDeleted`, а глобальный фильтр скрывает такие строки из запросов. [Подробнее](modules/16-interceptors-and-auditing/basics.ru.md)

## Мультиарендность

<!-- match: мультиарендность, мультиарендности, арендатор, арендатора, арендаторов, multitenancy, tenant -->

Одна база обслуживает нескольких клиентов (арендаторов); у каждой строки есть `TenantId`, а фильтр показывает только строки текущего арендатора. [Подробнее](modules/16-interceptors-and-auditing/advanced.ru.md)

## Агрегат

<!-- match: агрегат, агрегата, агрегаты, агрегатов, корень агрегата, aggregate root -->

Группа объектов предметной области, которая меняется как единое целое через корень и хранит свои инварианты. [Подробнее](modules/17-patterns-and-architecture/basics.ru.md)

## Репозиторий

<!-- match: репозиторий, репозитория, репозиторию, репозитории, repository -->

Объект, который скрывает хранение: даёт загрузку и сохранение агрегатов методами на языке предметной области. В EF Core `DbSet` уже выполняет эту роль. [Подробнее](modules/17-patterns-and-architecture/basics.ru.md)

## Спецификация

<!-- match: спецификация, спецификации, спецификацию, specification -->

Именованное условие запроса в виде объекта: переиспользуется, комбинируется и тестируется отдельно. [Подробнее](modules/17-patterns-and-architecture/advanced.ru.md)

## CQRS

<!-- match: CQRS -->

Разделение путей записи (команды, агрегаты) и чтения (запросы, проекции). В простом виде — одна база, разные способы доступа. [Подробнее](modules/17-patterns-and-architecture/advanced.ru.md)

## Доменное событие

<!-- match: доменное событие, доменные события, доменных событий, domain events -->

Факт, случившийся в предметной области (`CartCheckedOut`); агрегат собирает его, а получателю событие отдают после фиксации. [Подробнее](modules/17-patterns-and-architecture/advanced.ru.md)

## Dapper

<!-- match: Dapper -->

Лёгкая библиотека для ручного SQL: сопоставляет строки результата с объектами; работает на том же соединении, что и EF Core. [Подробнее](modules/17-patterns-and-architecture/advanced.ru.md)

## Expand/contract

<!-- match: expand/contract, expand и contract, expand-contract -->

Схема изменения без простоя: сначала добавить новое и сохранить совместимость со старым кодом (expand), позже удалить старое (contract). [Подробнее](modules/18-migrations-in-production/advanced.ru.md)

## Бандл миграций

<!-- match: бандл миграций, бандл, бандла, migration bundle, `efbundle` -->

Исполняемый файл, собранный командой `dotnet ef migrations bundle`: сам применяет миграции к базе по строке подключения. [Подробнее](modules/18-migrations-in-production/basics.ru.md)

## Идемпотентный скрипт

<!-- match: идемпотентный скрипт, идемпотентного скрипта, идемпотентные скрипты, idempotent script -->

SQL-скрипт миграций, который сам проверяет по `__EFMigrationsHistory`, что уже применено, и безопасен при повторном запуске. [Подробнее](modules/18-migrations-in-production/basics.ru.md)

## Теневое свойство

<!-- match: shadow property, теневое свойство -->

Столбец, известный EF Core, но не объявленный свойством класса; доступ через `Entry(...).Property(...)` и `EF.Property`. [Подробнее](modules/11-advanced-modeling/basics.ru.md)

## Резервное поле

<!-- match: backing field, резервное поле -->

Закрытое поле, которое EF Core читает и пишет вместо свойства: агрегат может отдавать наружу только чтение. [Подробнее](modules/17-patterns-and-architecture/basics.ru.md)

## Журнал аудита

<!-- match: audit log, журнал аудита -->

Таблица, где записано, кто, что и когда изменил; пишется тем же сохранением, что и описываемые данные. [Подробнее](modules/16-interceptors-and-auditing/basics.ru.md)

## Объект-значение

<!-- match: value object, объект-значение -->

Объект без собственной идентичности, равный по содержимому (адрес); отображается как владеемый тип. [Подробнее](modules/11-advanced-modeling/basics.ru.md)
