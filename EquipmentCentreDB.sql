-- ============================================
-- Equipment Centre Database
-- PROG3070 Group Project
-- ============================================

CREATE DATABASE EquipmentCentreDB;
GO

USE EquipmentCentreDB;
GO

-- ============================================
-- USERS
-- ============================================

CREATE TABLE Users
(
    UserID INT IDENTITY(1000000,1) PRIMARY KEY,
    UserName VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL,

    CONSTRAINT CK_Users_Role
        CHECK (Role IN ('Undergraduate', 'Graduate', 'Faculty'))
);
GO

-- ============================================
-- EQUIPMENT TYPES
-- ============================================

CREATE TABLE EquipmentTypes
(
    EquipmentTypeID INT PRIMARY KEY,
    EquipmentTypeName VARCHAR(50) NOT NULL UNIQUE
);
GO

-- ============================================
-- EQUIPMENT ITEMS
-- ============================================

CREATE TABLE EquipmentItems
(
    EquipmentID INT IDENTITY(1,1) PRIMARY KEY,

    ItemAssetTag VARCHAR(20) NOT NULL UNIQUE,

    EquipmentTypeID INT NOT NULL,

    FOREIGN KEY (EquipmentTypeID)
        REFERENCES EquipmentTypes(EquipmentTypeID)
);
GO

-- ============================================
-- RESERVATIONS
-- ============================================

CREATE TABLE Reservations
(
    ReservationID INT PRIMARY KEY,

    UserID INT NOT NULL,

    ReservationDate DATE NOT NULL,

    ReservationStatus VARCHAR(20) NOT NULL,

    FOREIGN KEY (UserID)
        REFERENCES Users(UserID),

    CONSTRAINT CK_Reservation_Status
        CHECK (ReservationStatus IN
        (
            'Pending',
            'Completed',
            'Cancelled'
        ))
);
GO

-- ============================================
-- RESERVATION ITEMS
-- ============================================

CREATE TABLE ReservationItems
(
    ReservationItemID INT PRIMARY KEY,

    ReservationID INT NOT NULL,

    EquipmentTypeID INT NOT NULL,

    Quantity INT NOT NULL,

    FOREIGN KEY (ReservationID)
        REFERENCES Reservations(ReservationID),

    FOREIGN KEY (EquipmentTypeID)
        REFERENCES EquipmentTypes(EquipmentTypeID),

    CONSTRAINT CK_ReservationItems_Quantity
        CHECK (Quantity > 0)
);
GO

-- ============================================
-- LOAN POLICIES
-- ============================================

CREATE TABLE LoanPolicies
(
    PolicyID INT IDENTITY(1,1) PRIMARY KEY,

    EquipmentTypeID INT NOT NULL,

    UserRole VARCHAR(20) NOT NULL,

    MaxLoanDays INT NOT NULL,

    FOREIGN KEY (EquipmentTypeID)
        REFERENCES EquipmentTypes(EquipmentTypeID),

    CONSTRAINT CK_LoanPolicies_Role
        CHECK (UserRole IN
        (
            'Undergraduate',
            'Graduate',
            'Faculty'
        )),

    CONSTRAINT CK_LoanPolicies_Days
        CHECK (MaxLoanDays > 0)
);
GO

-- ============================================
-- LOANS
-- ============================================

CREATE TABLE Loans
(
    LoanID INT IDENTITY(1,1) PRIMARY KEY,

    ReservationID INT NOT NULL,

    ItemAssetTag VARCHAR(20) NOT NULL,

    CheckoutDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    ReturnDate DATE NULL,
    LoanStatus VARCHAR(20) NOT NULL,

    FOREIGN KEY (ReservationID)
        REFERENCES Reservations(ReservationID),

    FOREIGN KEY (ItemAssetTag)
        REFERENCES EquipmentItems(ItemAssetTag)
);



-- ============================================
-- MAINTENANCE
-- ============================================

CREATE TABLE Maintenance
(
    MaintenanceID INT IDENTITY(1,1) PRIMARY KEY,

    ItemAssetTag VARCHAR(20) NOT NULL,

    MaintStart DATE NOT NULL,

    MaintEnd DATE NULL,

    MaintDesc VARCHAR(255) NOT NULL,

    CONSTRAINT FK_Maintenance_Equipment
        FOREIGN KEY (ItemAssetTag)
        REFERENCES EquipmentItems(ItemAssetTag),

    CONSTRAINT CK_Maintenance_Dates
        CHECK
        (
            MaintEnd IS NULL
            OR MaintEnd >= MaintStart
        )
);
GO