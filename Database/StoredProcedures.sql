CREATE  PROCEDURE sp_AddUser
    @UserName VARCHAR(50),
    @FullName VARCHAR(100),
    @Email VARCHAR(100),
    @PasswordHash VARCHAR(255),
    @Role VARCHAR(20)
AS
BEGIN
  

    --  Check that required fields are not empty
    IF @UserName IS NULL OR @UserName = ''
       OR @FullName IS NULL OR @FullName = ''
       OR @Email IS NULL OR @Email = ''
       OR @PasswordHash IS NULL OR @PasswordHash = ''
    BEGIN
        THROW 50001, 'Please fill all required fields.', 1;
    END;

     --Check that the role is valid
    IF @Role IS NULL OR @Role NOT IN ('Admin', 'Librarian')
    BEGIN
        THROW 50002, 'Role must be Admin or Librarian.', 1;
    END;

    --  Check whether username already exists
    IF EXISTS (SELECT 1 FROM Users WHERE UserName = @UserName)
    BEGIN
        THROW 50003, 'Username already exists.', 1;
    END;

    --  Check whether email already exists
    IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
    BEGIN
        THROW 50004, 'Email already exists.', 1;
    END;

    --  Insert the new user into Users table
    INSERT INTO Users
    (UserName, FullName, Email, PasswordHash, Role)
    VALUES
    (@UserName, @FullName, @Email, @PasswordHash, @Role);

    PRINT 'User registered successfully.';
END;


CREATE  PROCEDURE sp_LoginUser
    @UserName VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- Find an active user with the entered username
    SELECT UserID, UserName, FullName, Email,
           PasswordHash, Role, IsActive
    FROM Users
    WHERE UserName = @UserName
      AND IsActive = 1;

   
END;




CREATE  PROCEDURE sp_AddMember
    @MemberName VARCHAR(100),
    @Email VARCHAR(100),
    @Phone VARCHAR(20),
    @Address VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check required member information
    IF @MemberName IS NULL OR @MemberName = ''
       OR @Phone IS NULL OR @Phone = ''
    BEGIN
        THROW 50005, 'Member name and phone are required.', 1;
    END;

    -- Check whether the email is already used
    --  only check if an email was provided
    IF @Email IS NOT NULL AND @Email <> ''
       AND EXISTS (SELECT 1 FROM Members WHERE Email = @Email)
    BEGIN
        THROW 50006, 'Member email already exists.', 1;
    END;

    -- Add member
    INSERT INTO Members
    (MemberName, Email, Phone, Address)
    VALUES
    (@MemberName, @Email, @Phone, @Address);

    PRINT 'Member added successfully.';
END;


CREATE OR ALTER PROCEDURE sp_UpdateMember
    @MemberID INT,
    @MemberName VARCHAR(100),
    @Email VARCHAR(100),
    @Phone VARCHAR(20),
    @Address VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    -- First check whether this member exists
    IF NOT EXISTS (SELECT 1 FROM Members WHERE MemberID = @MemberID)
    BEGIN
        THROW 50007, 'Member does not exist.', 1;
    END;

    -- Check required fields
    IF @MemberName IS NULL OR @MemberName = ''
       OR @Phone IS NULL OR @Phone = ''
    BEGIN
        THROW 50008, 'Member name and phone are required.', 1;
    END;

    -- Check whether another member already uses this email
    IF @Email IS NOT NULL AND @Email <> ''
       AND EXISTS
       (
           SELECT 1 FROM Members
           WHERE Email = @Email
           AND MemberID <> @MemberID
       )
    BEGIN
        THROW 50009, 'Email is already used by another member.', 1;
    END;

    -- Update the selected member
    UPDATE Members
    SET MemberName = @MemberName,
        Email = @Email,
        Phone = @Phone,
        Address = @Address
    WHERE MemberID = @MemberID;

    PRINT 'Member updated successfully.';
END;

CREATE OR ALTER PROCEDURE sp_AddAuthor
    @AuthorName VARCHAR(100),
    @Biography VARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;

    -- Check author name
    IF @AuthorName IS NULL OR @AuthorName = ''
    BEGIN
        THROW 50010, 'Author name is required.', 1;
    END;

    -- Insert author
    INSERT INTO Authors
    (AuthorName, Biography)
    VALUES
    (@AuthorName, @Biography);

    PRINT 'Author added successfully.';
END;

