using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ServerProject.Common
{
	public static class Totp
	{
		/// <summary>
		/// Base32 アルファベット
		/// </summary>
		private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

		/// <summary>
		/// TOTP URI を構築する
		/// </summary>
		/// <param name="issuer">発行者名</param>
		/// <param name="accountName">アカウント名</param>
		/// <param name="base64Secret">Base64 エンコードされたシークレット</param>
		/// <param name="digits">桁数（6 または 8、デフォルト: 6）</param>
		/// <param name="period">有効期間（正の秒数、デフォルト: 30 秒）</param>
		/// <param name="algorithm">アルゴリズム（SHA1 のみ対応（デフォルト: SHA1、大文字・小文字を区別しない））</param>
		/// <returns>TOTP URI</returns>
		/// <exception cref="ArgumentException">必須引数が未指定、または未対応のアルゴリズムの場合</exception>
		/// <exception cref="ArgumentOutOfRangeException">桁数または有効期間が無効な場合</exception>
		/// <exception cref="FormatException">シークレットが正しい Base64 形式でない場合</exception>
		public static string BuildTotpUri(
			string issuer,
			string accountName,
			string base64Secret,
			int digits = 6,
			int period = 30,
			string algorithm = "SHA1")
		{
			if (string.IsNullOrWhiteSpace(issuer)) throw new ArgumentException("issuer is required", nameof(issuer));
			if (string.IsNullOrWhiteSpace(accountName)) throw new ArgumentException("accountName is required", nameof(accountName));
			if (string.IsNullOrWhiteSpace(base64Secret)) throw new ArgumentException("base64Secret is required", nameof(base64Secret));

			ValidateDigits(digits);
			if (period <= 0)
				throw new ArgumentOutOfRangeException(nameof(period), period, "period must be greater than zero");

			// 検証処理と URI で宣言するアルゴリズムを一致させる。
			if (!string.Equals(algorithm, "SHA1", StringComparison.OrdinalIgnoreCase))
				throw new ArgumentException("Only SHA1 is supported", nameof(algorithm));

			// Base64(secret string) -> bytes -> Base32(for otpauth secret)
			var secretBytes = Convert.FromBase64String(base64Secret);
			var base32Secret = Base32Encode(secretBytes);

			var label = $"{issuer}:{accountName}";
			var labelEncoded = Uri.EscapeDataString(label);
			var issuerEncoded = Uri.EscapeDataString(issuer);

			// Base32Encode はパディングなしの文字列を返す。
			return $"otpauth://totp/{labelEncoded}" +
				   $"?secret={base32Secret}" +
				   $"&issuer={issuerEncoded}" +
				   "&algorithm=SHA1" +
				   $"&digits={digits.ToString(CultureInfo.InvariantCulture)}" +
				   $"&period={period.ToString(CultureInfo.InvariantCulture)}";
		}

		/// <summary>
		/// Base32 エンコードを実行する
		/// </summary>
		/// <param name="data">エンコードする空でないバイト配列（呼出し元で検証済み）</param>
		/// <returns>Base32 エンコードされた文字列</returns>
		private static string Base32Encode(byte[] data)
		{
			// 呼出し元の BuildTotpUri では、空白のシークレットを拒否し、
			// Base64 のデコードに成功した空でない配列だけを渡す。
			var result = new StringBuilder((data.Length + 4) / 5 * 8);

			int buffer = data[0];
			int next = 1;
			int bitsLeft = 8;

			while (bitsLeft > 0 || next < data.Length)
			{
				if (bitsLeft < 5)
				{
					if (next < data.Length)
					{
						buffer <<= 8;
						buffer |= data[next++] & 0xff;
						bitsLeft += 8;
					}
					else
					{
						int pad = 5 - bitsLeft;
						buffer <<= pad;
						bitsLeft += pad;
					}
				}

				int index = (buffer >> (bitsLeft - 5)) & 0x1f;
				bitsLeft -= 5;
				result.Append(Base32Alphabet[index]);
			}

			return result.ToString();
		}

		/// <summary>
		/// 指定された Base64 シークレットから TOTP コードを検証する
		/// </summary>
		/// <param name="base64Secret">Base64 エンコードされたシークレット</param>
		/// <param name="code">検証する TOTP コード（ASCII 数字のみ）</param>
		/// <param name="now">現在の日時</param>
		/// <param name="periodSeconds">TOTP の有効期間（正の秒数、デフォルト: 30 秒）</param>
		/// <param name="digits">TOTP コードの桁数（6 または 8、デフォルト: 6）</param>
		/// <param name="allowedDriftSteps">許容される時間ドリフトのステップ数（0 以上、デフォルト: 1）</param>
		/// <returns>TOTP コードが有効である場合は true、そうでない場合は false</returns>
		/// <exception cref="ArgumentOutOfRangeException">桁数、有効期間または許容ドリフトが無効な場合</exception>
		/// <exception cref="FormatException">シークレットのデコード時に Base64 形式が無効な場合</exception>
		public static bool VerifyCodeFromBase64Secret(
			string base64Secret,
			string code,
			DateTime now,
			int periodSeconds = 30,
			int digits = 6,
			int allowedDriftSteps = 1)
		{
			ValidateDigits(digits);
			if (periodSeconds <= 0)
				throw new ArgumentOutOfRangeException(nameof(periodSeconds), periodSeconds, "periodSeconds must be greater than zero");
			if (allowedDriftSteps < 0)
				throw new ArgumentOutOfRangeException(nameof(allowedDriftSteps), allowedDriftSteps, "allowedDriftSteps must be non-negative");

			if (string.IsNullOrWhiteSpace(base64Secret)) return false;
			if (string.IsNullOrWhiteSpace(code)) return false;
			if (code.Length != digits) return false;

			// 任意の文字を除去せず、指定桁数の ASCII 数字のみを受け付ける。
			foreach (char digit in code)
			{
				if (digit < '0' || digit > '9') return false;
			}

			var key = Convert.FromBase64String(base64Secret);

			long unixSeconds = new DateTimeOffset(now).ToUnixTimeSeconds();
			long timestep = unixSeconds / periodSeconds;

			for (long i = -(long)allowedDriftSteps; i <= allowedDriftSteps; i++)
			{
				var expected = ComputeTotp(key, timestep + i, digits);
				if (expected == code) return true;
			}

			return false;
		}

		/// <summary>
		/// TOTP URI と検証処理で対応する桁数を確認する
		/// </summary>
		private static void ValidateDigits(int digits)
		{
			if (digits != 6 && digits != 8)
				throw new ArgumentOutOfRangeException(nameof(digits), digits, "digits must be 6 or 8");
		}

		/// <summary>
		/// TOTP コードを計算する
		/// </summary>
		/// <param name="key"> シークレットキーのバイト配列</param>
		/// <param name="timestep">タイムステップ</param>
		/// <param name="digits">TOTP コードの桁数</param>
		/// <returns>計算された TOTP コード</returns>
		private static string ComputeTotp(byte[] key, long timestep, int digits)
		{
			Span<byte> counter = stackalloc byte[8];
			long v = timestep;
			for (int i = 7; i >= 0; i--)
			{
				counter[i] = (byte)(v & 0xff);
				v >>= 8;
			}

			using var hmac = new HMACSHA1(key);
			var hash = hmac.ComputeHash(counter.ToArray());

			int offset = hash[^1] & 0x0f;
			int binary =
				((hash[offset] & 0x7f) << 24) |
				((hash[offset + 1] & 0xff) << 16) |
				((hash[offset + 2] & 0xff) << 8) |
				(hash[offset + 3] & 0xff);

			int otp = binary % (int)Math.Pow(10, digits);
			return otp.ToString(new string('0', digits), CultureInfo.InvariantCulture);
		}
	}
}