# ListToDo — практики № 17 и № 18

Учебный REST API для управления списками дел. Предметная область: пользователи создают списки задач, списки содержат задачи, а задачи можно связывать с тегами.

Проект: ASP.NET Core Web API (`net8.0`), Entity Framework Core 8, SQL Server LocalDB, Swagger/OpenAPI.

## Практика № 17. Проектирование API

### Модель данных

| Сущность | Основные поля | Навигационные свойства |
|---|---|---|
| `User` | `Id`, `Name`, `Email` | `TodoLists` — списки пользователя |
| `TodoList` | `Id`, `Title`, `UserId` | `User` — владелец, `TodoItems` — задачи списка |
| `TodoItem` | `Id`, `Title`, `Description`, `IsCompleted`, `TodoListId` | `TodoList` — список, `Tags` — теги задачи |
| `Tag` | `Id`, `Name` | `TodoItems` — задачи с этим тегом |
| `TodoItemTag` | `TodoItemId`, `TagId` | промежуточная таблица связи «многие ко многим» |

Связи и ограничения настроены в `AppDbContext.OnModelCreating` средствами Fluent API:

- `User` 1 — * `TodoList`: внешний ключ `TodoList.UserId`, каскадное удаление.
- `TodoList` 1 — * `TodoItem`: внешний ключ `TodoItem.TodoListId`, каскадное удаление.
- `TodoItem` * — * `Tag`: таблица `TodoItemTags` с составным первичным ключом `(TodoItemId, TagId)` и каскадным удалением строк связи.
- `User.Email` и `Tag.Name` имеют уникальные индексы; для строковых полей заданы обязательность и максимальные длины.

### Подключение к базе данных

Строка подключения хранится в конфигурации — `appsettings.json`, раздел `ConnectionStrings:DefaultConnection`:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ListToDoDb;Trusted_Connection=True;"
```

В `Program.cs` строка читается через `builder.Configuration.GetConnectionString("DefaultConnection")` и передаётся в `AddDbContext<AppDbContext>(...UseSqlServer(...))`. Для совместимости с ранее сохранённым user-secrets также поддерживается ключ `mssql`, если `DefaultConnection` не задан.

### Миграция и тестовые данные

Создана начальная миграция `20261220215649_InitialCreate` (папка `Migrations`). Она применена к базе `ListToDoDb` в `(localdb)\mssqllocaldb`: в `__EFMigrationsHistory` есть запись о миграции, таблицы созданы.

Тестовые данные добавлены через Fluent API (`HasData`) в `AppDbContext.OnModelCreating` и входят в миграцию:

| Таблица | Количество записей |
|---|---:|
| `Users` | 5 |
| `TodoLists` | 5 |
| `TodoItems` | 5 |
| `Tags` | 5 |
| `TodoItemTags` | 8 |

Для применения миграции на другом компьютере:

```powershell
dotnet restore
dotnet ef database update --project .\ListToDo\ListToDo.csproj
```

В Visual Studio можно открыть консоль диспетчера пакетов, выбрать проект `ListToDo` и выполнить `Update-Database`.

## Практика № 18. Создание контроллеров

### Архитектура

| Слой | Назначение | Расположение |
|---|---|---|
| Контроллеры | Только приём HTTP-запроса, вызов сервиса и формирование статуса ответа; без бизнес-логики и без `try/catch` | `Controllers` |
| DTO и валидация | Модели запросов/ответов, атрибуты `DataAnnotations` | `DTOs` |
| Маппинг | Методы расширения `ToDto`, `ToEntity`, `ApplyTo` | `Mappings/MappingExtensions.cs` |
| Сервисы | Бизнес-логика, проверка существования связанных сущностей, уникальности, преобразование DTO ↔ сущность | `Services` |
| Репозитории и Unit of Work | Доступ к данным через EF Core и единое сохранение изменений | `Repositories` |
| Middleware | Централизованная обработка исключений и ответы `ProblemDetails` | `Middleware/ExceptionHandlingMiddleware.cs` |

`IUnitOfWork` объединяет `IUserRepository`, `ITodoListRepository`, `ITodoItemRepository`, `ITagRepository` и `SaveChangesAsync`. Все зависимости зарегистрированы в DI как scoped. `TodoItemRepository` загружает связанные теги, остальные репозитории используют обобщённый `Repository<T>`.

### Сводная таблица запросов

Базовый адрес при локальном запуске с профилем `http`: `http://localhost:5215`. Swagger UI: `/swagger`.

