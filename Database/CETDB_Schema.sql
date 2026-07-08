/* =========================================================
   CETDB - Database creation script for Contract.com
   ========================================================= */

IF DB_ID('CETDB') IS NULL
BEGIN
    CREATE DATABASE CETDB;
END
GO

USE CETDB;
GO

/* ---------------------------------------------------------
   Table: User Details
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.User_Details', 'U') IS NOT NULL
    DROP TABLE dbo.User_Details;
GO

CREATE TABLE dbo.User_Details
(
    User_ID          INT IDENTITY(1,1) PRIMARY KEY,
    User_First_Name  VARCHAR(50)  NOT NULL UNIQUE,
    User_Last_Name   VARCHAR(50)  NOT NULL,
    User_Emaild      VARCHAR(50)  NOT NULL,
    User_Password    VARCHAR(50)  NOT NULL
);
GO

/* ---------------------------------------------------------
   Table: Employee Details
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.Employee_Details', 'U') IS NOT NULL
    DROP TABLE dbo.Employee_Details;
GO

CREATE TABLE dbo.Employee_Details
(
    Employee_ID            INT IDENTITY(1,1) PRIMARY KEY,
    Employee_Full_Name     VARCHAR(50)     NOT NULL,
    Employee_Address       NVARCHAR(200)   NOT NULL,
    Employee_Phone         NVARCHAR(13)    NOT NULL,
    Employee_Company       NVARCHAR(50)    NOT NULL,
    Employee_Join_Date     DATE            NOT NULL,
    Employee_Experience    NUMERIC(4,2)    NOT NULL,
    Employee_Career_Level  NVARCHAR(20)    NOT NULL,
    Employee_Skill         NVARCHAR(200)   NOT NULL,
    Off_Shore_Start_Date   DATE            NOT NULL,
    Off_Shore_End_Date     DATE            NOT NULL
);
GO

/* ---------------------------------------------------------
   Stored Procedure: Search employee by name (or company)
   --------------------------------------------------------- */
IF OBJECT_ID('dbo.usp_SearchEmployee', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_SearchEmployee;
GO

CREATE PROCEDURE dbo.usp_SearchEmployee
    @SearchName    VARCHAR(50) = NULL,
    @SearchCompany NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  Employee_ID,
            Employee_Full_Name,
            Employee_Address,
            Employee_Phone,
            Employee_Company,
            Employee_Join_Date,
            Employee_Experience,
            Employee_Career_Level,
            Employee_Skill,
            Off_Shore_Start_Date,
            Off_Shore_End_Date
    FROM    dbo.Employee_Details
    WHERE   (@SearchName IS NULL OR Employee_Full_Name LIKE '%' + @SearchName + '%')
      AND   (@SearchCompany IS NULL OR Employee_Company LIKE '%' + @SearchCompany + '%')
    ORDER BY Employee_Full_Name;
END
GO
