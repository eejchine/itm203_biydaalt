-- =====================================================
--  БААТРЫН ТУЛААН тоглоомын өгөгдлийн сан
--  SSMS дээр нээгээд F5 дарж НЭГ УДАА ажиллуулна
-- =====================================================

CREATE DATABASE BaatarDB;
GO
USE BaatarDB;
GO

-- 1. Баатрууд
CREATE TABLE Baatar (
    Id          INT IDENTITY PRIMARY KEY,
    Ner         NVARCHAR(30) NOT NULL,
    Ami         INT NOT NULL,
    Dovtolgoo   INT NOT NULL,
    Hamgaalalt  INT NOT NULL,
    Zurag       NVARCHAR(50) NOT NULL
);

-- 2. Тоглогчид. Түвшин нь оноогоор автоматаар бодогдоно (100 оноо = 1 түвшин)
CREATE TABLE Togloogch (
    Id          INT IDENTITY PRIMARY KEY,
    Ner         NVARCHAR(20) NOT NULL UNIQUE,
    NuutsUg     VARBINARY(32) NOT NULL,
    BaatarId    INT NULL REFERENCES Baatar(Id),
    Onoo        INT NOT NULL DEFAULT 0,
    Alt         INT NOT NULL DEFAULT 50,
    Tuvshin     AS (1 + Onoo / 100)
);

-- 3. Мангасууд. Tuvshin = хэддүгээр түвшнээс тулалдаж болох
CREATE TABLE Mangas (
    Id          INT IDENTITY PRIMARY KEY,
    Ner         NVARCHAR(30) NOT NULL,
    Tuvshin     INT NOT NULL,
    Ami         INT NOT NULL,
    Dovtolgoo   INT NOT NULL,
    Hamgaalalt  INT NOT NULL,
    Alt         INT NOT NULL,
    Onoo        INT NOT NULL,
    Zurag       NVARCHAR(50) NOT NULL,
    Chadvar     NVARCHAR(20) NOT NULL DEFAULT N'',   -- тусгай чадварын нэр
    Tailbar     NVARCHAR(80) NOT NULL DEFAULT N''    -- чадварын тайлбар
);

-- 4. Дэлгүүрийн бараа. Turul = Зэвсэг, Хуяг, Эм
CREATE TABLE Zevseg (
    Id          INT IDENTITY PRIMARY KEY,
    Ner         NVARCHAR(30) NOT NULL,
    Turul       NVARCHAR(10) NOT NULL,
    Huch        INT NOT NULL,
    Une         INT NOT NULL,
    Zurag       NVARCHAR(50) NOT NULL
);

-- 5. Тоглогчийн цүнх. Omsson = 1 бол өмссөн байгаа
CREATE TABLE Tsunh (
    Id          INT IDENTITY PRIMARY KEY,
    TogloogchId INT NOT NULL REFERENCES Togloogch(Id),
    ZevsegId    INT NOT NULL REFERENCES Zevseg(Id),
    Too         INT NOT NULL DEFAULT 1,
    Omsson      BIT NOT NULL DEFAULT 0
);

