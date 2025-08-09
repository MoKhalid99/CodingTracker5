using System;
using System.Globalization;
namespace CodingTracker
{
	public class InputValidator
	{
		public static bool IsValidDate(string dateInput)
		{
			if (string.IsNullOrWhiteSpace(dateInput))
			{
				Console.WriteLine("Date cannot be empty.");
				return false;
			}
			string[] formats = { "MM-dd-yyyy", "MM/dd/yyyy" };
			if (DateTime.TryParseExact(dateInput, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
			{
				if (parsedDate.Date > DateTime.Today)
				{
					Console.WriteLine("Date cannot be in the future.");
					return false;
				}
				return true;
			}
			else
			{
				Console.WriteLine("Invalid date format. Please use MM-dd-yyyy or MM/dd/yyyy.");
				return false;
			}
		}

		public static bool IsValidTime(string timeInput)
		{
			if (string.IsNullOrWhiteSpace(timeInput))
			{
				Console.WriteLine("Time cannot be empty.");
				return false;
			}

			string[] formats = { "HH:mm" };
			if (DateTime.TryParseExact(timeInput, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
			{
				return true;
			}
			else
			{
				Console.WriteLine("Invalid time format. Please use HH:mm.");
				return false;
			}
		}
		public static bool IsValidDuration(string durationInput)
		{
			if (string.IsNullOrWhiteSpace(durationInput))
			{
				Console.WriteLine("Duration cannot be empty.");
				return false;
			}
			if (int.TryParse(durationInput, out int duration))
			{
				if (duration > 0)
				{
					return true;
				}
				else
				{
					Console.WriteLine("Duration must be a positive number.");
					return false;
				}
			}
			else
			{
				Console.WriteLine("Invalid duration. Please enter a number.");
				return false;
			}
		}
	}
}
