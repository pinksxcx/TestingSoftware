using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace patch_seb
{
	public class EditConfigsForm : Form
	{
		private const string KeyPath = @"SOFTWARE\luvmels x\SEBPatch";

		private CheckBox devToolsCheck;
		private CheckBox chatGptCheck;
		private CheckBox screenshotCheck;
		private CheckBox editConfigsCheck;
		private CheckBox clipboardCheck;
		private CheckBox quitPasswordCheck;
		private TextBox triggerBox;
		private TextBox urlBox;

		public EditConfigsForm()
		{
			Text = "SEB Patch - Edit Configs";
			Width = 480;
			Height = 470;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			StartPosition = FormStartPosition.CenterScreen;
			MaximizeBox = false;
			MinimizeBox = false;

			var y = 15;
			devToolsCheck    = AddCheck("Show 'Open DevTools' menu item",     ref y, ReadInt("ShowDevToolsItem", 1) == 1);
			chatGptCheck     = AddCheck("Show 'Open ChatGPT' menu item",      ref y, ReadInt("ShowChatGptItem", 1) == 1);
			screenshotCheck  = AddCheck("Show 'Take Screenshot' menu item",   ref y, ReadInt("ShowScreenshotItem", 1) == 1);
			editConfigsCheck = AddCheck("Show 'Edit Configs' menu item (always enabled)", ref y, true);
			editConfigsCheck.Enabled = false;
			clipboardCheck   = AddCheck("Also copy screenshots to clipboard", ref y, ReadInt("ScreenshotToClipboard") == 1);
			quitPasswordCheck = AddCheck("Bypass quit password (quit without authentication)", ref y, ReadInt("BypassQuitPassword", 1) == 1);

			y += 10;
			Controls.Add(new Label { Text = "Trigger word (type in browser to show/hide):", Left = 15, Top = y, Width = 440 });
			y += 22;
			triggerBox = new TextBox { Left = 15, Top = y, Width = 440, Text = ReadString("TriggerWord", "devtools") };
			Controls.Add(triggerBox);

			y += 35;
			Controls.Add(new Label { Text = "ChatGPT URL:", Left = 15, Top = y, Width = 440 });
			y += 22;
			urlBox = new TextBox { Left = 15, Top = y, Width = 440, Text = ReadString("ChatGptUrl", "https://chatgpt.com") };
			Controls.Add(urlBox);

			y += 40;
			var resetBtn = new Button { Text = "Reset defaults", Left = 15,  Top = y, Width = 130 };
			var saveBtn  = new Button { Text = "Save",           Left = 250, Top = y, Width = 100 };
			var closeBtn = new Button { Text = "Close",          Left = 355, Top = y, Width = 100 };
			resetBtn.Click += (s, e) => ResetDefaults();
			saveBtn.Click  += (s, e) =>
			{
				if (Save())
				{
					DialogResult = DialogResult.OK;
					Close();
				}
			};
			closeBtn.Click += (s, e) => Close();
			Controls.Add(resetBtn);
			Controls.Add(saveBtn);
			Controls.Add(closeBtn);
		}

		private CheckBox AddCheck(string text, ref int y, bool val)
		{
			var cb = new CheckBox { Text = text, Left = 15, Top = y, Width = 440, Checked = val };
			Controls.Add(cb);
			y += 25;
			return cb;
		}

		private void ResetDefaults()
		{
			devToolsCheck.Checked = true;
			chatGptCheck.Checked = true;
			screenshotCheck.Checked = true;
			editConfigsCheck.Checked = true;
			clipboardCheck.Checked = false;
			quitPasswordCheck.Checked = true;
			triggerBox.Text = "devtools";
			urlBox.Text = "https://chatgpt.com";
		}

		private bool Save()
		{
			try
			{
				WriteInt("ShowDevToolsItem", devToolsCheck.Checked ? 1 : 0);
				WriteInt("ShowChatGptItem", chatGptCheck.Checked ? 1 : 0);
				WriteInt("ShowScreenshotItem", screenshotCheck.Checked ? 1 : 0);
				WriteInt("ShowEditConfigsItem", 1);
				WriteInt("ScreenshotToClipboard", clipboardCheck.Checked ? 1 : 0);
				WriteInt("BypassQuitPassword", quitPasswordCheck.Checked ? 1 : 0);

				var t = (triggerBox.Text ?? "").Trim().ToLowerInvariant();
				if (t.Length == 0 || !System.Text.RegularExpressions.Regex.IsMatch(t, "^[a-z]+$"))
				{
					t = "devtools";
					triggerBox.Text = t;
				}
				WriteString("TriggerWord", t);

				var u = (urlBox.Text ?? "").Trim();
				if (u.Length == 0) u = "https://chatgpt.com";
				WriteString("ChatGptUrl", u);
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("The settings could not be saved:\n\n" + ex.Message,
					"SEB Patch - Edit Configs", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
		}

		private static int ReadInt(string name, int fallback = 0)
		{
			try
			{
				using (var root = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
				using (var k = root.OpenSubKey(KeyPath))
				{
					if (k?.GetValue(name) is int userValue)
						return userValue;
				}

				using (var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				using (var k = root.OpenSubKey(KeyPath))
					return k?.GetValue(name) is int machineValue ? machineValue : fallback;
			}
			catch { return fallback; }
		}

		private static string ReadString(string name, string fallback)
		{
			try
			{
				using (var root = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
				using (var k = root.OpenSubKey(KeyPath))
					return k?.GetValue(name) as string ?? fallback;
			}
			catch { return fallback; }
		}

		private static void WriteInt(string name, int v)
		{
			using (var root = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
			using (var k = root.CreateSubKey(KeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree))
				k.SetValue(name, v, RegistryValueKind.DWord);
		}

		private static void WriteString(string name, string v)
		{
			using (var root = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
			using (var k = root.CreateSubKey(KeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree))
				k.SetValue(name, v, RegistryValueKind.String);
		}

		internal static void CopyCurrentSettingsTo(RegistryKey destination)
		{
			destination.SetValue("ShowDevToolsItem", ReadInt("ShowDevToolsItem", 1), RegistryValueKind.DWord);
			destination.SetValue("ShowChatGptItem", ReadInt("ShowChatGptItem", 1), RegistryValueKind.DWord);
			destination.SetValue("ShowScreenshotItem", ReadInt("ShowScreenshotItem", 1), RegistryValueKind.DWord);
			destination.SetValue("ShowEditConfigsItem", ReadInt("ShowEditConfigsItem", 1), RegistryValueKind.DWord);
			destination.SetValue("ScreenshotToClipboard", ReadInt("ScreenshotToClipboard"), RegistryValueKind.DWord);
			destination.SetValue("BypassQuitPassword", ReadInt("BypassQuitPassword", 1), RegistryValueKind.DWord);
			destination.SetValue("TriggerWord", ReadString("TriggerWord", "devtools"), RegistryValueKind.String);
			destination.SetValue("ChatGptUrl", ReadString("ChatGptUrl", "https://chatgpt.com"), RegistryValueKind.String);
		}
	}
}
