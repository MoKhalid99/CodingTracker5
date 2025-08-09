using Microsoft.VisualStudio.TestTools.UnitTesting;
using CodingTracker;
namespace CodingTracker.Tests
{
	[TestClass]
	public class InputValidatorTests
	{
		[TestMethod]
		public void IsValidDate_ValidFormat_ReturnsTrue()
		{
			string validDate = DateTime.Today.ToString("MM-dd-yyyy");
			bool result = InputValidator.IsValidDate(validDate);
			Assert.IsTrue(result, $"Expected {validDate} to be a valid date.");
		}
		[TestMethod]
		public void IsValidDate_ValidFormatWithSlash_ReturnsTrue()
		{
			string validDate = DateTime.Today.ToString("MM/dd/yyyy");
			bool result = InputValidator.IsValidDate(validDate);
			Assert.IsTrue(result, $"Expected {validDate} to be a valid date with slashes.");
		}
		[TestMethod]
		public void IsValidDate_FutureDate_ReturnsFalse()
		{
			string futureDate = DateTime.Today.AddDays(1).ToString("MM-dd-yyyy");
			bool result = InputValidator.IsValidDate(futureDate);
			Assert.IsFalse(result, $"Expected {futureDate} (future date) to be invalid.");
		}
		[TestMethod]
		public void IsValidDate_InvalidFormat_ReturnsFalse()
		{
			string invalidDate = "2099-01-01"; 			
			bool result = InputValidator.IsValidDate(invalidDate);
			Assert.IsFalse(result, $"Expected {invalidDate} (invalid format) to be invalid.");
		}
		[TestMethod]
		public void IsValidDate_EmptyString_ReturnsFalse()
		{
			string emptyDate = "";
			bool result = InputValidator.IsValidDate(emptyDate);
			Assert.IsFalse(result, "Expected empty string to be invalid.");
		}
		[TestMethod]
		public void IsValidDate_NullString_ReturnsFalse()
		{
			string nullDate = null;
			bool result = InputValidator.IsValidDate(nullDate);
			Assert.IsFalse(result, "Expected null string to be invalid.");
		}
		[TestMethod]
		public void IsValidDate_NonDateString_ReturnsFalse()
		{
			string nonDate = "not-a-date";
			bool result = InputValidator.IsValidDate(nonDate);
			Assert.IsFalse(result, $"Expected '{nonDate}' to be invalid.");
		}

		// --- Tests for IsValidTime method ---

		[TestMethod]
		public void IsValidTime_ValidFormat_ReturnsTrue()
		{
			string validTime = "14:30"; // 24-hour format
			bool result = InputValidator.IsValidTime(validTime);
			Assert.IsTrue(result, $"Expected {validTime} to be a valid time.");
		}
		[TestMethod]
		public void IsValidTime_Midnight_ReturnsTrue()
		{
			string validTime = "00:00";
			bool result = InputValidator.IsValidTime(validTime);
			Assert.IsTrue(result, $"Expected {validTime} (midnight) to be a valid time.");
		}
		[TestMethod]
		public void IsValidTime_AlmostMidnight_ReturnsTrue()
		{
			string validTime = "23:59";
			bool result = InputValidator.IsValidTime(validTime);
			Assert.IsTrue(result, $"Expected {validTime} (almost midnight) to be a valid time.");
		}

		[TestMethod]
		public void IsValidTime_InvalidHour_ReturnsFalse()
		{
			string invalidTime = "25:00"; // Hour out of range
			bool result = InputValidator.IsValidTime(invalidTime);
			Assert.IsFalse(result, $"Expected {invalidTime} (invalid hour) to be invalid.");
		}
		[TestMethod]
		public void IsValidTime_InvalidMinute_ReturnsFalse()
		{
			string invalidTime = "10:65"; 
			bool result = InputValidator.IsValidTime(invalidTime);
			Assert.IsFalse(result, $"Expected {invalidTime} (invalid minute) to be invalid.");
		}
		[TestMethod]
		public void IsValidTime_MissingColon_ReturnsFalse()
		{
			string invalidTime = "1030";
			bool result = InputValidator.IsValidTime(invalidTime);
			Assert.IsFalse(result, $"Expected {invalidTime} (missing colon) to be invalid.");
		}
		[TestMethod]
		public void IsValidTime_EmptyString_ReturnsFalse()
		{
			string emptyTime = "";
			bool result = InputValidator.IsValidTime(emptyTime);
			Assert.IsFalse(result, "Expected empty string to be invalid.");
		}
		[TestMethod]
		public void IsValidTime_NullString_ReturnsFalse()
		{
			string nullTime = null;
			bool result = InputValidator.IsValidTime(nullTime);
			Assert.IsFalse(result, "Expected null string to be invalid.");
		}
		// --- Tests for IsValidDuration method ---
		[TestMethod]
		public void IsValidDuration_PositiveNumber_ReturnsTrue()
		{
			string validDuration = "120";
			bool result = InputValidator.IsValidDuration(validDuration);
			Assert.IsTrue(result, $"Expected {validDuration} to be a valid duration.");
		}
		[TestMethod]
		public void IsValidDuration_Zero_ReturnsFalse()
		{
			string zeroDuration = "0";
			bool result = InputValidator.IsValidDuration(zeroDuration);
			Assert.IsFalse(result, "Expected 0 to be an invalid duration (must be positive).");
		}
		[TestMethod]
		public void IsValidDuration_NegativeNumber_ReturnsFalse()
		{
			string negativeDuration = "-50";
			bool result = InputValidator.IsValidDuration(negativeDuration);
			Assert.IsFalse(result, "Expected negative number to be an invalid duration.");
		}
		[TestMethod]
		public void IsValidDuration_NonNumericString_ReturnsFalse()
		{
			string nonNumericDuration = "abc";
			bool result = InputValidator.IsValidDuration(nonNumericDuration);
			Assert.IsFalse(result, "Expected non-numeric string to be invalid.");
		}
		[TestMethod]
		public void IsValidDuration_EmptyString_ReturnsFalse()
		{
			string emptyDuration = "";
			bool result = InputValidator.IsValidDuration(emptyDuration);
			Assert.IsFalse(result, "Expected empty string to be invalid.");
		}
		[TestMethod]
		public void IsValidDuration_NullString_ReturnsFalse()
		{
			string nullDuration = null;
			bool result = InputValidator.IsValidDuration(nullDuration);
			Assert.IsFalse(result, "Expected null string to be invalid.");
		}
		[TestMethod]
		public void IsValidDuration_DecimalNumber_ReturnsFalse()
		{
			string decimalDuration = "12.5";
			bool result = InputValidator.IsValidDuration(decimalDuration);
			Assert.IsFalse(result, "Expected decimal number to be invalid (must be integer).");
		}
	}
}
