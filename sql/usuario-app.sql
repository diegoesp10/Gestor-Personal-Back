-- Usuario limitado con el que el contenedor accede a SQL Server.
-- Lo ejecuta preparar-bd.ps1; sqlcmd toma $(APP_PASSWORD) del entorno.
SET NOCOUNT ON;
IF SUSER_ID(N'gestor_app') IS NULL
    CREATE LOGIN gestor_app WITH PASSWORD = N'$(APP_PASSWORD)', DEFAULT_DATABASE = GestorPersonal;
GO
USE GestorPersonal;
GO
IF USER_ID(N'gestor_app') IS NULL
    CREATE USER gestor_app FOR LOGIN gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.expenses TO gestor_app;
GRANT SELECT, INSERT, DELETE ON dbo.expense_receipts TO gestor_app;
GRANT SELECT ON dbo.refuels TO gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.incomes TO gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.transfers TO gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.menus TO gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.accounts TO gestor_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.cards TO gestor_app;
GRANT SELECT, INSERT, UPDATE ON dbo.users TO gestor_app;
GO
