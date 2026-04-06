-- =====================================================
-- Создание базы данных для системы управления 
-- строительными проектами (версия для SQL Server)
-- =====================================================

-- Создание базы данных (если не существует)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'construction_manager')
BEGIN
    CREATE DATABASE construction_manager
    COLLATE Cyrillic_General_CI_AS;
END
GO

USE construction_manager;
GO

-- =====================================================
-- Таблицы справочников
-- =====================================================

-- Типы проектов
CREATE TABLE ProjectTypes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);

-- Должности
CREATE TABLE Positions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    BaseSalary DECIMAL(18,2) DEFAULT 0
);

-- Типы работ
CREATE TABLE WorkTypes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    UnitOfMeasure NVARCHAR(20) NOT NULL,
    BaseCostPerUnit DECIMAL(18,2) DEFAULT 0
);

-- Категории материалов
CREATE TABLE MaterialCategories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);

-- =====================================================
-- Основные таблицы
-- =====================================================

-- Клиенты (заказчики)
CREATE TABLE Clients (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Inn NVARCHAR(20),
    Kpp NVARCHAR(20),
    LegalAddress NVARCHAR(300),
    ActualAddress NVARCHAR(300),
    ContactPerson NVARCHAR(100),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Notes NVARCHAR(500),
    ClientType INT DEFAULT 0  -- Переименовано: Type → ClientType (избегаем ключевого слова)
);

-- Подрядчики
CREATE TABLE Contractors (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Inn NVARCHAR(20),
    Kpp NVARCHAR(20),
    Ogrn NVARCHAR(50),
    LegalAddress NVARCHAR(300),
    ContactPerson NVARCHAR(100),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Rating INT DEFAULT 3,
    Specialization NVARCHAR(200),
    Notes NVARCHAR(500)
);

-- Сотрудники
CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    PositionId INT NOT NULL FOREIGN KEY REFERENCES Positions(Id),
    HireDate DATETIME2 NOT NULL,
    TerminationDate DATETIME2,
    Status INT DEFAULT 0
);

-- Материалы
CREATE TABLE Materials (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    Article NVARCHAR(50),
    UnitOfMeasure NVARCHAR(20) NOT NULL,
    MaterialCategoryId INT NOT NULL FOREIGN KEY REFERENCES MaterialCategories(Id),
    CurrentStock DECIMAL(18,2) DEFAULT 0,
    MinStockLevel DECIMAL(18,2) DEFAULT 0,
    UnitCost DECIMAL(18,2) DEFAULT 0,
    SupplierId INT FOREIGN KEY REFERENCES Contractors(Id)
);

-- =====================================================
-- Таблицы проектов
-- =====================================================

-- Проекты
CREATE TABLE Projects (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    Address NVARCHAR(300),
    StartDate DATETIME2 NOT NULL,
    PlannedEndDate DATETIME2 NOT NULL,
    ActualEndDate DATETIME2,
    TotalBudget DECIMAL(18,2) DEFAULT 0,
    CompletionPercentage DECIMAL(5,2) DEFAULT 0,
    Status INT DEFAULT 0,
    ProjectTypeId INT NOT NULL FOREIGN KEY REFERENCES ProjectTypes(Id),
    ClientId INT NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    GeneralContractorId INT FOREIGN KEY REFERENCES Contractors(Id),
    ProjectManagerId INT FOREIGN KEY REFERENCES Employees(Id)
);

-- Этапы работ
CREATE TABLE WorkStages (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    ProjectId INT NOT NULL FOREIGN KEY REFERENCES Projects(Id),
    WorkTypeId INT NOT NULL FOREIGN KEY REFERENCES WorkTypes(Id),
    PlannedStartDate DATETIME2 NOT NULL,
    PlannedEndDate DATETIME2 NOT NULL,
    ActualStartDate DATETIME2,
    ActualEndDate DATETIME2,
    PlannedCost DECIMAL(18,2) DEFAULT 0,
    ActualCost DECIMAL(18,2) DEFAULT 0,
    CompletionPercentage DECIMAL(5,2) DEFAULT 0,
    Status INT DEFAULT 0,
    ContractorId INT FOREIGN KEY REFERENCES Contractors(Id),
    ParentStageId INT FOREIGN KEY REFERENCES WorkStages(Id)
);

