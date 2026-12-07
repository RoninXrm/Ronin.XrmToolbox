using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ronin.XrmToolbox.WebResourceMapper.Logging
{
    public class TextBoxLogger : ILogger
    {
        private readonly RichTextBox textBox;

        public TextBoxLogger(RichTextBox textBox)
        {
            this.textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
            ApplyStyle();
        }

        public void Log(string message, params object[] args)
            => Append(Format(message, args), Color.White);

        public void LogWarning(string message, params object[] args)
            => Append(Format(message, args), Color.Gold);

        public void LogError(string message, params object[] args)
            => Append(Format(message, args), Color.OrangeRed);

        private static string Format(string message, object[] args)
            => args != null && args.Length > 0 ? string.Format(message, args) : message;

        private void ApplyStyle()
        {
            textBox.BackColor = Color.Black;
            textBox.ForeColor = Color.White;
            textBox.Font = new Font("Consolas", 9f, FontStyle.Regular);
            textBox.ReadOnly = true;
            textBox.Multiline = true;
            textBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            textBox.WordWrap = false;
        }

        private void Append(string message, Color color)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action(() => Append(message, color)));
                return;
            }

            var timestamp = DateTime.Now.ToString("[HH:mm:ss]");
            var line = $"{timestamp} {message}{Environment.NewLine}";

            textBox.SelectionStart = textBox.TextLength;
            textBox.SelectionLength = 0;
            textBox.SelectionColor = color;
            textBox.AppendText(line);
            textBox.SelectionColor = textBox.ForeColor;
            textBox.ScrollToCaret();
        }
    }
}
