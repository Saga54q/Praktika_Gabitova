-- ВНИМАНИЕ: восстанавливайте только в отдельную тестовую БД.
RESTORE FILELISTONLY FROM DISK=N'C:\SQLBackups\TechServiceDb_full.bak';
GO
-- Имена LogicalDataName/LogicalLogName заменить результатами FILELISTONLY.
RESTORE DATABASE TechServiceDb_RestoreTest
FROM DISK=N'C:\SQLBackups\TechServiceDb_full.bak'
WITH MOVE N'TechServiceDb' TO N'C:\SQLData\TechServiceDb_RestoreTest.mdf',
     MOVE N'TechServiceDb_log' TO N'C:\SQLData\TechServiceDb_RestoreTest_log.ldf',
     RECOVERY,REPLACE,CHECKSUM,STATS=10;
GO
