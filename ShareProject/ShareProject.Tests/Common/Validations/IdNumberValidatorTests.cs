using System.Globalization;
using ShareProject.Common;

namespace ShareProject.Tests.Common.Validations
{
	public class IdNumberValidatorTests : IDisposable
	{
		private readonly CultureInfo _originalCulture;

		public IdNumberValidatorTests()
		{
			// テスト実行環境のカルチャによる判定結果の差異を防止する。
			_originalCulture = CultureInfo.CurrentCulture;
			CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		}

		public void Dispose()
		{
			// 各テストの終了時に実行前のカルチャを復元する。
			CultureInfo.CurrentCulture = _originalCulture;
		}

		// 共通入力検証

		// UT-SP-IDNUM-001
		[Fact]
		public void IsValid_NullNumber_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = null;

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-002
		[Fact]
		public void IsValid_EmptyNumber_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-003
		[Fact]
		public void IsValid_WhitespaceNumber_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = " \t\r\n";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-004
		[Fact]
		public void IsValid_UndefinedIdType_ReturnsFalse()
		{
			// Arrange
			IDType idType = (IDType)999;
			string? idNumber = "AB1234";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// 身分証番号

		// UT-SP-IDNUM-005
		[Fact]
		public void IsValid_ValidIdCardWithDigit_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000199001010018";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-006
		[Fact]
		public void IsValid_ValidIdCardWithUppercaseX_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "00000019900101019X";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-007
		[Fact]
		public void IsValid_ValidIdCardWithLowercaseX_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "00000019900101019x";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-008
		[Fact]
		public void IsValid_IdCardWithValidLeapDay_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000200002290010";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-009
		[Fact]
		public void IsValid_IdCardWith17Characters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "00000019900101001";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-010
		[Fact]
		public void IsValid_IdCardWith19Characters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "0000001990010100188";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-011
		[Fact]
		public void IsValid_IdCardWithLetterInFirst17_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "A00000199001010018";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-012
		[Fact]
		public void IsValid_IdCardWithInvalidCheckCharacter_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "00000019900101001A";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-013
		[Fact]
		public void IsValid_IdCardWithInvalidLeapDay_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000200102290018";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-014
		[Fact]
		public void IsValid_IdCardWithInvalidMonth_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000200013010010";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-015
		[Fact]
		public void IsValid_IdCardWithInvalidDay_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000200004310011";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-016
		[Fact]
		public void IsValid_IdCardWithWrongChecksum_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000199001010019";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// 旅券番号

		// UT-SP-IDNUM-017
		[Fact]
		public void IsValid_PassportWith6Characters_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB1234";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-018
		[Fact]
		public void IsValid_PassportWith7Characters_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB12345";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-019
		[Fact]
		public void IsValid_PassportWith9Characters_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB1234567";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-020
		[Fact]
		public void IsValid_PassportWith5Characters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB123";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-021
		[Fact]
		public void IsValid_PassportWith10Characters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB12345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-022
		[Fact]
		public void IsValid_PassportWithLowercase_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "ab1234";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-023
		[Fact]
		public void IsValid_PassportWithSymbol_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB-123";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-024
		[Fact]
		public void IsValid_PassportWithSpace_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB 123";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-025
		[Fact]
		public void IsValid_NumericPassport_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "123456";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-026
		[Fact]
		public void IsValid_AlphabeticPassport_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "ABCDEF";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// 居留証番号

		// UT-SP-IDNUM-027
		[Fact]
		public void IsValid_ValidResidenceCard_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB12345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-028
		[Fact]
		public void IsValid_ResidenceCardWith1Letter_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "A12345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-029
		[Fact]
		public void IsValid_ResidenceCardWith3Letters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "ABC12345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-030
		[Fact]
		public void IsValid_ResidenceCardWith7Digits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB1234567";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-031
		[Fact]
		public void IsValid_ResidenceCardWith9Digits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB123456789";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-032
		[Fact]
		public void IsValid_ResidenceCardWithLowercase_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "ab12345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-033
		[Fact]
		public void IsValid_ResidenceCardWithLetterInDigits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB1234567C";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-034
		[Fact]
		public void IsValid_ResidenceCardWithDigitInLetters_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "A112345678";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// 運転免許証番号

		// UT-SP-IDNUM-035
		[Fact]
		public void IsValid_ValidDriverLicense_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "123456789012";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-036
		[Fact]
		public void IsValid_DriverLicenseWithLeadingZero_ReturnsTrue()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "012345678901";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.True(result);
		}

		// UT-SP-IDNUM-037
		[Fact]
		public void IsValid_DriverLicenseWith11Digits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "12345678901";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-038
		[Fact]
		public void IsValid_DriverLicenseWith13Digits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "1234567890123";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-039
		[Fact]
		public void IsValid_DriverLicenseWithLetter_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "12345678901A";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-040
		[Fact]
		public void IsValid_DriverLicenseWithSpace_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "12345678901 ";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-041
		[Fact]
		public void IsValid_IdCardWithTrailingNewline_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "000000199001010018\n";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-042
		[Fact]
		public void IsValid_PassportWithTrailingNewline_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.Passport;
			string? idNumber = "AB1234\n";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-043
		[Fact]
		public void IsValid_ResidenceCardWithTrailingNewline_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB12345678\n";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-044
		[Fact]
		public void IsValid_DriverLicenseWithTrailingNewline_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "123456789012\n";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-045
		[Fact]
		public void IsValid_ResidenceCardWithFullwidthDigits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.ResidenceCard;
			string? idNumber = "AB１２３４５６７８";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-046
		[Fact]
		public void IsValid_DriverLicenseWithFullwidthDigits_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.DriverLicense;
			string? idNumber = "１２３４５６７８９０１２";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-047
		[Fact]
		public void IsValid_IdCardWithFullwidthDigit_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "０00000199001010018";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}

		// UT-SP-IDNUM-048
		[Fact]
		public void IsValid_IdCardWithFullwidthDigitAndMatchingChecksum_ReturnsFalse()
		{
			// Arrange
			IDType idType = IDType.IDCard;
			string? idNumber = "０00000199001010013";

			// Act
			bool result = IdNumberValidator.IsValid(idType, idNumber);

			// Assert
			Assert.False(result);
		}
	}
}