-- Отчёты о работах (акты КС-2)
CREATE TABLE WorkReports (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ReportNumber NVARCHAR(50) NOT NULL,
    ReportDate DATETIME2 NOT NULL,
    WorkStageId INT NOT NULL FOREIGN KEY REFERENCES WorkStages(Id),
    CompletedVolume DECIMAL(18,2) DEFAULT 0,
    CompletedCost DECIMAL(18,2) DEFAULT 0,
    PeriodStart DATETIME2 NOT NULL,
    PeriodEnd DATETIME2 NOT NULL,
    Notes NVARCHAR(1000),
    IsApprovedByClient BIT DEFAULT 0,  -- BOOLEAN → BIT
    ClientApprovalDate DATETIME2
);

-- Документы отчётов
CREATE TABLE WorkReportDocuments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    WorkReportId INT NOT NULL FOREIGN KEY REFERENCES WorkReports(Id),
    Name NVARCHAR(200) NOT NULL,
    FilePath NVARCHAR(500),
    UploadedDate DATETIME2 DEFAULT GETDATE()
);

-- =====================================================
-- Связующие таблицы
-- =====================================================

-- Материалы проекта
CREATE TABLE ProjectMaterials (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProjectId INT NOT NULL FOREIGN KEY REFERENCES Projects(Id),
    MaterialId INT NOT NULL FOREIGN KEY REFERENCES Materials(Id),
    PlannedQuantity DECIMAL(18,2) DEFAULT 0,
    ActualQuantity DECIMAL(18,2) DEFAULT 0,
    PlannedCost DECIMAL(18,2) DEFAULT 0,
    ActualCost DECIMAL(18,2) DEFAULT 0,
    DeliveryDate DATETIME2,
    Status INT DEFAULT 0
);

-- Документы проекта
CREATE TABLE ProjectDocuments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    DocType INT DEFAULT 0,  -- Type → DocType (ключевое слово)
    FilePath NVARCHAR(500),
    ProjectId INT NOT NULL FOREIGN KEY REFERENCES Projects(Id),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedDate DATETIME2,
    CreatedBy NVARCHAR(100)
);

-- Расходы проекта
CREATE TABLE ProjectExpenses (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    ProjectId INT NOT NULL FOREIGN KEY REFERENCES Projects(Id),
    Category INT DEFAULT 0,
    Amount DECIMAL(18,2) DEFAULT 0,
    ExpenseDate DATETIME2 NOT NULL,
    IsPlanned BIT DEFAULT 0,  -- BOOLEAN → BIT
    Notes NVARCHAR(500)
);

-- Сотрудники проекта
CREATE TABLE ProjectEmployees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProjectId INT NOT NULL FOREIGN KEY REFERENCES Projects(Id),
    EmployeeId INT NOT NULL FOREIGN KEY REFERENCES Employees(Id),
    Role NVARCHAR(100) DEFAULT '',
    AssignedDate DATETIME2 DEFAULT GETDATE(),
    EndDate DATETIME2
);

-- =====================================================
-- Индексы для оптимизации
-- =====================================================

CREATE INDEX IX_Projects_Status ON Projects(Status);
CREATE INDEX IX_Projects_ClientId ON Projects(ClientId);
CREATE INDEX IX_WorkStages_ProjectId ON WorkStages(ProjectId);
CREATE INDEX IX_WorkStages_Status ON WorkStages(Status);
CREATE INDEX IX_Clients_Inn ON Clients(Inn);
CREATE INDEX IX_Contractors_Inn ON Contractors(Inn);
CREATE INDEX IX_Materials_CategoryId ON Materials(MaterialCategoryId);
CREATE INDEX IX_ProjectMaterials_ProjectId ON ProjectMaterials(ProjectId);
CREATE INDEX IX_ProjectExpenses_ProjectId ON ProjectExpenses(ProjectId);

-- =====================================================
-- Начальные данные (Seed Data)
-- =====================================================

-- Типы проектов
INSERT INTO ProjectTypes (Id, Name, Description) VALUES
(1, N'Жилое здание', N'Жилые дома и квартиры'),
(2, N'Офисное здание', N'Офисные помещения'),
(3, N'Торговый центр', N'Торговые и развлекательные комплексы'),
(4, N'Производственное здание', N'Заводы и фабрики'),
(5, N'Инфраструктура', N'Дороги, мосты, коммуникации'),
(6, N'Другое', N'Прочие объекты');
SET IDENTITY_INSERT ProjectTypes OFF;