| Контроллер | HTTP-запрос | Назначение | Корректный ответ | Ответ об ошибке |
|---|---|---|---|---|
| `UsersController` | `GET /api/users` | Получить всех пользователей | `200 OK`, массив `UserDto` | `500` — `ProblemDetails` |
| `UsersController` | `GET /api/users/{id}` | Получить пользователя по ID | `200 OK`, `UserDto` | `404 Not Found` |
| `UsersController` | `POST /api/users` | Создать пользователя | `201 Created`, `Location`, `UserDto` | `400 Bad Request` — валидация; `409 Conflict` — email уже занят |
| `UsersController` | `PUT /api/users/{id}` | Обновить пользователя | `204 No Content` | `400` — валидация; `404` — не найден; `409` — email уже занят |
| `UsersController` | `DELETE /api/users/{id}` | Удалить пользователя (каскадно его списки и задачи) | `204 No Content` | `404 Not Found` |
| `TodoListsController` | `GET /api/todolists` | Получить все списки задач | `200 OK`, массив `TodoListDto` | `500` — `ProblemDetails` |
| `TodoListsController` | `GET /api/todolists/{id}` | Получить список задач по ID | `200 OK`, `TodoListDto` | `404 Not Found` |
| `TodoListsController` | `POST /api/todolists` | Создать список задач | `201 Created`, `Location`, `TodoListDto` | `400` — валидация DTO или пользователь не найден |
| `TodoListsController` | `PUT /api/todolists/{id}` | Обновить список задач | `204 No Content` | `400` — валидация/пользователь не найден; `404` — список не найден |
| `TodoListsController` | `DELETE /api/todolists/{id}` | Удалить список задач (каскадно его задачи) | `204 No Content` | `404 Not Found` |
| `TodoItemsController` | `GET /api/todoitems` | Получить все задачи с тегами | `200 OK`, массив `TodoItemDto` | `500` — `ProblemDetails` |
| `TodoItemsController` | `GET /api/todoitems/{id}` | Получить задачу с тегами по ID | `200 OK`, `TodoItemDto` | `404 Not Found` |
| `TodoItemsController` | `POST /api/todoitems` | Создать задачу, при необходимости с тегами `tagIds` | `201 Created`, `Location`, `TodoItemDto` | `400` — валидация DTO, списка или тегов |
| `TodoItemsController` | `PUT /api/todoitems/{id}` | Обновить задачу и заменить её теги | `204 No Content` | `400` — валидация DTO, списка или тегов; `404` — задача не найдена |
| `TodoItemsController` | `DELETE /api/todoitems/{id}` | Удалить задачу | `204 No Content` | `404 Not Found` |
| `TagsController` | `GET /api/tags` | Получить все теги | `200 OK`, массив `TagDto` | `500` — `ProblemDetails` |
| `TagsController` | `GET /api/tags/{id}` | Получить тег по ID | `200 OK`, `TagDto` | `404 Not Found` |
| `TagsController` | `POST /api/tags` | Создать тег | `201 Created`, `Location`, `TagDto` | `400` — валидация; `409` — имя уже занято |
| `TagsController` | `PUT /api/tags/{id}` | Обновить тег | `204 No Content` | `400` — валидация; `404` — не найден; `409` — имя уже занято |
| `TagsController` | `DELETE /api/tags/{id}` | Удалить тег (связи с задачами удаляются каскадно) | `204 No Content` | `404 Not Found` |

Все 20 операций также отображаются в Swagger/OpenAPI. Валидация DTO выполняется автоматически `[ApiController]` и `DataAnnotations`; бизнес-валидация находится в сервисах. Контроллеры не содержат бизнес-логики и не перехватывают исключения.

### Формат успешных ответов

`GET /api/todoitems/1` → `200 OK`:

```json
{
  "id": 1,
  "title": "Подготовить отчёт",
  "description": "Собрать результаты за месяц и отправить руководителю.",
  "isCompleted": false,
  "todoListId": 1,
  "tags": [
    { "id": 1, "name": "Работа" },
    { "id": 3, "name": "Срочно" }
  ]
}
```

