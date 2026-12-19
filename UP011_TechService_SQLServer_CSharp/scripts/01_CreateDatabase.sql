IF DB_ID(N'TechServiceDb') IS NULL CREATE DATABASE TechServiceDb;
GO
USE TechServiceDb;
GO
IF OBJECT_ID(N'dbo.AppUsers',N'U') IS NULL
CREATE TABLE dbo.AppUsers(
 UserId INT IDENTITY PRIMARY KEY,
 UserName NVARCHAR(50) NOT NULL UNIQUE,
 DisplayName NVARCHAR(100) NOT NULL,
 PasswordSalt VARBINARY(32) NOT NULL,
 PasswordHash VARBINARY(32) NOT NULL,
 PasswordIterations INT NOT NULL DEFAULT 210000,
 AppRole NVARCHAR(20) NOT NULL CHECK(AppRole IN(N'admin',N'operator',N'viewer')),
 IsActive BIT NOT NULL DEFAULT 1,
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
IF OBJECT_ID(N'dbo.ServiceRequests',N'U') IS NULL
CREATE TABLE dbo.ServiceRequests(
 RequestId INT IDENTITY PRIMARY KEY,
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
 CustomerName NVARCHAR(120) NOT NULL,
 ContactInfo NVARCHAR(120) NULL,
 Equipment NVARCHAR(120) NOT NULL,
 Category NVARCHAR(50) NOT NULL,
 Description NVARCHAR(1000) NOT NULL,
 Status NVARCHAR(30) NOT NULL DEFAULT N'Новая'
   CHECK(Status IN(N'Новая',N'В работе',N'Ожидает',N'Выполнена',N'Отменена')),
 Priority NVARCHAR(20) NOT NULL DEFAULT N'Обычный'
   CHECK(Priority IN(N'Низкий',N'Обычный',N'Высокий',N'Критический')),
 AssignedTo NVARCHAR(100) NULL,
 UpdatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO
IF OBJECT_ID(N'dbo.RequestHistory',N'U') IS NULL
CREATE TABLE dbo.RequestHistory(
 HistoryId BIGINT IDENTITY PRIMARY KEY,
 RequestId INT NOT NULL,
 ChangedBy NVARCHAR(100) NOT NULL,
 ChangedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
 ActionName NVARCHAR(30) NOT NULL,
 OldStatus NVARCHAR(30) NULL,
 NewStatus NVARCHAR(30) NULL,
 Details NVARCHAR(1000) NULL
);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_ServiceRequests_Status')
 CREATE INDEX IX_ServiceRequests_Status ON dbo.ServiceRequests(Status);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_ServiceRequests_CreatedAt')
 CREATE INDEX IX_ServiceRequests_CreatedAt ON dbo.ServiceRequests(CreatedAt DESC);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_ServiceRequests_Customer')
 CREATE INDEX IX_ServiceRequests_Customer ON dbo.ServiceRequests(CustomerName);
GO
CREATE OR ALTER VIEW dbo.v_RequestStatistics AS
SELECT COUNT_BIG(*) TotalRequests,
 SUM(CASE WHEN Status=N'Новая' THEN 1 ELSE 0 END) NewRequests,
 SUM(CASE WHEN Status=N'В работе' THEN 1 ELSE 0 END) InProgressRequests,
 SUM(CASE WHEN Status=N'Выполнена' THEN 1 ELSE 0 END) CompletedRequests,
 SUM(CASE WHEN Status=N'Отменена' THEN 1 ELSE 0 END) CancelledRequests
FROM dbo.ServiceRequests;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Request_Create
 @CustomerName NVARCHAR(120), @ContactInfo NVARCHAR(120)=NULL,
 @Equipment NVARCHAR(120), @Category NVARCHAR(50), @Description NVARCHAR(1000),
 @Priority NVARCHAR(20)=N'Обычный', @AssignedTo NVARCHAR(100)=NULL, @Actor NVARCHAR(100)
AS
BEGIN
 SET NOCOUNT ON;
 IF NULLIF(LTRIM(RTRIM(@CustomerName)),N'') IS NULL THROW 50001,N'Не указан заявитель.',1;
 IF NULLIF(LTRIM(RTRIM(@Equipment)),N'') IS NULL THROW 50002,N'Не указано оборудование.',1;
 IF NULLIF(LTRIM(RTRIM(@Description)),N'') IS NULL THROW 50003,N'Не указано описание.',1;
 INSERT dbo.ServiceRequests(CustomerName,ContactInfo,Equipment,Category,Description,Priority,AssignedTo)
 VALUES(@CustomerName,@ContactInfo,@Equipment,@Category,@Description,@Priority,@AssignedTo);
 DECLARE @id INT=CONVERT(INT,SCOPE_IDENTITY());
 INSERT dbo.RequestHistory(RequestId,ChangedBy,ActionName,NewStatus,Details)
 VALUES(@id,@Actor,N'Создание',N'Новая',N'Создана новая заявка');
 SELECT @id RequestId;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Request_Update
 @RequestId INT,@CustomerName NVARCHAR(120),@ContactInfo NVARCHAR(120)=NULL,
 @Equipment NVARCHAR(120),@Category NVARCHAR(50),@Description NVARCHAR(1000),
 @Priority NVARCHAR(20),@AssignedTo NVARCHAR(100)=NULL,@Actor NVARCHAR(100)
AS
BEGIN
 SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.ServiceRequests WHERE RequestId=@RequestId)
  THROW 50004,N'Заявка не найдена.',1;
 UPDATE dbo.ServiceRequests SET CustomerName=@CustomerName,ContactInfo=@ContactInfo,
 Equipment=@Equipment,Category=@Category,Description=@Description,Priority=@Priority,
 AssignedTo=@AssignedTo,UpdatedAt=SYSDATETIME() WHERE RequestId=@RequestId;
 INSERT dbo.RequestHistory(RequestId,ChangedBy,ActionName,Details)
 VALUES(@RequestId,@Actor,N'Изменение',N'Изменены данные заявки');
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Request_ChangeStatus
 @RequestId INT,@NewStatus NVARCHAR(30),@Actor NVARCHAR(100)
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @old NVARCHAR(30);
 SELECT @old=Status FROM dbo.ServiceRequests WHERE RequestId=@RequestId;
 IF @old IS NULL THROW 50005,N'Заявка не найдена.',1;
 UPDATE dbo.ServiceRequests SET Status=@NewStatus,UpdatedAt=SYSDATETIME()
 WHERE RequestId=@RequestId;
 INSERT dbo.RequestHistory(RequestId,ChangedBy,ActionName,OldStatus,NewStatus,Details)
 VALUES(@RequestId,@Actor,N'Смена статуса',@old,@NewStatus,N'Статус изменён');
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_Request_Delete @RequestId INT,@Actor NVARCHAR(100)
AS
BEGIN
 SET NOCOUNT ON;
 IF NOT EXISTS(SELECT 1 FROM dbo.ServiceRequests WHERE RequestId=@RequestId)
  THROW 50007,N'Заявка не найдена.',1;
 INSERT dbo.RequestHistory(RequestId,ChangedBy,ActionName,Details)
 VALUES(@RequestId,@Actor,N'Удаление',N'Заявка удалена');
 DELETE dbo.ServiceRequests WHERE RequestId=@RequestId;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_GetForLogin @UserName NVARCHAR(50)
AS
BEGIN
 SET NOCOUNT ON;
 SELECT UserId,UserName,DisplayName,PasswordSalt,PasswordHash,PasswordIterations,AppRole,IsActive
 FROM dbo.AppUsers WHERE UserName=@UserName;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_User_ChangePassword
 @UserId INT,@PasswordSalt VARBINARY(32),@PasswordHash VARBINARY(32),@Iterations INT
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.AppUsers SET PasswordSalt=@PasswordSalt,PasswordHash=@PasswordHash,
 PasswordIterations=@Iterations WHERE UserId=@UserId;
 IF @@ROWCOUNT=0 THROW 50008,N'Пользователь не найден.',1;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_ServiceRequests_AuditUpdate ON dbo.ServiceRequests
AFTER UPDATE
AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.RequestHistory(RequestId,ChangedBy,ActionName,OldStatus,NewStatus,Details)
 SELECT i.RequestId,COALESCE(CONVERT(NVARCHAR(100),SESSION_CONTEXT(N'AppUser')),SUSER_SNAME()),
 N'Изменение записи',d.Status,i.Status,N'Изменение строки таблицы'
 FROM inserted i JOIN deleted d ON d.RequestId=i.RequestId;
END;
GO