-- Должности
INSERT INTO Positions (Id, Name, Description, BaseSalary) VALUES
(1, N'Руководитель проекта', N'Главный инженер проекта', 150000),
(2, N'Инженер ПТО', N'Инженер производственно-технического отдела', 80000),
(3, N'Прораб', N'Производитель работ', 90000),
(4, N'Сметчик', N'Составитель смет', 70000),
(5, N'Бухгалтер', N'Бухгалтер проекта', 65000),
(6, N'Кладовщик', N'Ответственный за склад', 50000);
SET IDENTITY_INSERT Positions OFF;

-- Типы работ
INSERT INTO WorkTypes (Id, Name, Description, UnitOfMeasure, BaseCostPerUnit) VALUES
(1, N'Земляные работы', N'Рытьё котлованов, траншей', N'м³', 500),
(2, N'Бетонные работы', N'Заливка фундамента, перекрытий', N'м³', 8000),
(3, N'Кладочные работы', N'Кладка стен из кирпича и блоков', N'м³', 3500),
(4, N'Отделочные работы', N'Внутренняя и внешняя отделка', N'м²', 2500),
(5, N'Кровельные работы', N'Монтаж кровли', N'м²', 1800),
(6, N'Электромонтажные работы', N'Прокладка кабелей, установка оборудования', N'м²', 1200),
(7, N'Сантехнические работы', N'Монтаж трубопроводов', N'точка', 5000);
SET IDENTITY_INSERT WorkTypes OFF;

-- Категории материалов
INSERT INTO MaterialCategories (Id, Name, Description) VALUES
(1, N'Бетон и раствор', N'Бетон, цемент, растворы'),
(2, N'Кирпич и блоки', N'Стеновые материалы'),
(3, N'Арматура', N'Стальная арматура'),
(4, N'Древесина', N'Пиломатериалы'),
(5, N'Отделочные материалы', N'Краски, обои, плитка'),
(6, N'Электрика', N'Кабели, выключатели'),
(7, N'Сантехника', N'Трубы, фитинги');
SET IDENTITY_INSERT MaterialCategories OFF;

-- Примеры материалов
INSERT INTO Materials (Id, Name, Description, Article, UnitOfMeasure, MaterialCategoryId, CurrentStock, MinStockLevel, UnitCost) VALUES
(1, N'Бетон М300', N'Бетон класса B22.5', N'BET-M300', N'м³', 1, 100, 20, 5500),
(2, N'Цемент М500', N'Портландцемент', N'CEM-M500', N'мешок', 1, 500, 100, 450),
(3, N'Кирпич красный', N'Керамический кирпич', N'KIR-RED', N'шт', 2, 10000, 2000, 25),
(4, N'Арматура 12мм', N'Стальная арматура А500С', N'ARM-12', N'м', 3, 2000, 500, 85),
(5, N'Доска 50x150', N'Обрезная доска', N'DOS-50x150', N'м³', 4, 50, 10, 25000);
SET IDENTITY_INSERT Materials OFF;

-- Примеры клиентов
INSERT INTO Clients (Id, Name, Inn, Kpp, LegalAddress, ContactPerson, Phone, Email, ClientType) VALUES
(1, N'ООО "СтройИнвест"', N'7701234567', N'770101001', N'г. Москва, ул. Строителей, 1', N'Иванов И.И.', N'+7(999)123-45-67', N'info@stroyinvest.ru', 1),
(2, N'ЗАО "ГородЗастройка"', N'7707654321', N'770701001', N'г. Москва, пр. Мира, 100', N'Петров П.П.', N'+7(999)765-43-21', N'contact@gorodstroy.ru', 1),
(3, N'Иванов Иван Иванович', N'', N'', N'г. Москва, ул. Ленина, 10', N'', N'+7(999)111-22-33', N'ivanov@mail.ru', 0);
SET IDENTITY_INSERT Clients OFF;

-- Примеры подрядчиков
INSERT INTO Contractors (Id, Name, Inn, Kpp, Ogrn, LegalAddress, ContactPerson, Phone, Email, Rating, Specialization) VALUES
(1, N'ООО "СтройМастер"', N'7725123456', N'772501001', N'1157746123456', N'г. Москва, ул. Промышленная, 5', N'Сидоров С.С.', N'+7(999)222-33-44', N'info@stroymaster.ru', 5, N'Общестроительные работы'),
(2, N'ООО "ЭлектроМонтаж"', N'7725987654', N'772501002', N'1157746987654', N'г. Москва, ул. Электрическая, 10', N'Кузнецов К.К.', N'+7(999)333-44-55', N'info@electromont.ru', 4, N'Электромонтажные работы'),
(3, N'ООО "КровляПлюс"', N'7725112233', N'772501003', N'1157746112233', N'г. Москва, ул. Кровельная, 15', N'Новиков Н.Н.', N'+7(999)444-55-66', N'info@krovlya.ru', 5, N'Кровельные работы');
SET IDENTITY_INSERT Contractors OFF;