CREATE  PROCEDURE sp_AddBook
    @Title VARCHAR(150),
    @ISBN VARCHAR(20),
    @AuthorID INT,
    @Publisher VARCHAR(100),
    @Price DECIMAL(10,2),
    @TotalQuantity INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check book title
    IF @Title IS NULL OR @Title = ''
    BEGIN
        THROW 50011, 'Book title is required.', 1;
    END;

    -- Check whether author exists
    IF NOT EXISTS (SELECT 1 FROM Authors WHERE AuthorID = @AuthorID)
    BEGIN
        THROW 50012, 'Author does not exist.', 1;
    END;

    -- Price and quantity cannot be negative
    IF @Price < 0 OR @TotalQuantity < 0
    BEGIN
        THROW 50013, 'Price and quantity cannot be negative.', 1;
    END;

    -- Check duplicate ISBN
    IF @ISBN IS NOT NULL AND @ISBN <> ''
       AND EXISTS (SELECT 1 FROM Books WHERE ISBN = @ISBN)
    BEGIN
        THROW 50014, 'ISBN already exists.', 1;
    END;

    -- Insert book
    -- Initially, all copies are available
    INSERT INTO Books
    (
        Title, ISBN, AuthorID, Publisher,
        Price, TotalQuantity, AvailableQuantity
    )
    VALUES
    (
        @Title, NULLIF(@ISBN, ''), @AuthorID, @Publisher,
        @Price, @TotalQuantity, @TotalQuantity
    );

    PRINT 'Book added successfully.';
END;






CREATE  PROCEDURE sp_UpdateBook
    @BookID INT,
    @Title VARCHAR(150),
    @ISBN VARCHAR(20),
    @AuthorID INT,
    @Publisher VARCHAR(100),
    @Price DECIMAL(10,2),
    @TotalQuantity INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether book exists
    IF NOT EXISTS (SELECT 1 FROM Books WHERE BookID = @BookID)
    BEGIN
        THROW 50015, 'Book does not exist.', 1;
    END;

    -- Check author
    IF NOT EXISTS (SELECT 1 FROM Authors WHERE AuthorID = @AuthorID)
    BEGIN
        THROW 50016, 'Author does not exist.', 1;
    END;

    -- Check price and quantity
    IF @Price < 0 OR @TotalQuantity < 0
    BEGIN
        THROW 50017, 'Invalid price or quantity.', 1;
    END;

    -- Check duplicate ISBN, excluding the current book
    IF @ISBN IS NOT NULL AND @ISBN <> ''
       AND EXISTS
       (
           SELECT 1 FROM Books
           WHERE ISBN = @ISBN AND BookID <> @BookID
       )
    BEGIN
        THROW 50018, 'ISBN already belongs to another book.', 1;
    END;

    -- Calculate how many copies are currently issued
    DECLARE @IssuedQuantity INT;

    SELECT @IssuedQuantity = TotalQuantity - AvailableQuantity
    FROM Books
    WHERE BookID = @BookID;

    -- Do not allow total stock to become less than issued copies
    IF @TotalQuantity < @IssuedQuantity
    BEGIN
        THROW 50019, 'Quantity cannot be less than issued copies.', 1;
    END;

    -- Update book information
    UPDATE Books
    SET Title = @Title,
        ISBN = NULLIF(@ISBN, ''),
        AuthorID = @AuthorID,
        Publisher = @Publisher,
        Price = @Price,
        TotalQuantity = @TotalQuantity,
        AvailableQuantity = @TotalQuantity - @IssuedQuantity
    WHERE BookID = @BookID;

    PRINT 'Book updated successfully.';
END;







CREATE  PROCEDURE sp_DeleteBook
    @BookID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether book exists
    IF NOT EXISTS (SELECT 1 FROM Books WHERE BookID = @BookID)
    BEGIN
        THROW 50020, 'Book does not exist.', 1;
    END;

    -- Do not delete books having issue history
    IF EXISTS (SELECT 1 FROM Issues WHERE BookID = @BookID)
    BEGIN
        THROW 50021, 'Cannot delete book because issue history exists.', 1;
    END;

    -- Delete book
    DELETE FROM Books
    WHERE BookID = @BookID;

    PRINT 'Book deleted successfully.';
END;







