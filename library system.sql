USE LibraryDB;
GO

-- STEP 1: DROP TABLES IN CORRECT ORDER (Child tables first)
-- This prevents "Foreign Key Constraint" errors
DROP TABLE IF EXISTS Circulation;
DROP TABLE IF EXISTS Members;
DROP TABLE IF EXISTS Genres;
DROP TABLE IF EXISTS Authors;
DROP TABLE IF EXISTS Books;
DROP TABLE IF EXISTS Users;
GO

-- STEP 2: CREATE THE TABLES
-- Matches your C# Code: dgvBooks, txtTitle, txtAuthor, txtISBN

CREATE TABLE Books (
    ID INT PRIMARY KEY IDENTITY(1,1), -- Must be 'ID' for your dgvBooks
    Title NVARCHAR(255) NOT NULL,
    Author NVARCHAR(255),
    ISBN NVARCHAR(50),                -- Required by your BookManager.cs
    IsBorrowed BIT DEFAULT 0          -- Required by your BookRepository.cs
);

CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    UserRole NVARCHAR(20) DEFAULT 'Librarian'
);

CREATE TABLE Members (
    MemberID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    PhoneNumber NVARCHAR(20)
);

CREATE TABLE Circulation (
    IssueID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT NOT NULL,
    MemberID INT NOT NULL,
    IssueDate DATETIME DEFAULT GETDATE(),
    ReturnDate DATETIME NULL,
    Status NVARCHAR(20) DEFAULT 'Issued', 
    FOREIGN KEY (BookID) REFERENCES Books(ID), -- References 'ID' from Books
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);
GO

-- STEP 3: INSERT INITIAL DATA
INSERT INTO Users (Username, Password, UserRole) 
VALUES ('admin', 'admin123', 'Admin');

-- Add one sample book to test your LoadData()
INSERT INTO Books (Title, Author, ISBN, IsBorrowed)
VALUES ('The C# Player''s Guide', 'RB Whitaker', '978-0985580131', 0);
GO
CREATE TABLE IssuedBooks (
    IssueID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT NOT NULL,
    MemberID INT NOT NULL,
    IssueDate DATETIME NOT NULL,
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL, -- Null until the book is returned
    Status NVARCHAR(50) DEFAULT 'Issued',
    
    -- Foreign Keys ensure you can't issue a book that doesn't exist
    FOREIGN KEY (BookID) REFERENCES Books(ID),
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);
-- Add FineAmount to track the money collected
ALTER TABLE IssuedBooks ADD FineAmount DECIMAL(18, 2) DEFAULT 0;
GO

-- Final check to see if tables are created
SELECT * FROM Books;
SELECT * FROM Users;
SELECT * FROM Members;