-- Примеры сотрудников
INSERT INTO Employees (Id, FirstName, LastName, MiddleName, Phone, Email, PositionId, HireDate, Status) VALUES
(1, N'Александр', N'Смирнов', N'Викторович', N'+7(999)555-66-77', N'smirnov@company.ru', 1, '2020-01-15', 0),
(2, N'Мария', N'Козлова', N'Александровна', N'+7(999)666-77-88', N'kozlova@company.ru', 2, '2021-03-10', 0),
(3, N'Дмитрий', N'Морозов', N'Петрович', N'+7(999)777-88-99', N'morozov@company.ru', 3, '2019-06-20', 0),
(4, N'Елена', N'Волкова', N'Сергеевна', N'+7(999)888-99-00', N'volkova@company.ru', 4, '2022-01-10', 0);
SET IDENTITY_INSERT Employees OFF;

-- Примеры проектов
INSERT INTO Projects (Id, Name, Description, Address, StartDate, PlannedEndDate, TotalBudget, CompletionPercentage, Status, ProjectTypeId, ClientId, GeneralContractorId, ProjectManagerId) VALUES
(1, N'Жилой дом на Ленина', N'Строительство 5-этажного жилого дома', N'г. Москва, ул. Ленина, 25', '2024-01-15', '2025-06-30', 50000000, 35, 1, 1, 1, 1, 1),
(2, N'Офисное здание "Премьер"', N'Бизнес-центр класса А', N'г. Москва, пр. Вернадского, 50', '2024-03-01', '2025-12-31', 150000000, 15, 1, 2, 2, 1, 1),
(3, N'Торговый центр "Галерея"', N'Торгово-развлекательный комплекс', N'г. Москва, ш. Энтузиастов, 30', '2023-06-01', '2024-12-31', 80000000, 75, 1, 3, 3, 2, 2);
SET IDENTITY_INSERT Projects OFF;

-- Примеры этапов работ
INSERT INTO WorkStages (Id, Name, Description, ProjectId, WorkTypeId, PlannedStartDate, PlannedEndDate, ActualStartDate, PlannedCost, ActualCost, CompletionPercentage, Status, ContractorId) VALUES
(1, N'Земляные работы', N'Рытьё котлована', 1, 1, '2024-01-15', '2024-02-15', '2024-01-15', 500000, 520000, 100, 2, 1),
(2, N'Фундамент', N'Заливка фундамента', 1, 2, '2024-02-16', '2024-04-30', '2024-02-20', 2500000, 2000000, 80, 1, 1),
(3, N'Возведение стен', N'Кладка стен 1-3 этажа', 1, 3, '2024-05-01', '2024-08-31', NULL, 3500000, 0, 0, 0, 1),
(4, N'Каркас здания', N'Монтаж металлоконструкций', 2, 2, '2024-03-01', '2024-08-31', '2024-03-05', 15000000, 8000000, 45, 1, 1);
SET IDENTITY_INSERT WorkStages OFF;

-- Примеры материалов проекта
INSERT INTO ProjectMaterials (Id, ProjectId, MaterialId, PlannedQuantity, ActualQuantity, PlannedCost, ActualCost, Status) VALUES
(1, 1, 1, 500, 480, 2750000, 2640000, 2),
(2, 1, 2, 1000, 950, 450000, 427500, 2),
(3, 1, 3, 50000, 0, 1250000, 0, 0),
(4, 1, 4, 5000, 3000, 425000, 255000, 1);
SET IDENTITY_INSERT ProjectMaterials OFF;

-- Примеры расходов проекта
INSERT INTO ProjectExpenses (Id, Name, Description, ProjectId, Category, Amount, ExpenseDate, IsPlanned, Notes) VALUES
(1, N'Бетон М300', N'Закупка бетона для фундамента', 1, 0, 2640000, '2024-02-20', 0, N'Оплачено'),
(2, N'Цемент М500', N'Закупка цемента', 1, 0, 427500, '2024-02-25', 0, N'Оплачено'),
(3, N'Работа бригады №1', N'Оплата земляных работ', 1, 1, 520000, '2024-02-15', 0, N'Акт подписан');
SET IDENTITY_INSERT ProjectExpenses OFF;