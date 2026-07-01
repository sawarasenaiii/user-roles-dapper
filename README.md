# UserRolesApp

Консольное приложение на C# (.NET) с Dapper, которое решает две задачи:

1. Вывести всех пользователей и роли, в которых они состоят (INNER JOIN).
2. По каждой роли определить количество пользователей (LEFT JOIN + GROUP BY).

Базa данных — PostgreSQL.

## Структура таблиц

- `Users` — пользователи (Id, Name, Email)
- `Roles` — роли (Id, Name)
- `UserRoles` — связка многие-ко-многим (UserId, RoleId)

## Как поднять БД

1. Установите PostgreSQL и убедитесь, что сервер запущен.
2. Создайте базу данных и выполните скрипт:

```bash
psql -U <your_user> -d postgres -c "CREATE DATABASE userroles_db;"
psql -U <your_user> -d userroles_db -f database/init.sql
```

3. В файле `UserRolesApp/Program.cs` поправьте строку подключения:

```csharp
string connectionString = "Host=localhost;Port=5432;Database=userroles_db;Username=<your_user>;Password=<your_password>";
```

## Как запустить

```bash
cd UserRolesApp
dotnet run
```