`POST /api/todoitems` → `201 Created`, заголовок `Location: /api/TodoItems/6`:

```json
{
  "id": 6,
  "title": "Тестовая задача",
  "description": "Описание тестовой задачи",
  "isCompleted": false,
  "todoListId": 5,
  "tags": [
    { "id": 2, "name": "Личное" },
    { "id": 5, "name": "Дом" }
  ]
}
```

`PUT` и `DELETE` при успехе возвращают `204 No Content` с пустым телом.

### Формат ошибок

Все ошибки формируются как `ProblemDetails` (`Content-Type: application/problem+json`) с полями `title`, `status`, `detail`, `instance`, `traceId`. Для ошибок валидации дополнительно есть словарь `errors`.

Ошибки модели DTO, `POST /api/users` → `400 Bad Request`:

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Ошибки валидации",
  "instance": "/api/users",
  "errors": {
    "Name": ["Поле 'Name' обязательно для заполнения."],
    "Email": ["Поле 'Email' должно содержать корректный адрес электронной почты."]
  },
  "traceId": "00-06a688813ea6471cc21699e6594486fc-1f792f5edbcf3058-00"
}
```

Бизнес-валидация, `POST /api/todolists` с несуществующим `userId` → `400 Bad Request`:

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Ошибки валидации",
  "instance": "/api/todolists",
  "errors": {
    "UserId": ["Пользователь с ID 999999 не найден."]
  },
  "traceId": "00-759595925668878d87211bed652c7f7a-e763179c374d2e70-00"
}
```

`GET /api/users/999999` → `404 Not Found`:

```json
{
  "title": "Not Found",
  "status": 404,
  "detail": "Пользователь с ID 999999 не найден.",
  "instance": "/api/users/999999",
  "traceId": "00-844aa0050e29b7c76c0278aa3c091cb8-4b951f7604387286-00"
}
```

`POST /api/users` с уже занятым email → `409 Conflict`:

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Пользователь с email 'test.user.updated@example.com' уже существует.",
  "instance": "/api/users",
  "traceId": "00-a563bfe097e3b998fd103ab0f9308134-b3e8df646667c436-00"
}
```

При недоступной БД `GET /api/users` → `500 Internal Server Error`:

```json
{
  "title": "Internal Server Error",
  "status": 500,
  "detail": "Ошибка при подключении к базе данных.",
  "instance": "/api/users",
  "traceId": "00-bd028c2e2cc089153c22fecdf980a04b-725760f62834f37b-00"
}
```

Исключения `NotFoundException`, `ValidationException`, `ConflictException`, `DbUpdateException`, `DbException` и непредвиденные исключения централизованно преобразуются в `ExceptionHandlingMiddleware`, зарегистрированном первым в конвейере.

### Тестирование

API запускалось локально и проверялось HTTP-запросами (Swagger UI и Swagger JSON также доступны). Выполнено 59 автоматических проверок, все успешны:

| Статус ответа | Количество проверок |
|---|---:|
| `200 OK` | 21 |
| `201 Created` | 8 |
| `204 No Content` | 10 |
| `400 Bad Request` | 7 |
| `404 Not Found` | 11 |
| `409 Conflict` | 2 |

Дополнительно отдельным запуском с недоступной строкой подключения проверен ответ `500 Internal Server Error` в формате `ProblemDetails`.

Проверены: наличие всех 20 операций в Swagger; CRUD для пользователей, списков, задач и тегов; валидация DTO; проверка внешних ключей и конфликтов уникальности; создание, замена и удаление тегов задачи; удаление тега без удаления задачи; каскадное удаление «пользователь → список → задача»; отсутствие 404 после удаления; сохранность исходных 5 записей в каждой таблице после тестов.

## Запуск

```powershell
dotnet run --project .\ListToDo\ListToDo.csproj --launch-profile http
```

После запуска:

- API: `http://localhost:5215`
- Swagger UI: `http://localhost:5215/swagger`
- OpenAPI JSON: `http://localhost:5215/swagger/v1/swagger.json`

Готовые примеры запросов для проверки находятся в файле `ListToDo/ListToDo.http` (можно отправлять прямо из Visual Studio).
