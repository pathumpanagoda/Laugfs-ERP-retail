using Microsoft.AspNetCore.Identity;
using System;
using System.Security.Cryptography;
using System.Text;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Channel.Sql.Utils
{
	public class CustomPasswordHasher : IPasswordHasher<User>
	{
		// Hash password using MD5 (without user object)
		public string HashPassword(string password)
		{
			// Use MD5 to hash the password
			using (MD5 md5 = MD5.Create())
			{
				byte[] inputBytes = Encoding.UTF8.GetBytes(password);
				byte[] hashBytes = md5.ComputeHash(inputBytes);

				// Convert the byte array to a hexadecimal string
				StringBuilder sb = new StringBuilder();
				foreach (byte b in hashBytes)
				{
					sb.Append(b.ToString("x2")); // Hexadecimal representation
				}
				return sb.ToString();
			}
		}

		// Hash password using MD5 (with user object)
		public string HashPassword(User user, string password)
		{
			// User is not used here, but keeping the signature as per the interface
			return HashPassword(password); // Reuse the logic of the previous method
		}

		// Verify the password
		public PasswordVerificationResult VerifyHashedPassword(User user, string hashedPassword, string providedPassword)
		{
			// Hash the provided password and compare it with the stored hashed password
			if (hashedPassword == HashPassword(providedPassword))
			{
				return PasswordVerificationResult.Success;
			}
			else
			{
				return PasswordVerificationResult.Failed;
			}
		}
	}
}
