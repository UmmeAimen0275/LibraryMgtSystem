using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryMgtSystem
{
	internal class PasswordHelper
	{
		private const int Iterations = 100000;

		// Create a secure password hash for registration.
		public static string HashPassword(string password)
		{
			// Generate a random salt.
			byte[] salt = new byte[16];

			using (RNGCryptoServiceProvider random =
				new RNGCryptoServiceProvider())
			{
				random.GetBytes(salt);
			}

			// Convert password into a secure hash.
			using (Rfc2898DeriveBytes pbkdf2 =
				new Rfc2898DeriveBytes(password, salt, Iterations))
			{
				byte[] hash = pbkdf2.GetBytes(32);

				// Store algorithm, iterations, salt and hash together.
				return "PBKDF2$" + Iterations + "$"
					+ Convert.ToBase64String(salt) + "$"
					+ Convert.ToBase64String(hash);
			}
		}

		// Check the entered password against the saved hash.
		public static bool VerifyPassword(
			string enteredPassword, string savedPasswordHash)
		{
			try
			{
				string[] parts = savedPasswordHash.Split('$');

				// Check the saved hash format.
				if (parts.Length != 4 || parts[0] != "PBKDF2")
					return false;

				int iterations = Convert.ToInt32(parts[1]);
				byte[] salt = Convert.FromBase64String(parts[2]);
				byte[] savedHash = Convert.FromBase64String(parts[3]);

				// Hash the entered password using the same salt.
				using (Rfc2898DeriveBytes pbkdf2 =
					new Rfc2898DeriveBytes(
						enteredPassword, salt, iterations))
				{
					byte[] enteredHash = pbkdf2.GetBytes(savedHash.Length);

					// Compare both hashes.
					int difference = 0;

					for (int i = 0; i < savedHash.Length; i++)
					{
						difference |= savedHash[i] ^ enteredHash[i];
					}

					return difference == 0;
				}
			}
			catch
			{
				// Invalid or damaged hash.
				return false;
			}
		}
	}
}
