# Структура БД
- `ServiceRequests` — заявки: заявитель, контакт, оборудование, категория, описание, статус, приоритет, исполнитель, даты.
- `AppUsers` — пользователи приложения, PBKDF2-хеш пароля, соль, число итераций, роль и признак активности.
- `RequestHistory` — история создания, изменения, смены статуса и удаления заявок.
- `v_RequestStatistics` — агрегированная статистика по статусам.
- `usp_Request_Create`, `usp_Request_Update`, `usp_Request_ChangeStatus`, `usp_Request_Delete` — операции с заявками.
- `usp_User_GetForLogin`, `usp_User_ChangePassword` — авторизация и смена пароля.
- `tr_ServiceRequests_AuditUpdate` — аудит обновлений строк.

`RequestHistory.RequestId` намеренно без внешнего ключа: запись истории должна сохраниться и после удаления заявки.