CREATE  PROCEDURE sp_IssueBook
    @BookID INT,
    @MemberID INT,
    @UserID INT,
    @IssueDate DATE,
    @DueDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Use TRY/CATCH to handle errors
    BEGIN TRY

        -- Start transaction
        -- Both stock update and issue insertion must succeed
        BEGIN TRANSACTION;

        -- Check dates
        IF @DueDate < @IssueDate
        BEGIN
            THROW 50022, 'Due date cannot be before issue date.', 1;
        END;

        -- Check active member
        IF NOT EXISTS
        (
            SELECT 1 FROM Members
            WHERE MemberID = @MemberID AND Status = 'Active'
        )
        BEGIN
            THROW 50023, 'Member does not exist or is inactive.', 1;
        END;

        -- Check active librarian or admin
        IF NOT EXISTS
        (
            SELECT 1 FROM Users
            WHERE UserID = @UserID
              AND IsActive = 1
              AND Role IN ('Admin', 'Librarian')
        )
        BEGIN
            THROW 50024, 'Invalid library user.', 1;
        END;

        -- Check whether book exists
        IF NOT EXISTS (SELECT 1 FROM Books WHERE BookID = @BookID)
        BEGIN
            THROW 50025, 'Book does not exist.', 1;
        END;

        -- Decrease available quantity by one
        -- Only update if at least one copy is available
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity - 1
        WHERE BookID = @BookID
          AND AvailableQuantity > 0;

        -- If no row was updated, no copy was available
        IF @@ROWCOUNT = 0
        BEGIN
            THROW 50026, 'No copies are available.', 1;
        END;

        -- Insert issue record
        INSERT INTO Issues
        (
            BookID, MemberID, UserID,
            IssueDate, DueDate, Status
        )
        VALUES
        (
            @BookID, @MemberID, @UserID,
            @IssueDate, @DueDate, 'Issued'
        );

        -- Save all changes
        COMMIT TRANSACTION;

        PRINT 'Book issued successfully.';

    END TRY
    BEGIN CATCH

        -- If an error occurs, undo changes
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Display the original error
        THROW;

    END CATCH;
END;



CREATE  PROCEDURE sp_ReturnBook
    @IssueID INT,
    @ReturnDate DATE,
    @ReturnCondition VARCHAR(30),
    @FinePerDay DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        -- Start transaction
        BEGIN TRANSACTION;

        -- Variables to store issue information
        DECLARE @BookID INT;
        DECLARE @DueDate DATE;
        DECLARE @IssueDate DATE;
        DECLARE @FineAmount DECIMAL(10,2);

        -- Get the issue details
        SELECT
            @BookID = BookID,
            @DueDate = DueDate,
            @IssueDate = IssueDate
        FROM Issues
        WHERE IssueID = @IssueID
          AND Status = 'Issued'
          AND ReturnDate IS NULL;

        -- If BookID is NULL, issue was not found
        IF @BookID IS NULL
        BEGIN
            THROW 50027, 'Issue not found or book already returned.', 1;
        END;

        -- Check return date
        IF @ReturnDate < @IssueDate
        BEGIN
            THROW 50028, 'Return date cannot be before issue date.', 1;
        END;

        -- Check fine rate
        IF @FinePerDay < 0
        BEGIN
            THROW 50029, 'Fine rate cannot be negative.', 1;
        END;

        -- Check return condition
        IF @ReturnCondition IS NULL OR @ReturnCondition = ''
        BEGIN
            THROW 50030, 'Return condition is required.', 1;
        END;

        -- Calculate fine
        -- If returned late, multiply overdue days by daily fine
        IF @ReturnDate > @DueDate
        BEGIN
            SET @FineAmount =
                DATEDIFF(DAY, @DueDate, @ReturnDate) * @FinePerDay;
        END
        ELSE
        BEGIN
            SET @FineAmount = 0;
        END;

        -- Update issue record
        UPDATE Issues
        SET ReturnDate = @ReturnDate,
            ReturnCondition = @ReturnCondition,
            FineAmount = @FineAmount,
            Status = 'Returned'
        WHERE IssueID = @IssueID;

        -- Increase available quantity by one
        UPDATE Books
        SET AvailableQuantity = AvailableQuantity + 1
        WHERE BookID = @BookID;

        -- Save changes
        COMMIT TRANSACTION;

        -- Show calculated fine
        SELECT @FineAmount AS FineAmount;

    END TRY
    BEGIN CATCH

        -- Undo changes if something goes wrong
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH;
END;





CREATE  PROCEDURE sp_GetIssueRecords
    @MemberID INT = NULL,
    @Status VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Get issue information with book, member and staff names
    SELECT
        Issues.IssueID,
        Books.Title,
        Members.MemberName,
        Users.UserName,
        Issues.IssueDate,
        Issues.DueDate,
        Issues.ReturnDate,
        Issues.ReturnCondition,
        Issues.FineAmount,
        Issues.Status

    FROM Issues

    -- Connect Issues with Books
    INNER JOIN Books
        ON Issues.BookID = Books.BookID

    -- Connect Issues with Members
    INNER JOIN Members
        ON Issues.MemberID = Members.MemberID

    -- Connect Issues with Users
    INNER JOIN Users
        ON Issues.UserID = Users.UserID

    -- If MemberID is NULL, show all members
    -- If Status is NULL, show all statuses
    WHERE (@MemberID IS NULL OR Issues.MemberID = @MemberID)
      AND (@Status IS NULL OR Issues.Status = @Status)

    ORDER BY Issues.IssueID DESC;
END;




