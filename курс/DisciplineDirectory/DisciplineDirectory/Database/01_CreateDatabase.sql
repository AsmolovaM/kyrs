/* ============================================================================
   Курсовой проект: «Разработка программного модуля. Справочник Дисциплин»
   Скрипт создания базы данных (Microsoft SQL Server 2016+ / LocalDB / Express)
   ----------------------------------------------------------------------------
   Как запускать:
     1) Открыть этот файл в SQL Server Management Studio (SSMS) или в
        Visual Studio -> "SQL Server Object Explorer" -> правая кнопка -> New Query.
     2) Убедиться, что в списке баз выбрана нужная (например, master).
     3) Нажать F5 (Execute). Скрипт идемпотентный — можно запускать повторно.
   ============================================================================ */

IF DB_ID(N'DisciplineDirectoryDB') IS NULL
BEGIN
    PRINT 'Создание базы данных DisciplineDirectoryDB...';
    CREATE DATABASE DisciplineDirectoryDB;
END
GO

USE DisciplineDirectoryDB;
GO

/* ---------------------------------------------------------------------------
   1. Роли пользователей (справочная таблица)
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        RoleId   INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50)  NOT NULL UNIQUE,       -- Admin / User
        Title    NVARCHAR(100) NOT NULL               -- Подпись для интерфейса
    );
END
GO

/* ---------------------------------------------------------------------------
   2. Пользователи системы
   Пароль хранится в открытом виде в поле Password (по требованию к проекту).
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId   INT            NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Login    NVARCHAR(50)   NOT NULL UNIQUE,
        Password NVARCHAR(50)   NOT NULL,             -- пароль в открытом виде
        FullName NVARCHAR(150)  NOT NULL,
        RoleId   INT            NOT NULL,
        CreatedAt DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
    );
END
GO

/* ---------------------------------------------------------------------------
   3. Виды специальности (справочник-классификатор)
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Specialties', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Specialties
    (
        SpecialtyId INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Code        NVARCHAR(20)  NOT NULL,              -- 09.02.07
        Name        NVARCHAR(200) NOT NULL,              -- Информационные системы и программирование
        CONSTRAINT UQ_Specialties_Code UNIQUE (Code)
    );
END
GO

/* ---------------------------------------------------------------------------
   4. Преподаватели
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Teachers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Teachers
    (
        TeacherId   INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        FullName    NVARCHAR(150) NOT NULL,
        Position    NVARCHAR(100) NULL,                  -- должность
        CONSTRAINT UQ_Teachers_FullName UNIQUE (FullName)
    );
END
GO

/* ---------------------------------------------------------------------------
   5. Дисциплины — основная таблица справочника
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Disciplines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Disciplines
    (
        DisciplineId INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Code         NVARCHAR(20)  NOT NULL,             -- МДК 01.01
        Name         NVARCHAR(200) NOT NULL,             -- название дисциплины
        TeacherId    INT           NOT NULL,
        SpecialtyId  INT           NOT NULL,
        Hours        INT           NOT NULL CONSTRAINT DF_Disciplines_Hours DEFAULT (0),
        Semester     TINYINT       NULL,
        CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Disciplines_CreatedAt DEFAULT (SYSDATETIME()),
        UpdatedAt    DATETIME2(0)  NULL,
        CONSTRAINT FK_Disciplines_Teachers   FOREIGN KEY (TeacherId)   REFERENCES dbo.Teachers(TeacherId),
        CONSTRAINT FK_Disciplines_Specialties FOREIGN KEY (SpecialtyId) REFERENCES dbo.Specialties(SpecialtyId),
        CONSTRAINT CK_Disciplines_Hours CHECK (Hours >= 0 AND Hours <= 2000)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Disciplines_Name' AND object_id = OBJECT_ID(N'dbo.Disciplines'))
BEGIN
    CREATE INDEX IX_Disciplines_Name ON dbo.Disciplines(Name);
END
GO

PRINT N'База данных и таблицы созданы.';
GO
