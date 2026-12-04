using System;
using Microsoft.Win32;

namespace SafeExamBrowser.UserInterface.Desktop.Utilities
{
	public static class SebPatchConfig
	{
		private const string KeyPath = @"SOFTWARE\luvmels x\SEBPatch";

		public static bool BypassQuitPassword
		{
			get => ReadInt("BypassQuitPassword") == 1;
			set => WriteInt("BypassQuitPassword", value ? 1 : 0);
		}

		public static bool ShowDevToolsItem
		{
			get => ReadInt("ShowDevToolsItem", 1) == 1;
			set => WriteInt("ShowDevToolsItem", value ? 1 : 0);
		}

		public static bool ShowChatGptItem
		{
			get => ReadInt("ShowChatGptItem", 1) == 1;
			set => WriteInt("ShowChatGptItem", value ? 1 : 0);
		}

		public static bool ShowScreenshotItem
		{
			get => ReadInt("ShowScreenshotItem", 1) == 1;
			set => WriteInt("ShowScreenshotItem", value ? 1 : 0);
		}

		public static bool ShowEditConfigsItem
		{
			get => ReadInt("ShowEditConfigsItem", 1) == 1;
			set => WriteInt("ShowEditConfigsItem", value ? 1 : 0);
		}

		public static bool ScreenshotToClipboard
		{
			get => ReadInt("ScreenshotToClipboard") == 1;
			set => WriteInt("ScreenshotToClipboard", value ? 1 : 0);
		}

		public static string TriggerWord
		{
			get
			{
				try
				{
					var v = ReadValue("TriggerWord") as string;
					return string.IsNullOrWhiteSpace(v) ? "devtools" : v.ToLowerInvariant();
				}
				catch { return "devtools"; }
			}
			set => WriteString("TriggerWord", string.IsNullOrWhiteSpace(value) ? "devtools" : value.ToLowerInvariant());
		}

		public static string ChatGptUrl
		{
			get
			{
				try
				{
					var v = ReadValue("ChatGptUrl") as string;
					return string.IsNullOrWhiteSpace(v) ? "https://chatgpt.com" : v;
				}
				catch { return "https://chatgpt.com"; }
			}
			set => WriteString("ChatGptUrl", string.IsNullOrWhiteSpace(value) ? "https://chatgpt.com" : value);
		}

		private static int ReadInt(string name, int fallback = 0)
		{
			try
			{
				var v = ReadValue(name);
				return v is int i ? i : fallback;
			}
			catch { return fallback; }
		}

		private static void WriteInt(string name, int value)
		{
			try
			{
				using (var key = Registry.CurrentUser.CreateSubKey(KeyPath))
				{
					key?.SetValue(name, value, RegistryValueKind.DWord);
				}
			}
			catch { }
		}

		private static void WriteString(string name, string value)
		{
			try
			{
				using (var key = Registry.CurrentUser.CreateSubKey(KeyPath))
				{
					key?.SetValue(name, value, RegistryValueKind.String);
				}
			}
			catch { }
		}

		private static object ReadValue(string name)
		{
			using (var userKey = Registry.CurrentUser.OpenSubKey(KeyPath))
			{
				var value = userKey?.GetValue(name);
				if (value != null)
				{
					return value;
				}
			}

			using (var machineKey = Registry.LocalMachine.OpenSubKey(KeyPath))
			{
				return machineKey?.GetValue(name);
			}
		}
	}
}
