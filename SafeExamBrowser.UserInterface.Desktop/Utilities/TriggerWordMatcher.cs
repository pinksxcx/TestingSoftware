using System;
using System.Linq;
using System.Text;

namespace SafeExamBrowser.UserInterface.Desktop.Utilities
{
    internal sealed class TriggerWordMatcher
    {
        private readonly StringBuilder buffer = new StringBuilder();
        private string triggerWord;

        internal TriggerWordMatcher(string triggerWord)
        {
            UpdateTrigger(triggerWord);
        }

        internal void UpdateTrigger(string value)
        {
            var normalized = value?.Trim().ToLowerInvariant();

            triggerWord = !string.IsNullOrEmpty(normalized) && normalized.All(c => c >= 'a' && c <= 'z') ? normalized : "devtools";
            buffer.Clear();
        }

        internal bool ProcessKey(int virtualKey, bool isRepeat = false)
        {
            if (isRepeat)
            {
                return false;
            }

            if (virtualKey >= 'A' && virtualKey <= 'Z')
            {
                buffer.Append(char.ToLowerInvariant((char)virtualKey));

                if (buffer.Length > triggerWord.Length)
                {
                    buffer.Remove(0, buffer.Length - triggerWord.Length);
                }

                if (string.Equals(buffer.ToString(), triggerWord, StringComparison.Ordinal))
                {
                    buffer.Clear();
                    return true;
                }
            }
            else if (virtualKey == 8 && buffer.Length > 0)
            {
                buffer.Length--;
            }
            else if (virtualKey != 16 && virtualKey != 17 && virtualKey != 18 && (virtualKey < 160 || virtualKey > 165))
            {
                buffer.Clear();
            }

            return false;
        }
    }
}
