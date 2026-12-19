# Установка
1. Установить SQL Server Express/Developer и SSMS.
2. Подключиться в SSMS через Windows Authentication.
3. Выполнить `01_CreateDatabase.sql`, затем `02_SeedData.sql`, затем `03_Security.sql`.
4. В `TechServiceDb/App.config` указать фактическое имя экземпляра в `Data Source`.
5. Установить .NET 8 SDK. Открыть `TechServiceDb.sln` в Visual Studio 2022, восстановить NuGet, собрать и запустить.
6. Вход: `admin` / `Admin123!`. Сменить пароль после первого входа.

Для CLI из папки `TechServiceDb`: `dotnet restore`, `dotnet build`, `dotnet run`.

Резервная копия: создать на сервере SQL папку `C:\\SQLBackups`, разрешить службе SQL Server запись и выполнить `04_Backup.sql`. `RESTORE VERIFYONLY` не заменяет тестовое восстановление. Перед `05_Restore.sql` изучить `RESTORE FILELISTONLY` и заменить логические имена/пути. Не восстанавливать поверх рабочей БД.
