-- ============================================================
-- File: Data/schema.sql
-- Purpose: MySQL database and table setup script for
--          Smart Client Manager (XAMPP / MariaDB).
-- Note: The application also runs these statements automatically
--       on startup, or you can import this file in phpMyAdmin.
-- Connection used by the app:
--   Server=localhost;Port=3306;Database=smart_client_manager;Uid=root;Pwd=;
-- ============================================================

CREATE DATABASE IF NOT EXISTS smart_client_manager;
USE smart_client_manager;

CREATE TABLE IF NOT EXISTS clients (
    storage_order  INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
    client_id      VARCHAR(20)  NOT NULL UNIQUE,
    client_name    VARCHAR(100) NOT NULL,
    address        VARCHAR(250) NOT NULL,
    phone_number   VARCHAR(30)  NOT NULL,
    email          VARCHAR(150) NOT NULL,
    category       VARCHAR(40)  NOT NULL,
    registered_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);
