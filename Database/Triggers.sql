CREATE OR ALTER TRIGGER trg_PreventMemberDelete
ON Members
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether the Member has borrowed any Book.
    IF EXISTS
    (
        SELECT 1
        FROM deleted d
        INNER JOIN Issues i
        ON d.MemberID = i.MemberID
    )
    BEGIN
        THROW 50001, 'Member cannot be deleted because issue history exists.', 1;
    END

    -- Delete Member if no issue history exists.
    DELETE FROM Members
    WHERE MemberID IN (SELECT MemberID FROM deleted);
END;



CREATE OR ALTER TRIGGER trg_PreventBookDelete
ON Books
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether the Book has issue history.
    IF EXISTS
    (
        SELECT 1
        FROM deleted d
        INNER JOIN Issues i
        ON d.BookID = i.BookID
    )
    BEGIN
        THROW 50002, 'Book cannot be deleted because issue history exists.', 1;
    END

    -- Delete Book if no issue history exists.
    DELETE FROM Books
    WHERE BookID IN (SELECT BookID FROM deleted);
END;
GO




CREATE OR ALTER TRIGGER trg_CheckBookQuantity
ON Books
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Count how many copies are currently issued.
    IF EXISTS
    (
        SELECT 1
        FROM inserted b
        WHERE b.TotalQuantity <
        (
            SELECT COUNT(*)
            FROM Issues i
            WHERE i.BookID = b.BookID
            AND i.Status = 'Issued'
        )
    )
    BEGIN
        THROW 50003, 'Total quantity cannot be less than issued copies.', 1;
    END
END;
GO


CREATE OR ALTER TRIGGER trg_CheckMemberStatus
ON Members
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether Member is being suspended.
    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        INNER JOIN Issues iss
        ON i.MemberID = iss.MemberID
        WHERE i.Status = 'Suspended'
        AND iss.Status = 'Issued'
    )
    BEGIN
        THROW 50004, 'Member cannot be suspended while a Book is issued.', 1;
    END
END;
GO


CREATE OR ALTER TRIGGER trg_CheckFinePayment
ON FinePayments
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check whether the Book has been returned.
    IF EXISTS
    (
        SELECT 1
        FROM inserted p
        INNER JOIN Issues i
        ON p.IssueID = i.IssueID
        WHERE i.Status <> 'Returned'
    )
    BEGIN
        THROW 50005, 'Fine can only be paid after Book return.', 1;
    END

    -- Calculate total payments for each Issue.
    IF EXISTS
    (
        SELECT 1
        FROM Issues i
        INNER JOIN
        (
            SELECT IssueID, SUM(AmountPaid) AS TotalPaid
            FROM FinePayments
            GROUP BY IssueID
        ) p
        ON i.IssueID = p.IssueID
        WHERE p.TotalPaid > i.FineAmount
    )
    BEGIN
        THROW 50006, 'Payment cannot exceed the actual fine.', 1;
    END
END;
GO

