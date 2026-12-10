-- ============================================
-- Insertion Statements for EquipmentCentreDB
-- PROG3070 Group Project
-- ============================================

USE EquipmentCentreDB;
GO

SELECT * FROM Loans;
-- ============================================
-- Equipment Types
-- ============================================

INSERT INTO EquipmentTypes
(EquipmentTypeID, EquipmentTypeName)
VALUES
(1, 'Laptop'),
(2, 'Camera'),
(3, 'Tablet'),
(4, 'Projector'),
(5, 'Microphone');
GO

-- ============================================
-- Equipment Items
-- ============================================

INSERT INTO EquipmentItems
(ItemAssetTag, EquipmentTypeID)
VALUES
('LAP-001',1),
('LAP-002',1),
('LAP-003',1),
('LAP-004',1),
('LAP-005',1),
('LAP-006',1),
('LAP-007',1),
('LAP-008',1),
('LAP-009',1),
('LAP-010',1),

('CAM-010',2),
('CAM-011',2),
('CAM-012',2),
('CAM-013',2),
('CAM-014',2),

('TAB-001',3),
('TAB-002',3),
('TAB-003',3),
('TAB-004',3),

('PRO-001',4),
('PRO-002',4),
('PRO-003',4),
('PRO-004',4),

('MIC-005',5),
('MIC-006',5),
('MIC-007',5),
('MIC-008',5);
GO

-- ============================================
-- Loan Policies
-- ============================================

INSERT INTO LoanPolicies
(EquipmentTypeID, UserRole, MaxLoanDays)
VALUES

(1,'Undergraduate',7),
(1,'Graduate',14),
(1,'Faculty',14),

(2,'Undergraduate',7),
(2,'Graduate',14),
(2,'Faculty',14),

(3,'Undergraduate',7),
(3,'Graduate',14),
(3,'Faculty',14),

(4,'Undergraduate',3),
(4,'Graduate',7),
(4,'Faculty',7),

(5,'Undergraduate',7),
(5,'Graduate',14),
(5,'Faculty',14);
GO


-- ============================================
-- Users
-- ============================================

INSERT INTO Users
(UserName, Role)
VALUES
('Michael Turner', 'Undergraduate'),
('Sophia Bennett', 'Graduate'),
('Daniel Fraser', 'Undergraduate'),
('Rebecca Collins', 'Faculty'),
('Harpreet Singh', 'Graduate'),
('Emily Zhao', 'Undergraduate'),
('Lucas Martin', 'Graduate'),
('Natalie Brooks', 'Undergraduate'),
('Jonathan Reid', 'Faculty'),
('Ashley Moore', 'Undergraduate'),
('Devon Clarke', 'Graduate'),
('Isabella Costa', 'Undergraduate'),
('Marcus O''Neill', 'Graduate'),
('Chloe Patterson', 'Undergraduate'),
('Dr. Karen Doyle', 'Faculty'),
('Samuel Wright', 'Undergraduate'),
('Aisha Rahman', 'Graduate'),
('Tyler McKenzie', 'Undergraduate'),
('Julia Morin', 'Graduate'),
('Connor Walsh', 'Undergraduate'),
('Dr. Linda Barrett', 'Faculty'),
('Jordan Peters', 'Undergraduate'),
('Mei Lin', 'Graduate'),
('Anthony Russo', 'Undergraduate'),
('Sarah Ibrahim', 'Graduate'),
('Logan Price', 'Undergraduate');
GO

-- ============================================
-- Reservations
-- ============================================

INSERT INTO Reservations
(ReservationID, UserID, ReservationDate, ReservationStatus)
VALUES
(1,1000000,'2026-01-05','Completed'),
(2,1000001,'2026-01-08','Completed'),
(3,1000002,'2026-01-12','Completed'),
(4,1000003,'2026-01-15','Completed'),
(5,1000004,'2026-01-18','Completed'),
(6,1000005,'2026-01-20','Completed'),
(7,1000006,'2026-01-22','Completed'),
(8,1000007,'2026-01-24','Completed'),
(9,1000008,'2026-01-26','Completed'),
(10,1000009,'2026-01-28','Completed'),
(11,1000000,'2026-02-01','Cancelled');
GO

-- ============================================
-- Reservation Items
-- ============================================

INSERT INTO ReservationItems
(ReservationItemID, ReservationID, EquipmentTypeID, Quantity)
VALUES
(1,1,1,1),
(2,2,1,1),
(3,3,4,1),
(4,4,5,1),
(5,5,1,1),
(6,6,3,1),
(7,7,2,1),
(8,8,1,1),
(9,9,4,1),
(10,10,5,1),
(11,11,2,1);
GO

-- ============================================
-- Loans
-- ============================================

INSERT INTO Loans
(
    ReservationID,
    ItemAssetTag,
    CheckoutDate,
    DueDate,
    ReturnDate,
    LoanStatus
)
VALUES
(1, 'LAP-001', '2026-01-06', '2026-01-13', '2026-01-12', 'Returned'),
(3, 'LAP-002', '2026-01-09', '2026-01-23', '2026-01-22', 'Returned'),
(4, 'PRO-001', '2026-01-13', '2026-01-20', NULL, 'OnLoan'),
(5, 'MIC-005', '2026-01-16', '2026-01-19', '2026-01-19', 'Returned'),
(6, 'LAP-003', '2026-01-19', '2026-02-02', NULL, 'Overdue'),
(7, 'TAB-001', '2026-01-21', '2026-01-28', '2026-01-27', 'Returned'),
(8, 'CAM-011', '2026-01-23', '2026-02-06', NULL, 'OnLoan');
GO

-- ============================================
-- Maintenance
-- ============================================

INSERT INTO Maintenance
(
    ItemAssetTag,
    MaintStart,
    MaintEnd,
    MaintDesc
)
VALUES
(
    'LAP-001',
    '2026-02-01',
    '2026-02-03',
    'Screen replaced'
),
(
    'MIC-005',
    '2026-01-25',
    '2026-01-26',
    'Cable replaced'
),
(
    'LAP-004',
    '2026-02-10',
    '2026-02-12',
    'Battery replaced'
),
(
    'LAP-006',
    '2026-02-20',
    '2026-02-21',
    'Keyboard replaced'
);
GO