
create table ChargingRodType (
	chargingRodTypeID INT IDENTITY(1,1) PRIMARY KEY,
	descript NVARCHAR(200),
	parameter NVARCHAR(100)
)

create table Machine (
	machineID VARCHAR(10) PRIMARY KEY,
	machineName NVARCHAR(100),
	chargingRodTypeID INT,
	loca NVARCHAR(50),
	sta INT,
	descript NVARCHAR(50),

	CONSTRAINT PK_Machine_CharginRodType 
	FOREIGN KEY (chargingRodTypeID)
	REFERENCES ChargingRodType(chargingRodTypeID)
)

create table MachineItem(
	itemID INT IDENTITY(1,1) PRIMARY KEY,
	machineID VARCHAR(10),
	itemName NVARCHAR(100),
	maintainanceCycle INT,
	lastMaintenanceDate DATE,
	nextMaintenanceDate DATE,

	CONSTRAINT PK_MachineItem_Machine
	FOREIGN KEY (machineID)
	REFERENCES Machine(machineID)
)

create table Users (
	userID VARCHAR(50) PRIMARY KEY,
	userName NVARCHAR(100), 
	pass NVARCHAR(100),
	fullName NVARCHAR(100),
	roles INT,
	sta INT
)

create table MaintenanceHistory (
	maintenanceID INT IDENTITY(1,1) PRIMARY KEY,
	itemID INT, 
	userID VARCHAR(50),
	maintenanceDate DATE,
	maintencanceContent NVARCHAR(500),
	sta NVARCHAR(100),

	CONSTRAINT PK_MaintenanceHistory_MachineItem
	FOREIGN KEY (itemID)
	REFERENCES MachineItem(itemID),

	CONSTRAINT PK_MaintenanceHistory_Users
	FOREIGN KEY (userID)
	REFERENCES Users(userID)
)
GO

CREATE PROCEDURE GetMaintenanceHistoryByMachine 
    @machineID VARCHAR(10)
AS
BEGIN
    SELECT 
        m.machineID,
        m.machineName,
        mi.itemName,
        mh.maintenanceDate,
        mh.maintencanceContent,
        u.fullName
    FROM MaintenanceHistory mh
    JOIN MachineItem mi ON mh.itemID = mi.itemID
    JOIN Machine m ON mi.machineID = m.machineID
    JOIN Users u ON mh.userID = u.userID
    WHERE m.machineID = @machineID
    ORDER BY mh.maintenanceDate DESC
END 

INSERT INTO ChargingRodType (descript, parameter) VALUES
(N'Sạc lá chì dưới 2.0mm', N'4.5mm'),
(N'Sạc lá chì từ 2.0mm đến 2.5mm', N'5.2mm'),
(N'Sạc lá chì từ 2.5mm trở lên', N'8.3mm');

INSERT INTO Machine (machineID, machineName, chargingRodTypeID, loca, sta, descript) VALUES
('H1', N'Máy sạc điện hóa thành', 1, N'Xưởng H', 1, N'Máy hoạt động ổn định'),
('H2', N'Máy sạc điện hóa thành', 2, N'Xưởng H', 1, N'Máy mới'),
('H3', N'Máy sạc điện hóa thành', 3, N'Xưởng H', 1, N'Máy công suất cao'),
('H4', N'Máy sạc điện hóa thành', 4, N'Xưởng H', 0, N'Đang bảo trì'),
('H5', N'Máy sạc điện hóa thành', 5, N'Xưởng H', 1, N'Máy hoạt động');

INSERT INTO MachineItem (machineID, itemName, maintainanceCycle, lastMaintenanceDate, nextMaintenanceDate) VALUES
('H1', N'Ống chì', 180, '2025-01-01', '2025-04-01'),
('H1', N'Cây chì', 90, '2025-02-01', '2025-05-01'),
('H2', N'Ống chì', 180, '2025-01-15', '2025-04-15'),
('H3', N'Cây chì', 90, '2025-02-10', '2025-05-10'),
('H4', N'Ống chì', 180, '2025-03-01', '2025-06-01'),
('H4', N'Cây chì', 90, '2025-02-10', '2025-05-10');

INSERT INTO Users (userID, userName, pass, fullName, roles, sta) VALUES
('U01', 'tech01', '123456', N'Nguyễn Văn Nam', 1, 1),
('U02', 'tech02', '123456', N'Trần Văn Bình', 1, 1),
('U03', 'admin01', 'admin123', N'Lê Minh Quân', 0, 1),
('U04', 'tech03', '123456', N'Phạm Văn Hải', 1, 1),
('U05', 'tech04', '123456', N'Hoàng Văn Long', 1, 1),
('H37147', 'pthinh', '123456', N'Lê Hoàng Phúc Thịnh', 1, 1);

INSERT INTO MaintenanceHistory (itemID, userID, maintenanceDate, maintencanceContent, sta) VALUES
(1, 'H37147', '2025-03-01', N'Thay ống chì mới', N'Hoàn thành'),
(2, 'U02', '2025-03-05', N'Vệ sinh cây chì', N'Hoàn thành'),
(3, 'U01', '2025-03-10', N'Kiểm tra và thay thế', N'Hoàn thành'),
(4, 'U04', '2025-03-15', N'Bảo dưỡng định kỳ', N'Hoàn thành'),
(5, 'U05', '2025-03-20', N'Thay ống chì do hỏng', N'Hoàn thành');