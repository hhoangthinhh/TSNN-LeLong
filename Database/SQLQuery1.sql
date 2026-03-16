INSERT INTO ChargingRodType (descript, parameter) VALUES
(N'Sạc lá chì dưới 2.0mm', N'4.5mm'),
(N'Sạc lá chì từ 2.0mm đến 2.5mm', N'5.2mm'),
(N'Sạc lá chì từ 2.5mm trở lên', N'8.3mm');

INSERT INTO  Machine(machineID, machineName, chargingRodTypeID, loca, sta, descript) VALUES
('H1', N'Máy sạc điện hóa thành', 1, N'Xưởng H', 1, N'Máy hoạt động ổn định'),
('H2', N'Máy sạc điện hóa thành', 2, N'Xưởng H', 1, N'Máy mới'),
('H3', N'Máy sạc điện hóa thành', 3, N'Xưởng H', 1, N'Máy công suất cao'),
('H4', N'Máy sạc điện hóa thành', 4, N'Xưởng H', 0, N'Đang bảo trì'),
('H5', N'Máy sạc điện hóa thành', 5, N'Xưởng H', 1, N'Máy hoạt động');

INSERT INTO MachineItem (machineID, itemName, maintainanceCycle, lastMaintenanceDate, nextMaintenanceDate) VALUES
('H1', 1, 180, '2025-01-01', '2025-04-01'),
('H1', 2, 90, '2025-02-01', '2025-05-01'),
('H2', 1, 180, '2025-01-15', '2025-04-15'),
('H3', 2, 90, '2025-02-10', '2025-05-10'),
('H4', 1, 180, '2025-03-01', '2025-06-01'),
('H4', 2, 90, '2025-02-10', '2025-05-10');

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

select * from Machine

select * from MachineItem

delete from MachineItem
delete from Machine
delete from ChargingRodType
delete from MaintenanceHistory
delete from Users