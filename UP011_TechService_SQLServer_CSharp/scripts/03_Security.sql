USE TechServiceDb;
GO
IF DATABASE_PRINCIPAL_ID(N'techservice_reader') IS NULL CREATE ROLE techservice_reader;
IF DATABASE_PRINCIPAL_ID(N'techservice_operator') IS NULL CREATE ROLE techservice_operator;
IF DATABASE_PRINCIPAL_ID(N'techservice_admin') IS NULL CREATE ROLE techservice_admin;
GO
GRANT SELECT ON dbo.ServiceRequests TO techservice_reader;
GRANT SELECT ON dbo.v_RequestStatistics TO techservice_reader;
GRANT SELECT ON dbo.RequestHistory TO techservice_reader;
GRANT SELECT ON dbo.ServiceRequests TO techservice_operator;
GRANT SELECT ON dbo.v_RequestStatistics TO techservice_operator;
GRANT SELECT ON dbo.RequestHistory TO techservice_operator;
GRANT EXECUTE ON dbo.usp_Request_Create TO techservice_operator;
GRANT EXECUTE ON dbo.usp_Request_Update TO techservice_operator;
GRANT EXECUTE ON dbo.usp_Request_ChangeStatus TO techservice_operator;
GRANT SELECT,INSERT,UPDATE,DELETE ON dbo.ServiceRequests TO techservice_admin;
GRANT SELECT,INSERT ON dbo.RequestHistory TO techservice_admin;
GRANT SELECT ON dbo.AppUsers TO techservice_admin;
GRANT EXECUTE ON SCHEMA::dbo TO techservice_admin;
GO
-- Для реального Windows-логина заменить DOMAIN\\User и выполнить:
-- CREATE USER [DOMAIN\\User] FOR LOGIN [DOMAIN\\User];
-- ALTER ROLE techservice_operator ADD MEMBER [DOMAIN\\User];
