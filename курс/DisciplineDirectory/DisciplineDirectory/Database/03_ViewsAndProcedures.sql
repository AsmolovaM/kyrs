-- =============================================================================
-- 03_ViewsAndProcedures.sql — представления и хранимые процедуры
-- Запускать после 01_CreateDatabase.sql и 02_SeedData.sql
-- =============================================================================
USE DisciplineDirectoryDB;
GO

/* -----------------------------------------------------------------------------
   Представление: дисциплины с расшифровкой внешних ключей.
   Именно его использует приложение для таблицы-справочника (SELECT).
   -------------------------------------------------------------------------- */
CREATE OR ALTER VIEW dbo.vw_Disciplines
AS
SELECT  d.DisciplineId,
        d.Code,
        d.Name,
        d.Hours,
        d.Semester,
        d.TeacherId,
        t.FullName  AS TeacherName,
        d.SpecialtyId,
        s.Code      AS SpecialtyCode,
        s.Name      AS SpecialtyName,
        d.CreatedAt,
        d.UpdatedAt
FROM    dbo.Disciplines d
JOIN    dbo.Teachers    t ON t.TeacherId   = d.TeacherId
JOIN    dbo.Specialties s ON s.SpecialtyId = d.SpecialtyId;
GO

/* -----------------------------------------------------------------------------
   Процедура: добавить дисциплину
   -------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Discipline_Insert
    @Code        NVARCHAR(20),
    @Name        NVARCHAR(200),
    @TeacherId   INT,
    @SpecialtyId INT,
    @Hours       INT,
    @Semester    TINYINT = NULL,
    @NewId       INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Name IS NULL OR LEN(LTRIM(RTRIM(@Name))) = 0
        THROW 51001, N'Название дисциплины не может быть пустым.', 1;
    IF @Hours < 0 OR @Hours > 2000
        THROW 51002, N'Количество часов должно быть в диапазоне 0..2000.', 1;

    INSERT INTO dbo.Disciplines (Code, Name, TeacherId, SpecialtyId, Hours, Semester)
    VALUES (@Code, LTRIM(RTRIM(@Name)), @TeacherId, @SpecialtyId, @Hours, @Semester);

    SET @NewId = CAST(SCOPE_IDENTITY() AS INT);
END
GO

/* -----------------------------------------------------------------------------
   Процедура: изменить дисциплину
   -------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Discipline_Update
    @DisciplineId INT,
    @Code         NVARCHAR(20),
    @Name         NVARCHAR(200),
    @TeacherId    INT,
    @SpecialtyId  INT,
    @Hours        INT,
    @Semester     TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Disciplines WHERE DisciplineId = @DisciplineId)
        THROW 51003, N'Дисциплина не найдена.', 1;

    UPDATE dbo.Disciplines
       SET Code        = @Code,
           Name        = LTRIM(RTRIM(@Name)),
           TeacherId   = @TeacherId,
           SpecialtyId = @SpecialtyId,
           Hours       = @Hours,
           Semester    = @Semester,
           UpdatedAt   = SYSDATETIME()
     WHERE DisciplineId = @DisciplineId;
END
GO

/* -----------------------------------------------------------------------------
   Процедура: удалить дисциплину
   -------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Discipline_Delete
    @DisciplineId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Disciplines WHERE DisciplineId = @DisciplineId;
END
GO

/* -----------------------------------------------------------------------------
   Процедура: авторизация (возвращает данные пользователя для проверки пароля)
   -------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_User_GetByLogin
    @Login NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  u.UserId,
            u.Login,
            u.Password,
            u.FullName,
            r.RoleName,
            r.Title AS RoleTitle
    FROM    dbo.Users u
    JOIN    dbo.Roles r ON r.RoleId = u.RoleId
    WHERE   u.Login = @Login;
END
GO

PRINT N'Представление и процедуры созданы.';
GO
