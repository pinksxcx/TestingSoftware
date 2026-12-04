using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace patch_seb
{
	internal static class BrandingPatcher
	{
		private static readonly string[] TargetFiles =
		{
			"SafeExamBrowser.exe",
			"SafeExamBrowser.Client.exe",
			"SafeExamBrowser.Configuration.dll",
			"SafeExamBrowser.Monitoring.dll",
			"SafeExamBrowser.UserInterface.Desktop.dll",
			"SafeExamBrowser.UserInterface.Mobile.dll"
		};

		private static readonly Replacement[] Replacements =
		{
			new Replacement("Vichingo455", "luvmels x"),
			new Replacement("Software\\Vichingo455\\SEBPatch", "Software\\luvmels x\\SEBPatch"),
			new Replacement("Safe Exam Browser Patch by Vichingo455", "Safe Exam Browser Patch by luvmels x")
		};

		public static void PatchDeployedFiles(string basePath)
		{
			if (string.IsNullOrWhiteSpace(basePath))
			{
				return;
			}

			foreach (var fileName in TargetFiles)
			{
				var fullPath = Path.Combine(basePath, fileName);

				if (!File.Exists(fullPath))
				{
					continue;
				}

				PatchFile(fullPath);
			}
		}

		private static void PatchFile(string fullPath)
		{
			var bytes = File.ReadAllBytes(fullPath);
			var modified = false;

			foreach (var replacement in Replacements)
			{
				modified |= ReplaceAsciiInPlace(bytes, replacement.OldValue, replacement.NewValue);
				modified |= ReplaceUtf16LeInPlace(bytes, replacement.OldValue, replacement.NewValue);
			}

			if (modified)
			{
				File.WriteAllBytes(fullPath, bytes);
			}
		}

		private static bool ReplaceAsciiInPlace(byte[] haystack, string oldText, string newText)
		{
			var oldBytes = Encoding.ASCII.GetBytes(oldText);
			var newBytes = BuildPaddedBytes(newText, oldBytes.Length, Encoding.ASCII);

			return ReplaceAllInPlace(haystack, oldBytes, newBytes);
		}

		private static bool ReplaceUtf16LeInPlace(byte[] haystack, string oldText, string newText)
		{
			var oldBytes = Encoding.Unicode.GetBytes(oldText);
			var newBytes = BuildPaddedBytes(newText, oldBytes.Length, Encoding.Unicode);

			return ReplaceAllInPlace(haystack, oldBytes, newBytes);
		}

		private static byte[] BuildPaddedBytes(string value, int targetLength, Encoding encoding)
		{
			var decodedLength = encoding.GetByteCount(value);
			if (decodedLength > targetLength)
			{
				throw new InvalidOperationException($"Replacement '{value}' is longer than target byte length {targetLength}.");
			}

			if (decodedLength == targetLength)
			{
				return encoding.GetBytes(value);
			}

			var unit = encoding == Encoding.Unicode ? 2 : 1;
			var diff = targetLength - decodedLength;
			if (diff % unit != 0)
			{
				throw new InvalidOperationException("Replacement padding is not aligned to encoding unit size.");
			}

			var padded = value + new string(' ', diff / unit);
			return encoding.GetBytes(padded);
		}

		private static bool ReplaceAllInPlace(byte[] haystack, byte[] needle, byte[] replacement)
		{
			if (needle.Length == 0 || needle.Length != replacement.Length || haystack.Length < needle.Length)
			{
				return false;
			}

			var modified = false;
			var index = 0;

			while (index <= haystack.Length - needle.Length)
			{
				if (!MatchesAt(haystack, needle, index))
				{
					index++;
					continue;
				}

				Buffer.BlockCopy(replacement, 0, haystack, index, replacement.Length);
				modified = true;
				index += needle.Length;
			}

			return modified;
		}

		private static bool MatchesAt(IReadOnlyList<byte> haystack, IReadOnlyList<byte> needle, int start)
		{
			return !needle.Where((t, i) => haystack[start + i] != t).Any();
		}

		private sealed class Replacement
		{
			public string OldValue { get; private set; }
			public string NewValue { get; private set; }

			public Replacement(string oldValue, string newValue)
			{
				OldValue = oldValue;
				NewValue = newValue;
			}
		}
	}
}
