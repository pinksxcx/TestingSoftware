using System;
using System.Windows;
using System.Windows.Controls;
using SafeExamBrowser.UserInterface.Desktop.Utilities;

namespace SafeExamBrowser.UserInterface.Desktop.Windows
{
	internal class EditConfigsWindow : Window
	{
		private readonly CheckBox devToolsCheck;
		private readonly CheckBox chatGptCheck;
		private readonly CheckBox screenshotCheck;
		private readonly CheckBox editConfigsCheck;
		private readonly CheckBox clipboardCheck;
		private readonly CheckBox quitPasswordCheck;
		private readonly TextBox triggerBox;
		private readonly TextBox urlBox;

		public EditConfigsWindow()
		{
			Title = "SEB Patch - Edit Configs";
			Width = 460;
			Height = 470;
			WindowStartupLocation = WindowStartupLocation.CenterOwner;
			ResizeMode = ResizeMode.NoResize;
			ShowInTaskbar = false;

			var panel = new StackPanel { Margin = new Thickness(15) };

			devToolsCheck   = AddCheck(panel, "Show 'Open DevTools' menu item", SebPatchConfig.ShowDevToolsItem);
			chatGptCheck    = AddCheck(panel, "Show 'Open ChatGPT' menu item",  SebPatchConfig.ShowChatGptItem);
			screenshotCheck = AddCheck(panel, "Show 'Take Screenshot' menu item", SebPatchConfig.ShowScreenshotItem);
			editConfigsCheck= AddCheck(panel, "Show 'Edit Configs' menu item (always enabled)", true);
			editConfigsCheck.IsEnabled = false;
			clipboardCheck  = AddCheck(panel, "Also copy screenshots to clipboard", SebPatchConfig.ScreenshotToClipboard);
			quitPasswordCheck = AddCheck(panel, "Bypass quit password (quit without authentication)", SebPatchConfig.BypassQuitPassword);

			panel.Children.Add(new TextBlock { Text = "Trigger word (type this in the browser to show/hide items):", Margin = new Thickness(0, 12, 0, 2) });
			triggerBox = new TextBox { Text = SebPatchConfig.TriggerWord, Padding = new Thickness(5, 3, 5, 3) };
			panel.Children.Add(triggerBox);

			panel.Children.Add(new TextBlock { Text = "ChatGPT URL:", Margin = new Thickness(0, 12, 0, 2) });
			urlBox = new TextBox { Text = SebPatchConfig.ChatGptUrl, Padding = new Thickness(5, 3, 5, 3) };
			panel.Children.Add(urlBox);

			var buttonRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
			var resetBtn = new Button { Content = "Reset defaults", Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 0, 8, 0) };
			var saveBtn  = new Button { Content = "Save",            Padding = new Thickness(20, 5, 20, 5), Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
			var closeBtn = new Button { Content = "Close",           Padding = new Thickness(20, 5, 20, 5), IsCancel = true };

			resetBtn.Click += (o, e) => ResetDefaults();
			saveBtn.Click  += (o, e) => { Save(); DialogResult = true; Close(); };
			closeBtn.Click += (o, e) => { DialogResult = false; Close(); };

			buttonRow.Children.Add(resetBtn);
			buttonRow.Children.Add(saveBtn);
			buttonRow.Children.Add(closeBtn);
			panel.Children.Add(buttonRow);

			Content = panel;
		}

		private CheckBox AddCheck(Panel parent, string label, bool value)
		{
			var cb = new CheckBox { Content = label, IsChecked = value, Margin = new Thickness(0, 4, 0, 4) };
			parent.Children.Add(cb);
			return cb;
		}

		private void ResetDefaults()
		{
			devToolsCheck.IsChecked = true;
			chatGptCheck.IsChecked = true;
			screenshotCheck.IsChecked = true;
			editConfigsCheck.IsChecked = true;
			clipboardCheck.IsChecked = false;
			quitPasswordCheck.IsChecked = true;
			triggerBox.Text = "devtools";
			urlBox.Text = "https://chatgpt.com";
		}

		private void Save()
		{
			SebPatchConfig.ShowDevToolsItem = devToolsCheck.IsChecked == true;
			SebPatchConfig.ShowChatGptItem = chatGptCheck.IsChecked == true;
			SebPatchConfig.ShowScreenshotItem = screenshotCheck.IsChecked == true;
			SebPatchConfig.ShowEditConfigsItem = true;
			SebPatchConfig.ScreenshotToClipboard = clipboardCheck.IsChecked == true;
			SebPatchConfig.BypassQuitPassword = quitPasswordCheck.IsChecked == true;

			var trigger = triggerBox.Text?.Trim().ToLowerInvariant() ?? "";
			if (string.IsNullOrEmpty(trigger) || !IsAllLetters(trigger))
			{
				trigger = "devtools";
				triggerBox.Text = trigger;
			}
			SebPatchConfig.TriggerWord = trigger;
			SebPatchConfig.ChatGptUrl = urlBox.Text?.Trim() ?? "https://chatgpt.com";
		}

		private static bool IsAllLetters(string s)
		{
			foreach (var c in s)
			{
				if (c < 'a' || c > 'z') return false;
			}
			return true;
		}
	}
}