-- 6. Тулааны түүх
CREATE TABLE Tulaan (
    Id          INT IDENTITY PRIMARY KEY,
    TogloogchId INT NOT NULL REFERENCES Togloogch(Id),
    MangasId    INT NOT NULL REFERENCES Mangas(Id),
    Yalsan      BIT NOT NULL,
    Ognoo       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Тоглогчийн бүх үзүүлэлтийг нэг дор бодож харуулах VIEW
-- Түвшин ахих бүрт: амь +15, довтолгоо +3, хамгаалалт +1
CREATE VIEW vTogloogch AS
SELECT t.Id, t.Ner, t.Tuvshin, t.Onoo, t.Alt,
       b.Ner AS Baatar, b.Zurag,
       b.Ami + (t.Tuvshin - 1) * 15 AS Ami,
       b.Dovtolgoo + (t.Tuvshin - 1) * 3 + ISNULL(
           (SELECT SUM(z.Huch) FROM Tsunh c JOIN Zevseg z ON z.Id = c.ZevsegId
            WHERE c.TogloogchId = t.Id AND c.Omsson = 1 AND z.Turul = N'Зэвсэг'), 0) AS Dovtolgoo,
       b.Hamgaalalt + (t.Tuvshin - 1) + ISNULL(
           (SELECT SUM(z.Huch) FROM Tsunh c JOIN Zevseg z ON z.Id = c.ZevsegId
            WHERE c.TogloogchId = t.Id AND c.Omsson = 1 AND z.Turul = N'Хуяг'), 0) AS Hamgaalalt
FROM Togloogch t
JOIN Baatar b ON b.Id = t.BaatarId;
GO

-- ================= Анхны өгөгдөл =================

INSERT INTO Baatar (Ner, Ami, Dovtolgoo, Hamgaalalt, Zurag) VALUES
(N'Дайчин',  120, 14, 5, N'daichin.png'),
(N'Харваач', 100, 17, 4, N'harvaach.png'),
(N'Шидтэн',   85, 21, 2, N'shidten.png');

INSERT INTO Mangas (Ner, Tuvshin, Ami, Dovtolgoo, Hamgaalalt, Alt, Onoo, Zurag, Chadvar, Tailbar) VALUES
(N'Ногоон салст',       1,  70, 22,  0,  20,  20, N'salst.png',     N'Сэргэх',       N'Хүчээ цуглуулахдаа амиа нөхдөг.'),
(N'Сарьсан багваахай',  2,  95, 31,  2,  30,  30, N'bagvaahai.png', N'Цус сорох',    N'Таныг цохихдоо амиа нөхдөг. Хамгаалбал сорж чадахгүй.'),
(N'Араг яс',            3, 120, 37,  4,  50,  45, N'aragyas.png',   N'Амилах',       N'Үхсэний дараа нэг удаа дахин амилдаг.'),
(N'Улаан чөтгөр',       5, 210, 44,  8,  90,  70, N'chutgur.png',   N'Шатаах',       N'Таныг цохиод 2 ээлж шатаадаг. Хамгаалбал шатахгүй.'),
(N'Мөсөн аварга',       7, 300, 54, 14, 150, 100, N'avarga.png',    N'Хөлдөөх',      N'Хүчтэй довтолгоо нь таныг нэг ээлж хөлдөөдөг.'),
(N'Галт луу',          10, 480, 69, 20, 400, 200, N'luu.png',       N'Галт амьсгал', N'Хүчтэй довтолгоо нь 3 дахин их хохиролтой.'),
(N'Хорт аалз',          4, 175, 43,  6,  70,  55, N'aalz.png',      N'Тор шидэх',    N'Торондоо орооход хэмжүүр илүү хурдан гүйдэг.'),
(N'Хар сүнс',           6, 235, 51, 10, 120,  85, N'suns.png',      N'Бүдгэрэх',     N'Бүдгэрч, таны цохилтоос заримдаа мултардаг.'),
(N'Нэг нүдэт аварга',   8, 340, 58, 16, 200, 130, N'negnudet.png',  N'Уурлах',       N'Амь нь хагасаас багасвал уурлаж, илүү хүчтэй цохидог.'),
(N'Эрлэг хаан',        12, 560, 72, 24, 800, 300, N'erleg.png',     N'Хар шид',      N'Бамбайг нэвт цохидог тул хамгаалалт сул үйлчилнэ.');

INSERT INTO Zevseg (Ner, Turul, Huch, Une, Zurag) VALUES
(N'Модон сэлэм',  N'Зэвсэг',  4,  50, N'selem1.png'),
(N'Төмөр сэлэм',  N'Зэвсэг',  9, 150, N'selem2.png'),
(N'Галт сэлэм',   N'Зэвсэг', 18, 500, N'selem3.png'),
(N'Арьсан хуяг',  N'Хуяг',    3,  60, N'huyag1.png'),
(N'Төмөр хуяг',   N'Хуяг',    7, 200, N'huyag2.png'),
(N'Луун хуяг',    N'Хуяг',   14, 600, N'huyag3.png'),
(N'Бага эм',      N'Эм',     40,  20, N'em1.png'),
(N'Их эм',        N'Эм',    100,  45, N'em2.png');

-- Шилдгүүдийн жагсаалт хоосон харагдахгүйн тулд 3 жишээ тоглогч (нэвтрэх боломжгүй)
INSERT INTO Togloogch (Ner, NuutsUg, BaatarId, Onoo, Alt) VALUES
(N'Гэсэр',   HASHBYTES('SHA2_256', CAST(NEWID() AS NVARCHAR(36))), 1, 420, 180),
(N'Жангар',  HASHBYTES('SHA2_256', CAST(NEWID() AS NVARCHAR(36))), 2, 260,  90),
(N'Алтанхүү', HASHBYTES('SHA2_256', CAST(NEWID() AS NVARCHAR(36))), 3, 110,  40);

INSERT INTO Tulaan (TogloogchId, MangasId, Yalsan) VALUES
(1, 3, 1), (1, 3, 1), (1, 4, 0), (2, 2, 1), (2, 3, 1), (3, 1, 1);
GO
