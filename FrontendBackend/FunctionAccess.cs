
using System;
using System.Data;
using System.Globalization;

namespace LibraryMgtSystem
{
	internal class FunctionAccess
	{
		// 1. Scalar: Total book titles.
		public static int GetTotalBookTitles()
		{
			DataTable dt = DBAccess.GetData(
				"SELECT dbo.fn_GetTotalBookTitles() AS Result");

			return Convert.ToInt32(dt.Rows[0]["Result"]);
		}

		// 2. Scalar: Total available copies.
		public static int GetAvailableBooks()
		{
			DataTable dt = DBAccess.GetData(
				"SELECT dbo.fn_GetAvailableBooks() AS Result");

			return Convert.ToInt32(dt.Rows[0]["Result"]);
		}

		// 3. Scalar: Calculate fine.
		public static decimal CalculateFine(
			DateTime dueDate,
			DateTime returnDate,
			decimal finePerDay)
		{
			string query =
				"SELECT dbo.fn_CalculateFine('" +
				dueDate.ToString("yyyyMMdd") + "','" +
				returnDate.ToString("yyyyMMdd") + "'," +
				finePerDay.ToString(CultureInfo.InvariantCulture) +
				") AS Result";

			DataTable dt = DBAccess.GetData(query);

			return Convert.ToDecimal(dt.Rows[0]["Result"]);
		}

		// 4. Scalar: Total fine paid for an issue.
		public static decimal GetTotalFinePaid(int issueID)
		{
			DataTable dt = DBAccess.GetData(
				"SELECT dbo.fn_GetTotalFinePaid(" +
				issueID + ") AS Result");

			return Convert.ToDecimal(dt.Rows[0]["Result"]);
		}

		// 5. Inline TVF: Books by author.
		public static DataTable GetBooksByAuthor(int authorID)
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetBooksByAuthor(" +
				authorID + ")");
		}

		// 6. Inline TVF: Member issue history.
		public static DataTable GetMemberIssues(int memberID)
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetMemberIssues(" +
				memberID + ")");
		}

		// 7. Inline TVF: Overdue issues.
		public static DataTable GetOverdueIssues()
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetOverdueIssues(" +
				"CONVERT(DATE, GETDATE()))");
		}

		// 8. Multi-statement TVF: Member borrowing report.
		public static DataTable GetMemberBorrowingSummary()
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetMemberBorrowingSummary()");
		}

		// 9. Multi-statement TVF: Book inventory report.
		public static DataTable GetBookInventoryReport()
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetBookInventoryReport()");
		}

		// 10. Multi-statement TVF: Fine payment report.
		public static DataTable GetFinePaymentSummary()
		{
			return DBAccess.GetData(
				"SELECT * FROM dbo.fn_GetFinePaymentSummary()");
		}
	}
}
