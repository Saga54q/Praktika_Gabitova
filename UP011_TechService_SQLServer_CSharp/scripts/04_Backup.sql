-- Папка должна существовать на сервере SQL Server; службе SQL Server нужно право записи.
BACKUP DATABASE TechServiceDb
TO DISK=N'C:\SQLBackups\TechServiceDb_full.bak'
WITH INIT,CHECKSUM,STATS=10;
GO
RESTORE VERIFYONLY FROM DISK=N'C:\SQLBackups\TechServiceDb_full.bak' WITH CHECKSUM;
GO
