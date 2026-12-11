CREATE OR ALTER FUNCTION dbo.fn_GetTotalBookTitles()
RETURNS INT
AS
BEGIN
    -- Declare a variable to store the total
    DECLARE @Total INT;

    -- COUNT counts the number of book records
    SELECT @Total = COUNT(*)
    FROM Books;

    -- Return the calculated value
    RETURN @Total;
END;




CREATE  FUNCTION dbo.fn_GetAvailableBooks()
RETURNS INT
AS
BEGIN
    DECLARE @Available INT;

    -- SUM adds all available quantities
    SELECT @Available = ISNULL(SUM(AvailableQuantity), 0)
    FROM Books;

    -- Return available copies
    RETURN @Available;
END;




CREATE OR ALTER FUNCTION dbo.fn_CalculateFine
(
    @DueDate DATE,
    @ReturnDate DATE,
    @FinePerDay DECIMAL(10,2)
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    -- Variable to store fine
    DECLARE @Fine DECIMAL(10,2);

    -- If required dates or rate are invalid, return zero
    IF @DueDate IS NULL OR @ReturnDate IS NULL
       OR @FinePerDay IS NULL OR @FinePerDay < 0
    BEGIN
        RETURN 0;
    END;

    -- If returned on time or early, there is no fine
    IF @ReturnDate <= @DueDate
    BEGIN
        SET @Fine = 0;
    END
    ELSE
    BEGIN
        -- Calculate overdue days multiplied by daily rate
        SET @Fine =
            DATEDIFF(DAY, @DueDate, @ReturnDate) * @FinePerDay;
    END;

    -- Return calculated fine
    RETURN @Fine;
END;





CREATE  FUNCTION dbo.fn_GetTotalFinePaid
(
    @IssueID INT
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @TotalPaid DECIMAL(10,2);

    -- SUM adds all payments for the selected issue
    SELECT @TotalPaid = ISNULL(SUM(AmountPaid), 0)
    FROM FinePayments
    WHERE IssueID = @IssueID;

    -- Return total payment
    RETURN @TotalPaid;
END;


CREATE  FUNCTION dbo.fn_GetBooksByAuthor
(
    @AuthorID INT
)
RETURNS TABLE
AS
RETURN
(
    -- Get books belonging to the selected author
    SELECT
        BookID,
        Title,
        ISBN,
        Publisher,
        Price,
        TotalQuantity,
        AvailableQuantity
    FROM Books
    WHERE AuthorID = @AuthorID
);



CREATE  FUNCTION dbo.fn_GetMemberIssues
(
    @MemberID INT
)
RETURNS TABLE
AS
RETURN
(
    -- Join three tables to get meaningful information
    SELECT
        Issues.IssueID,
        Books.Title,
        Members.MemberName,
        Issues.IssueDate,
        Issues.DueDate,
        Issues.ReturnDate,
        Issues.FineAmount,
        Issues.Status

    FROM Issues

    -- Connect Issues with Books
    INNER JOIN Books
        ON Issues.BookID = Books.BookID

    -- Connect Issues with Members
    INNER JOIN Members
        ON Issues.MemberID = Members.MemberID

    -- Return records for selected member
    WHERE Issues.MemberID = @MemberID
);









CREATE  FUNCTION dbo.fn_GetOverdueIssues
(
    @Today DATE
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        Issues.IssueID,
        Books.Title,
        Members.MemberName,
        Issues.IssueDate,
        Issues.DueDate,
        DATEDIFF(DAY, Issues.DueDate, @Today) AS OverdueDays

    FROM Issues

    INNER JOIN Books
        ON Issues.BookID = Books.BookID

    INNER JOIN Members
        ON Issues.MemberID = Members.MemberID

    -- Only show books that are still issued
    WHERE Issues.Status = 'Issued'

      -- Due date must be before today's date
      AND Issues.DueDate < @Today
);







CREATE  FUNCTION dbo.fn_GetMemberBorrowingSummary()
RETURNS @Result TABLE
(
    MemberID INT,
    MemberName VARCHAR(100),
    TotalBorrowed INT,
    CurrentlyIssued INT,
    TotalReturned INT,
    TotalFine DECIMAL(10,2)
)
AS
BEGIN

    -- Insert member borrowing information
    INSERT INTO @Result
    (
        MemberID,
        MemberName,
        TotalBorrowed,
        CurrentlyIssued,
        TotalReturned,
        TotalFine
    )

    SELECT
        Members.MemberID,
        Members.MemberName,

        -- Count all borrowing records
        COUNT(Issues.IssueID),

        -- Count books that are currently issued
        SUM(
            CASE
                WHEN Issues.Status = 'Issued' THEN 1
                ELSE 0
            END
        ),

        -- Count books that have been returned
        SUM(
            CASE
                WHEN Issues.Status = 'Returned' THEN 1
                ELSE 0
            END
        ),

        -- Calculate total fines
        ISNULL(SUM(Issues.FineAmount), 0)

    FROM Members

    -- Connect Members with Issues
    LEFT JOIN Issues
        ON Members.MemberID = Issues.MemberID

    -- Group records for each member
    GROUP BY
        Members.MemberID,
        Members.MemberName;

    -- Return the completed table
    RETURN;
END;



CREATE  FUNCTION dbo.fn_GetBookInventoryReport()
RETURNS @Result TABLE
(
    BookID INT,
    BookTitle VARCHAR(150),
    AuthorName VARCHAR(100),
    TotalQuantity INT,
    AvailableQuantity INT,
    IssuedQuantity INT,
    TotalIssueRecords INT
)
AS
BEGIN

    -- Insert book inventory information
    INSERT INTO @Result
    (
        BookID,
        BookTitle,
        AuthorName,
        TotalQuantity,
        AvailableQuantity,
        IssuedQuantity,
        TotalIssueRecords
    )

    SELECT
        Books.BookID,
        Books.Title,
        Authors.AuthorName,
        Books.TotalQuantity,
        Books.AvailableQuantity,

        -- Calculate copies currently issued
        Books.TotalQuantity - Books.AvailableQuantity,

        -- Count all issue records for this book
        COUNT(Issues.IssueID)

    FROM Books

    -- Get author name
    INNER JOIN Authors
        ON Books.AuthorID = Authors.AuthorID

    -- Include books that have never been issued
    LEFT JOIN Issues
        ON Books.BookID = Issues.BookID

    -- Group information by book
    GROUP BY
        Books.BookID,
        Books.Title,
        Authors.AuthorName,
        Books.TotalQuantity,
        Books.AvailableQuantity;

    RETURN;
END;




CREATE  FUNCTION dbo.fn_GetFinePaymentSummary()
RETURNS @Result TABLE
(
    IssueID INT,
    BookTitle VARCHAR(150),
    MemberName VARCHAR(100),
    TotalFine DECIMAL(10,2),
    TotalPaid DECIMAL(10,2),
    RemainingFine DECIMAL(10,2)
)
AS
BEGIN

    -- Insert fine and payment information
    INSERT INTO @Result
    (
        IssueID,
        BookTitle,
        MemberName,
        TotalFine,
        TotalPaid,
        RemainingFine
    )

    SELECT
        Issues.IssueID,
        Books.Title,
        Members.MemberName,

        -- Fine calculated when book was returned
        Issues.FineAmount,

        -- Add all payments for this issue
        ISNULL(SUM(FinePayments.AmountPaid), 0),

        -- Calculate remaining fine
        Issues.FineAmount -
        ISNULL(SUM(FinePayments.AmountPaid), 0)

    FROM Issues

    -- Connect issue with book
    INNER JOIN Books
        ON Issues.BookID = Books.BookID

    -- Connect issue with member
    INNER JOIN Members
        ON Issues.MemberID = Members.MemberID

    -- Connect issue with payments
    LEFT JOIN FinePayments
        ON Issues.IssueID = FinePayments.IssueID

    -- Group payment information for each issue
    GROUP BY
        Issues.IssueID,
        Books.Title,
        Members.MemberName,
        Issues.FineAmount;

    RETURN;
END;


-- 1. Total number of book titles
SELECT dbo.fn_GetTotalBookTitles() AS TotalBookTitles;
GO

-- 2. Total available book copies
SELECT dbo.fn_GetAvailableBooks() AS AvailableCopies;
GO

-- 3. Calculate fine
-- Due date: 18 December
-- Return date: 21 December
-- Fine per day: 50
SELECT dbo.fn_CalculateFine(
    '2026-12-18',
    '2026-12-21',
    50
) AS CalculatedFine;
GO

-- 4. Total fine paid for issue 1
SELECT dbo.fn_GetTotalFinePaid(1) AS TotalPaid;
GO