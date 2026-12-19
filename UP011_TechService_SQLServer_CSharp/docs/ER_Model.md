# ER-модель
```mermaid
erDiagram
 SERVICE_REQUESTS ||--o{ REQUEST_HISTORY : has
 APP_USERS {
  int UserId PK
  nvarchar UserName UK
  nvarchar DisplayName
  varbinary PasswordSalt
  varbinary PasswordHash
  nvarchar AppRole
 }
 SERVICE_REQUESTS {
  int RequestId PK
  nvarchar CustomerName
  nvarchar Equipment
  nvarchar Status
  nvarchar Priority
 }
 REQUEST_HISTORY {
  bigint HistoryId PK
  int RequestId
  nvarchar ChangedBy
  datetime2 ChangedAt
  nvarchar ActionName
 }
```
История ссылается на идентификатор заявки логически, без FK, чтобы сохраняться после удаления исходной записи.
