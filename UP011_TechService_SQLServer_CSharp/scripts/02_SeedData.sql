USE TechServiceDb;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.AppUsers WHERE UserName=N'admin')
 INSERT dbo.AppUsers(UserName,DisplayName,PasswordSalt,PasswordHash,PasswordIterations,AppRole)
 VALUES(N'admin',N'Администратор учебной системы',0x9f4d2a6b1c8e7350a6d9f2034b7c1e85,0x6927abbaaeafb158803f2d1d1956831d5fcd8d12f01dd09ef9492813bc9db166,210000,N'admin');
IF NOT EXISTS(SELECT 1 FROM dbo.ServiceRequests)
 INSERT dbo.ServiceRequests(CustomerName,ContactInfo,Equipment,Category,Description,Status,Priority,AssignedTo)
 VALUES
 (N'Иванов И.И.',N'ivanov@example.test',N'Рабочая станция №1',N'Оборудование',N'Не включается компьютер',N'Новая',N'Высокий',NULL),
 (N'Петров П.П.',N'petrov@example.test',N'Ноутбук',N'Программное обеспечение',N'Требуется установка офисного пакета',N'В работе',N'Обычный',N'operator'),
 (N'Сидорова А.А.',N'sidorova@example.test',N'Принтер',N'Периферия',N'Не выполняется печать',N'Ожидает',N'Низкий',N'operator'),
 (N'Кузнецов Д.Д.',N'kuznetsov@example.test',N'Рабочая станция №2',N'Оборудование',N'Проверка сетевого подключения',N'Выполнена',N'Обычный',N'operator');
GO
