using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace LibraryMgtSystem
{
	internal static class LoggedInUser
	{
        public static int UserID { get; set; }

		// Store the logged-in user's name.
		public static string UserName { get; set; }

		// Store the logged-in user's role.
		public static string Role { get; set; }
	}
}
