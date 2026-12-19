USE TechServiceDb;
GO
SELECT * FROM dbo.ServiceRequests ORDER BY CreatedAt DESC;
SELECT RequestId,CustomerName,Equipment,Status FROM dbo.ServiceRequests WHERE Status=N'В работе';
SELECT Status,COUNT(*) AS RequestCount FROM dbo.ServiceRequests GROUP BY Status;
SELECT RequestId,CustomerName,Description FROM dbo.ServiceRequests WHERE CustomerName LIKE N'%Иванов%';
SELECT * FROM dbo.RequestHistory ORDER BY ChangedAt DESC;
SELECT * FROM dbo.v_RequestStatistics;
EXEC dbo.usp_Request_Create @CustomerName=N'Тест',@Equipment=N'Тестовый ПК',
 @Category=N'Оборудование',@Description=N'Проверка процедуры',@Actor=N'admin';
GO
