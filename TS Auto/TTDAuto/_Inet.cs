using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TTDAuto;

public class _Inet
{
	public static byte[] RMGC(byte[] bytesToBeDecrypted, byte[] KMIS)
	{
		byte[] array = null;
		byte[] salt = new byte[8] { 1, 2, 3, 4, 5, 6, 7, 8 };
		using MemoryStream memoryStream = new MemoryStream();
		using RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.KeySize = 256;
		rijndaelManaged.BlockSize = 128;
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(KMIS, salt, 1000);
		rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes(rijndaelManaged.KeySize / 8);
		rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes(rijndaelManaged.BlockSize / 8);
		rijndaelManaged.Mode = CipherMode.CBC;
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndaelManaged.CreateDecryptor(), CryptoStreamMode.Write))
		{
			cryptoStream.Write(bytesToBeDecrypted, 0, bytesToBeDecrypted.Length);
			cryptoStream.Close();
		}
		return memoryStream.ToArray();
	}

	public static string TextParseS(string input, string TxtLengt)
	{
		byte[] bytesToBeDecrypted = Convert.FromBase64String(input);
		byte[] bytes = Encoding.UTF8.GetBytes(TxtLengt);
		bytes = SHA256.Create().ComputeHash(bytes);
		byte[] bytes2 = RMGC(bytesToBeDecrypted, bytes);
		return Encoding.UTF8.GetString(bytes2);
	}

	public static string GetSource2(string url)
	{
		string input = "1GUBrXuT7h0Oa0hcGF6O5mti/CZPdi0hXqPncXtVwko5lUYsZQY5JZtxJtCcyphDddjxA+mkIvWWqYzBcgsBwMuvgPrn6xjh+T43RDVUi5uww/ma2/9royClgVj00YgCT5s4Vs4w2TlE9uDW4JGv0TD1j/KUcsKXK8SbErHPBLroOGC/1D0DYHm3BmbZoaxgZTjiMoHIepjrNIg+BwzvZbTYjUvArKMS/QwAQO2MEVN72OrQOGerbqDRTx4e18FzXAdi0nRBQdnd/qHFh/paqI1/ODjNbzh8SqNYmWUpZuhaYgHOJ03rIhSMfq3aVun8sqcv4Gq6w2u+GzbWHbsRfpMxlAc7EKIXjqDtyH3BEYe0+uPoP9c5rgaZ1jvflvz6cLx9SodPtrr1xDRlJBz+kaNuMEr+Q20fIPuWFXoIjO9DGlIw2UNj/Y/5Q+RUgMr/9M65PGcjMLr4C33VUgeY7hdchmPQnVdT3eC03ryxjJMPTg0pDLkP1iGapKGMFX7NUMs0mvrtQBZ/V5LVUwXJdq9eafOOismEzj5YcRJT5FTxRWeQYIu4smiMGuGhBHh7oS8JrpX2cB6V2g82P/XU8FDGPrUtNZ2Z9VAwAfu6CII1CVgIAnxMSZmGJsFl0H+snrUO8Da78FTIo4zaAXT8hPTLvu+nu7HuZSyTx5Qa2l2RdMRng93UT0Bvzl6mcC+ihrlqeydj9d5uE5HmmwXX9k1OefE0yD/RZEVh8z2WCOrLRJtPRSCheMh9eU7aSb0Oaxd1eIMcPS+uJpoyAGvT4Cm6RIDD3YsG2kxqAhEdokpK9CWAe88wZDaboPAK2vAgujU3GYQqvCbvB33X38T9562W01DVo5AzVPEVjLR3xc9WNfshgpkZSEWo5v3pPBq/rMqr4UGYU5y4r7+R1TFD2+XCg1swA+9lsboGM7JyyzA46XIlGu/BpT7Gx+LiQg6+BjADrd+ZfsiK0B+25PZkBuEhkt/hKFCowMYJqb28SGav8kqTrVOqVlAP4s6Rlz4sJoXcPLpILW63tS5opz2EOJxHJ1CHAIzCsmD2GFIJPFueBsFa/qHQNnX+reRayv0EB5JH32HK+Wxtd0+DZpqRafebA1XxUTVF0Pe39sO4nDWd9tiZErKbG6ETnNRxP1NeEpA6RafgaJPGAE91HKk42WswEaX80meXtUjVA8Q3ikhva1NlnwH7pbbgBWeDLvjYUrktzAMKoiTNzTe1361VKRA7Aux+dzM9pkajmPQD7a97yOS2VpLCeo9pt4tx37EkrVt8bTq4VQEGP/kuztdUKT6RbAg9WnnSj7CJJb+7wyMupbP6lILL3OTcyuiAmOVO5glHg5wnWsuG+cmbmIvRBNgTa577PieSeGD82YwRovPc8FxG7FsLmbGftqg/kVFGicnDonQ10BTwDEHo3p1lk0aOd8ohGjMqiQuzps+afXSjljSVxmW4yi+odvvtHO0+mdDnTQZ/+68kveRM5plh+ZhBAHa3a0WDEP89vjTYFoY6CrjUzLsn309OWY6gGegrfgFz3oQG4A9nCLrksqH3O6XjPsdlDmkmujQNK4tmZnjvsmA96/qVBqkAozM7KBXQxm8aE7EpnlfPWXrhJhIcCVky3ylgu5NGqEWz4ztO7bg+mYJ8ma+dWHjQNZRcSLvnfPaXXaIB+hCUHPRZt883n7EPpEogzfH5P97iA6NIWwNNACi2AizBcjqmWE4mfbSvV/LogSfLjIY8dEyY5LZ7rgurZ4JJPokcI7A7pn895LxGbfkN6K3ZZtXDM+EFEzaBYKZQdhwC4WKJdngnf5dWNMl2fitcBU1u0YICVTO7+/gOytS2EEXxO4QhYrTHYrIauftgluwkJ+gA1EJB/bWht7AQqbD68i1ACC1ZMZiWI6WK+D4ZsPbQGSjbxkBg0QCB1t7534MfzzNyZMAM7avcq4of7T0FdJ+nElT3vUF4F388zj9DrKTCnOEWa7/kcgPa7fp70hjKfhBKdFheAK1xVXknIoxa/Xz9VYKfbR5V84/wSixY42BU+8DZMA9chmFppLNZ3dkNsf7Udg34oGk0qA330ULqN1X1hCX6RpbTAA31CpYaK1FjnfkujseFwn17UctRLUWkGug/+dL5CbN+L7AruTxUQQ1nINFhisanZq0ih3nVQOnOTUddsazaj9ZPLymuXrCgZxsGBF4MHpg69ucw16ey0diNHVxopyI0RWkz/T9RYJhmHLvupCnslT7aTmMKi0943x3/fExQ4M5pZOkEUvHZtTUozIvJZJSrpUlt7lRdUM3tOeXZxbw+Nt/Xv3VZjn8X/nC82hweMYuVZ2zt5S3ZWApqaxWasqX6JS2sFWxiicxAsKhjhzMSXO9VAcROx6zRRFlsozaQwOZnt+gIdiOtL9Tu7No0wicwHMs7Nq4zF0tCYzToaiJFQjVFzkMdwKqHNOQciBprOfob6cDh8vqbLqwJZQ2Essms0VypWPz+5wNdEHs5Jw0q7hR+J77m6XVCbEk+wkCYZJ3mEslE7xqUfq1S3NraCuBe70sIk7ye9iwZGwpW7s73eEM7oCAh3JpwAPZP/uz2uGLFIQ0DspYWslUjmnsL5IWrjgDDdgxlGaOSC/MXZMZEZ8asG/CfiFxCg02a4KxO78Ep8Xvy2/GPAMdMvn6uwC9Mg1pz5P9b8GxAKDXe4bHWOqaYd8eEbVWvndcoCexsSzNHwy8v73rAelTJLZFADbluTmPQ7wrdO9atEfNBMeRcBXuBP2iMaesCeWAgEIn6dPC8l8yv4cVo4oUgGTg7e1LhAODxEEV4+lOxJ6L0PaDrYkSbn2Z9Ohi+y3G7edUwQvjzxHdflD91Lf8gcBQr+oS2TQ5Jqhzot3pyqQumjBXR2WdhO14ZYXB+S2OEKdnnzaXT1PkGOxJRwEfJUJ4lSEdpIA0bSVr/Ok//JzWqw1suezkjX97cRXXGcl0Ez8+Axb3mkQ==";
		string input2 = "1GUBrXuT7h0Oa0hcGF6O5rKdslLGUwTjJkypei+M9pn2QHyW0eQwFd2eBYesrUWF7FuJ/WTN/tGVJ9vxXHV8SNUtPiXW1b0Hv0PmQTL3bUMucZEN2MqEtGYjHvHvIztE7reN8lBa6nrLZXYXU6KL7zoc1qyP1js+5viMDfy7YbdkqxNOFmRoF/HHLz6ijN/9iUJ2ad/I9xqMbJBdvurCjKha1unvDizA2/wxUX9ZHVNqYx9tMyyLUCHAcPuKmE/dKZq+nVLlyL3Paqnfjnkhm3k6Rk/g/sjFhDmydsUxzjKpQONEd4ZTIWO+BHFPPjgn3qPuwP5S//EdFWxNZBtlKKvfweFPZUgEScSoq5Lk+6esxeTR9RFTrCgFhJIJ0yqEVnwq+hCcrQhsjJm5u2EYU0hNVsKihTDA5vcTgQXLAPV3KjvhSh4Cuw5tYaq3QC+Gt2Ait9ZWmVhmlWonVZr/rIZHLw9i180ZVJ4wxFfmti380Q9Teg0yl510QKErTNk1";
		if (url == "map")
		{
			return TextParseS(input, "LêVănĐiệp");
		}
		return TextParseS(input2, "LêVănĐiệp");
	}
}
