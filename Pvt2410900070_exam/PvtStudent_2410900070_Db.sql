/* ============================================================
   BÀI ĐÁNH GIÁ GIỮA HỌC PHẦN .NET
   Sinh viên: Phạm Văn Thái
   MSSV: 2410900070
   CSDL: Microsoft SQL Server
   ============================================================ */

IF DB_ID(N'Pvt2410900070_Db') IS NULL
BEGIN
    CREATE DATABASE [Pvt2410900070_Db];
END
GO

USE [Pvt2410900070_Db];
GO

IF OBJECT_ID(N'dbo.PvtStudent', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.PvtStudent;
END
GO

CREATE TABLE dbo.PvtStudent
(
    Id INT IDENTITY(1,1) NOT NULL,
    PvtName NVARCHAR(100) NOT NULL,
    PvtGender NVARCHAR(10) NOT NULL,
    PvtBirthDay DATE NULL,
    PvtEmail NVARCHAR(150) NULL,
    PvtPhone NVARCHAR(20) NULL,
    PvtActive BIT NOT NULL CONSTRAINT DF_PvtStudent_PvtActive DEFAULT (1),
    CONSTRAINT PK_PvtStudent PRIMARY KEY (Id)
);
GO

INSERT INTO dbo.PvtStudent
    (PvtName, PvtGender, PvtBirthDay, PvtEmail, PvtPhone, PvtActive)
VALUES
    (N'Phạm Văn Thái', N'Nam', '2006-11-08', 
     'thaint2006ok@gmail.com', '0393572964', 1);

GO

SELECT * FROM dbo.PvtStudent;
GO
