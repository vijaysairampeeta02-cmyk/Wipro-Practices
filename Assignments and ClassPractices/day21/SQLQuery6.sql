CREATE DATABASE SecureAppDb;
USE SecureAppDb;
CREATE LOGIN app_user WITH PASSWORD = 'ReplaceThisStrongPassword!';
CREATE USER app_user FOR LOGIN app_user;
ALTER ROLE db_datareader ADD MEMBER app_user;
ALTER ROLE db_datawriter ADD MEMBER app_user;


DROP USER IF EXISTS app_user;
DROP LOGIN  app_user;

ALTER ROLE db_owner ADD MEMBER app_user;