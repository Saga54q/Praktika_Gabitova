# TechServiceDb — УП.011
Учебный проект SQL Server + C# Windows Forms для предметной области учёта заявок на обслуживание.

## Состав
- `scripts/01_CreateDatabase.sql` — БД, таблицы, индексы, представление, процедуры, триггер.
- `scripts/02_SeedData.sql` — демонстрационные записи и администратор.
- `scripts/03_Security.sql` — роли SQL Server и пример назначения прав.
- `scripts/04_Backup.sql`, `05_Restore.sql` — резервирование и тестовое восстановление.
- `scripts/06_ExampleQueries.sql` — примеры SQL-запросов.
- `TechServiceDb/` — приложение WinForms на C#.
- `docs/` — инструкции, модель данных, тест-план.

## Требования
Windows 10/11, SQL Server 2019+ (Express/Developer), SSMS, .NET 8 SDK, Visual Studio 2022 (рабочая нагрузка .NET desktop development).

## Быстрый запуск
1. Установить SQL Server и SSMS; подключиться к экземпляру через Windows Authentication.
2. Выполнить в SSMS скрипты 01, 02, 03 по порядку.
3. Открыть `TechServiceDb/App.config` и проверить `Data Source=localhost\\SQLEXPRESS`.
4. Открыть `TechServiceDb.sln` в Visual Studio, восстановить NuGet-пакеты, собрать и запустить.
5. Вход: `admin` / `Admin123!`. Сразу сменить пароль кнопкой «Сменить пароль».

Из каталога `TechServiceDb` также можно выполнить `dotnet restore`, `dotnet build`, `dotnet run`.

## Важные ограничения
Данные в SeedData — демонстрационные, не реальные заявки предприятия. Роли приложения проверяются в интерфейсе; для промышленного использования дополнительно требуются отдельные SQL Server-логины и минимальные права для каждого пользователя. `RESTORE VERIFYONLY` проверяет читаемость резервного файла, но не заменяет тестовое восстановление.
