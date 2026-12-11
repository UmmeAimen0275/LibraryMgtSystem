CREATE DATABASE LibraryManagementSystem
use LibraryManagementSystem

CREATE TABLE Users
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    UserName VARCHAR(50) NOT NULL UNIQUE,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) CHECK (Role IN ('Admin', 'Librarian')),
    IsActive BIT DEFAULT 1
);

INSERT INTO Users
(UserName, FullName, Email, PasswordHash, Role)
VALUES
('admin', 'Ali Ahmed', 'admin@gmail.com', 'temp_hash_1', 'Admin'),
('librarian', 'Ayesha Khan', 'ayesha@gmail.com', 'temp_hash_2', 'Librarian'),
('staff1', 'Ahmed Raza', 'ahmed@gmail.com', 'temp_hash_3', 'Librarian');


CREATE TABLE Members
(
    MemberID INT PRIMARY KEY IDENTITY(1,1),
    MemberName VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Phone VARCHAR(20) NOT NULL,
    Address VARCHAR(200),
    RegistrationDate DATE DEFAULT GETDATE(),
    Status VARCHAR(20) DEFAULT 'Active'
        CHECK (Status IN ('Active', 'Suspended'))
);


INSERT INTO Members
(MemberName, Email, Phone, Address, Status)
VALUES
('Ayesha Khan', 'ayesha@gmail.com', '03001234567', 'Rawalpindi', 'Active'),
('Fatima Ali', 'fatima@gmail.com', '03007654321', 'Islamabad', 'Active'),
('Hassan Ahmed', 'hassan@gmail.com', '03001112222', 'Rawalpindi', 'Suspended');

SELECT * FROM Members;


CREATE TABLE Authors
(
    AuthorID INT PRIMARY KEY IDENTITY(1,1),
    AuthorName VARCHAR(100) NOT NULL,
    Biography VARCHAR(300)
);

INSERT INTO Authors (AuthorName, Biography)
VALUES
('Robert C. Martin', 'Software engineering author'),
('J.K. Rowling', 'Harry Potter author'),
('Robert Kiyosaki', 'Business and finance author');

SELECT * FROM Authors;


CREATE TABLE Books
(
    BookID INT PRIMARY KEY IDENTITY(1,1),
    Title VARCHAR(150) NOT NULL,
    ISBN VARCHAR(20) UNIQUE,
    AuthorID INT NOT NULL,
    Publisher VARCHAR(100),
    Price DECIMAL(10,2) CHECK (Price >= 0),
    TotalQuantity INT CHECK (TotalQuantity >= 0),
    AvailableQuantity INT CHECK
        (AvailableQuantity >= 0 ),

    FOREIGN KEY (AuthorID) REFERENCES Authors(AuthorID)
);

INSERT INTO Books
(Title, ISBN, AuthorID, Publisher, Price, TotalQuantity, AvailableQuantity)
VALUES
('Clean Code', '9780132350884', 1, 'Prentice Hall', 2500, 5, 5),
('Harry Potter', '9780747532699', 2, 'Bloomsbury', 1800, 3, 3),
('Rich Dad Poor Dad', '9781612680194', 3, 'Plata Publishing', 1500, 4, 4);

SELECT * FROM Books;

CREATE TABLE Issues
(
    IssueID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT NOT NULL,
    MemberID INT NOT NULL,
    UserID INT NOT NULL,
    IssueDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    ReturnDate DATE,
    FineAmount DECIMAL(10,2) DEFAULT 0,
    Status VARCHAR(20) DEFAULT 'Issued',

    FOREIGN KEY (BookID) REFERENCES Books(BookID),
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),

    CHECK (DueDate >= IssueDate),
    CHECK (FineAmount >= 0),
    CHECK (Status IN ('Issued', 'Returned'))
);


INSERT INTO Issues
(BookID, MemberID, UserID, IssueDate, DueDate, Status)
VALUES
(1, 1, 1, '2026-12-10', '2026-12-24', 'Issued'),
(2, 2, 2, '2026-11-20', '2026-12-04', 'Returned');

select * from issues

CREATE TABLE FinePayments
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    IssueID INT NOT NULL,
    AmountPaid DECIMAL(10,2) CHECK (AmountPaid > 0),
    PaymentDate DATETIME DEFAULT GETDATE(),
    PaymentMethod VARCHAR(30)
        CHECK (PaymentMethod IN ('Cash', 'Card', 'Other')),

    FOREIGN KEY (IssueID) REFERENCES Issues(IssueID)
);


INSERT INTO FinePayments
(IssueID, AmountPaid, PaymentMethod)
VALUES
(2, 20, 'Cash');

SELECT * FROM FinePayments;



ALTER TABLE Issues
ADD ReturnCondition VARCHAR(30) NULL;