using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MouseMasterConfigurator
{
    internal sealed class AdvancedPropertyRow : UserControl
    {
        private readonly Label titleLabel;
        private readonly Label descriptionLabel;
        private readonly Control valueControl;
        private readonly RoundedButton clearButton;
        private readonly bool choiceMode;
        private bool suppressEvents;

        public AdvancedPropertyRow(
            AdvancedPropertyValue property,
            AdvancedPropertyDefinition definition)
        {
            Property = property;
            Definition = definition;
            BackColor = AppTheme.Surface;
            Margin = new Padding(0);

            string title = definition == null || string.IsNullOrWhiteSpace(definition.Title) ||
                           definition.Title.StartsWith("advanced.property.", StringComparison.Ordinal)
                ? property.Key
                : definition.Title;
            string description = definition == null ||
                                 string.IsNullOrWhiteSpace(definition.Description) ||
                                 definition.Description.StartsWith("advanced.property.", StringComparison.Ordinal)
                ? L10n.T("advanced.raw.description")
                : definition.Description;

            titleLabel = new Label
            {
                Text = title,
                Font = AppTheme.Font(10.2f, FontStyle.Regular),
                ForeColor = AppTheme.Text,
                AutoSize = false,
                Location = new Point(0, DpiHelper.S(10)),
                Height = DpiHelper.S(23),
                AutoEllipsis = true
            };
            descriptionLabel = new Label
            {
                Text = description + "  [" + property.Key + "]",
                Font = AppTheme.Font(8.3f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Location = new Point(0, DpiHelper.S(37)),
                Height = DpiHelper.S(20),
                AutoEllipsis = true
            };

            choiceMode = definition != null &&
                         definition.Choices.Length > 0 &&
                         (property.CurrentValue == null ||
                          AdvancedPropertyCatalog.IsSimpleValue(property.CurrentValue));
            if (choiceMode)
            {
                var combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    Font = AppTheme.Font(9f, FontStyle.Regular),
                    ForeColor = AppTheme.Text,
                    BackColor = Color.White,
                    Size = DpiHelper.Sz(220, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                combo.Items.Add(L10n.T("advanced.unset"));
                foreach (string choice in definition.Choices)
                    combo.Items.Add(choice);
                int selected = 0;
                if (property.CurrentValue != null)
                {
                    for (int index = 0; index < definition.Choices.Length; index++)
                    {
                        if (string.Equals(
                                definition.Choices[index],
                                property.CurrentValue,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            selected = index + 1;
                            break;
                        }
                    }
                }
                suppressEvents = true;
                combo.SelectedIndex = selected;
                suppressEvents = false;
                combo.SelectedIndexChanged += delegate
                {
                    if (!suppressEvents)
                    {
                        EventHandler handler = ValueChanged;
                        if (handler != null)
                            handler(this, EventArgs.Empty);
                    }
                };
                valueControl = combo;
            }
            else
            {
                string current = property.CurrentValue ?? string.Empty;
                bool multiline = current.IndexOf('\n') >= 0 ||
                                  current.IndexOf('\r') >= 0 ||
                                  property.Key.IndexOf(".set-variable.", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  property.Key.IndexOf(".unset-variable.", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  property.Key.EndsWith(".reset-variables", StringComparison.OrdinalIgnoreCase) ||
                                  property.Key.EndsWith(".clear-variables", StringComparison.OrdinalIgnoreCase);
                var textBox = new TextBox
                {
                    Text = current,
                    Multiline = multiline,
                    ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
                    AcceptsReturn = multiline,
                    Font = AppTheme.Font(9f, FontStyle.Regular),
                    ForeColor = AppTheme.Text,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Size = DpiHelper.Sz(250, multiline ? 52 : 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                textBox.Validated += delegate
                {
                    if (!suppressEvents)
                    {
                        EventHandler handler = ValueChanged;
                        if (handler != null)
                            handler(this, EventArgs.Empty);
                    }
                };
                valueControl = textBox;
            }

            clearButton = new RoundedButton
            {
                Text = "×",
                Size = DpiHelper.Sz(30, 30),
                Radius = DpiHelper.S(15),
                BorderThickness = 0,
                FillColor = Color.Transparent,
                HoverColor = AppTheme.DangerSoft,
                PressedColor = Color.FromArgb(250, 220, 220),
                TextColor = Color.FromArgb(124, 132, 143),
                Font = AppTheme.Font(13f, FontStyle.Regular),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = property.CurrentValue != null
            };
            clearButton.Click += delegate
            {
                EventHandler handler = ClearRequested;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            };

            Controls.Add(titleLabel);
            Controls.Add(descriptionLabel);
            Controls.Add(valueControl);
            Controls.Add(clearButton);
            Height = DpiHelper.S(valueControl.Height > DpiHelper.S(36) ? 112 : 82);
            Resize += delegate { LayoutChildren(); };
            LayoutChildren();
        }

        public AdvancedPropertyValue Property { get; private set; }
        public AdvancedPropertyDefinition Definition { get; private set; }
        public event EventHandler ValueChanged;
        public event EventHandler ClearRequested;

        public string EditedValue
        {
            get
            {
                var combo = valueControl as ComboBox;
                if (combo != null)
                    return combo.SelectedIndex <= 0 ? null : combo.SelectedItem.ToString();
                return ((TextBox)valueControl).Text;
            }
        }

        private void LayoutChildren()
        {
            int controlWidth = valueControl.Width + clearButton.Width + DpiHelper.S(18);
            int left = Math.Max(DpiHelper.S(280), Width - controlWidth);
            titleLabel.Width = Math.Max(DpiHelper.S(220), left - DpiHelper.S(16));
            descriptionLabel.Width = titleLabel.Width;
            valueControl.Left = left;
            valueControl.Top = valueControl.Height > DpiHelper.S(36)
                ? DpiHelper.S(24)
                : DpiHelper.S(21);
            clearButton.Left = Width - clearButton.Width;
            clearButton.Top = valueControl.Height > DpiHelper.S(36)
                ? DpiHelper.S(34)
                : DpiHelper.S(22);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(AppTheme.Border))
                e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }
    }

    internal sealed class AdvancedAddPropertyRow : UserControl
    {
        private readonly TextBox keyInput;
        private readonly TextBox valueInput;
        private readonly RoundedButton addButton;

        public AdvancedAddPropertyRow()
        {
            Height = DpiHelper.S(86);
            BackColor = AppTheme.Surface;
            Margin = new Padding(0);
            keyInput = new TextBox
            {
                Font = AppTheme.Font(9f, FontStyle.Regular),
                ForeColor = AppTheme.Text,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = DpiHelper.Sz(250, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            valueInput = new TextBox
            {
                Font = AppTheme.Font(9f, FontStyle.Regular),
                ForeColor = AppTheme.Text,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = DpiHelper.Sz(250, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            TextBoxCue.Set(keyInput, L10n.T("advanced.add.key"));
            TextBoxCue.Set(valueInput, L10n.T("advanced.add.value"));
            addButton = new RoundedButton
            {
                Text = L10n.T("advanced.add.button"),
                Size = DpiHelper.Sz(112, 32),
                FillColor = AppTheme.Accent,
                HoverColor = AppTheme.AccentHover,
                PressedColor = Color.FromArgb(30, 64, 175),
                BorderThickness = 0,
                TextColor = Color.White,
                Font = AppTheme.Font(8.7f, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            addButton.Click += delegate
            {
                EventHandler handler = AddRequested;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            };
            Controls.Add(keyInput);
            Controls.Add(valueInput);
            Controls.Add(addButton);
            Resize += delegate { LayoutChildren(); };
            LayoutChildren();
        }

        public string NewKey
        {
            get { return keyInput.Text.Trim(); }
        }

        public string NewValue
        {
            get { return valueInput.Text; }
        }

        public event EventHandler AddRequested;

        public void ClearInputs()
        {
            keyInput.Clear();
            valueInput.Clear();
        }

        private void LayoutChildren()
        {
            int right = Width - DpiHelper.S(8);
            addButton.Left = right - addButton.Width;
            addButton.Top = DpiHelper.S(22);
            valueInput.Left = addButton.Left - DpiHelper.S(8) - valueInput.Width;
            valueInput.Top = DpiHelper.S(22);
            keyInput.Left = valueInput.Left - DpiHelper.S(8) - keyInput.Width;
            keyInput.Top = DpiHelper.S(22);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(AppTheme.Border))
                e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }
    }
}
