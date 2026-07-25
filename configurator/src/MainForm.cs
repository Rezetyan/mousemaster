using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MouseMasterConfigurator
{
    internal sealed class MainForm : Form
    {
        private readonly string configurationPath;
        private readonly ConfiguratorEngine engine;
        private readonly List<NavigationButton> navigationButtons =
            new List<NavigationButton>();

        private ConfiguratorState state;
        private string loadedSourceText;
        private bool dirty;
        private bool suppressToggleEvents;
        private string selectedCategoryId = "general";

        private TableLayoutPanel mainLayout;
        private FlowLayoutPanel rowsPanel;
        private Label pageTitle;
        private Label pageDescription;
        private TextBox searchBox;
        private Panel conflictPanel;
        private Label conflictLabel;
        private Label statusLabel;
        private RoundedButton saveButton;
        private ToggleSwitch focusToggle;
        private Label focusTitle;
        private Label focusDescription;

        public MainForm(string configurationPath)
        {
            this.configurationPath = Path.GetFullPath(configurationPath);
            engine = new ConfiguratorEngine();

            Text = "MouseMaster 个性化配置";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.PageBackground;
            ClientSize = new Size(1180, 790);
            MinimumSize = new Size(980, 650);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = AppTheme.Font(9.5f, FontStyle.Regular);

            InitializeLayout();
            LoadConfiguration(false);
            FormClosing += OnFormClosing;
        }

        private void InitializeLayout()
        {
            SuspendLayout();
            var sidebar = BuildSidebar();
            Controls.Add(sidebar);

            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));

            Panel header = BuildHeader();
            conflictPanel = BuildConflictPanel();
            rowsPanel = BuildRowsPanel();
            Panel bottom = BuildBottomBar();

            mainLayout.Controls.Add(header, 0, 0);
            mainLayout.Controls.Add(conflictPanel, 0, 1);
            mainLayout.Controls.Add(rowsPanel, 0, 2);
            mainLayout.Controls.Add(bottom, 0, 3);
            Controls.Add(mainLayout);
            mainLayout.BringToFront();

            ResumeLayout(true);
        }

        private Panel BuildSidebar()
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = AppTheme.Sidebar,
                Padding = new Padding(18, 20, 18, 16)
            };
            sidebar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            var logo = new LogoControl
            {
                Location = new Point(18, 20),
                Size = new Size(38, 38)
            };
            var brand = new Label
            {
                Text = "MouseMaster",
                Font = AppTheme.Font(12.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                AutoSize = false,
                Location = new Point(66, 20),
                Size = new Size(158, 23)
            };
            var subtitle = new Label
            {
                Text = "个性化配置",
                Font = AppTheme.Font(8.8f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Location = new Point(66, 44),
                Size = new Size(158, 20)
            };
            sidebar.Controls.Add(logo);
            sidebar.Controls.Add(brand);
            sidebar.Controls.Add(subtitle);

            int top = 96;
            foreach (CategoryDefinition category in BindingCatalog.Categories)
            {
                var button = new NavigationButton
                {
                    Text = category.Title,
                    Tag = category.Id,
                    Location = new Point(18, top),
                    Size = new Size(204, 44),
                    Selected = category.Id == selectedCategoryId
                };
                button.Click += OnCategoryClick;
                navigationButtons.Add(button);
                sidebar.Controls.Add(button);
                top += 50;
            }

            var fileCaption = new Label
            {
                Text = "当前配置文件",
                Font = AppTheme.Font(8.5f, FontStyle.Bold),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Size = new Size(204, 20),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Location = new Point(18, sidebar.Height - 80)
            };
            var filePath = new Label
            {
                Text = configurationPath,
                Font = AppTheme.Font(8.2f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoEllipsis = true,
                AutoSize = false,
                Size = new Size(204, 40),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Location = new Point(18, sidebar.Height - 57)
            };
            sidebar.Controls.Add(fileCaption);
            sidebar.Controls.Add(filePath);
            sidebar.Resize += delegate
            {
                fileCaption.Top = sidebar.Height - 80;
                filePath.Top = sidebar.Height - 57;
            };
            var toolTip = new ToolTip();
            toolTip.SetToolTip(filePath, configurationPath);
            return sidebar;
        }

        private Panel BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                Padding = new Padding(30, 20, 30, 16)
            };
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            pageTitle = new Label
            {
                Text = "基础",
                Font = AppTheme.Font(18f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                AutoSize = false,
                Location = new Point(30, 17),
                Size = new Size(350, 34)
            };
            pageDescription = new Label
            {
                Text = "激活、退出与全局行为",
                Font = AppTheme.Font(9f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Location = new Point(31, 56),
                Size = new Size(440, 22)
            };
            searchBox = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = AppTheme.Font(10f, FontStyle.Regular),
                ForeColor = AppTheme.Text,
                BackColor = Color.White,
                Location = new Point(30, 91),
                Size = new Size(360, 30)
            };
            TextBoxCue.Set(searchBox, "搜索操作或说明");
            searchBox.TextChanged += delegate { RenderRows(); };

            focusTitle = new Label
            {
                Text = "专注模式",
                Font = AppTheme.Font(10.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                AutoSize = false,
                Size = new Size(210, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            focusDescription = new Label
            {
                Text = "激活后吞掉全部键盘事件，并停用对外键盘宏",
                Font = AppTheme.Font(8.3f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Size = new Size(310, 22),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            focusToggle = new ToggleSwitch
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            focusToggle.CheckedChanged += delegate
            {
                if (suppressToggleEvents || state == null)
                    return;
                state.FocusModeEnabled = focusToggle.Checked;
                UpdateFocusAppearance();
                SetDirty(true);
            };

            header.Controls.Add(pageTitle);
            header.Controls.Add(pageDescription);
            header.Controls.Add(searchBox);
            header.Controls.Add(focusTitle);
            header.Controls.Add(focusDescription);
            header.Controls.Add(focusToggle);
            header.Resize += delegate
            {
                focusToggle.Left = header.Width - 30 - focusToggle.Width;
                focusToggle.Top = 23;
                focusTitle.Left = focusToggle.Left - focusTitle.Width - 12;
                focusTitle.Top = 16;
                focusDescription.Left = focusToggle.Left - focusDescription.Width - 12;
                focusDescription.Top = 51;
                searchBox.Width = Math.Min(420, Math.Max(280, header.Width - 600));
            };
            return header;
        }

        private Panel BuildConflictPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.WarningSoft,
                Padding = new Padding(30, 0, 30, 0),
                Visible = false
            };
            conflictLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = AppTheme.Font(9f, FontStyle.Regular),
                ForeColor = AppTheme.Warning,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            var close = new RoundedButton
            {
                Text = "×",
                Dock = DockStyle.Right,
                Width = 32,
                Radius = 16,
                BorderThickness = 0,
                FillColor = Color.Transparent,
                HoverColor = Color.FromArgb(250, 232, 194),
                PressedColor = Color.FromArgb(244, 220, 172),
                TextColor = AppTheme.Warning,
                Font = AppTheme.Font(13f, FontStyle.Regular)
            };
            close.Click += delegate { HideConflictBanner(); };
            panel.Controls.Add(conflictLabel);
            panel.Controls.Add(close);
            return panel;
        }

        private FlowLayoutPanel BuildRowsPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(30, 14, 30, 22),
                Margin = new Padding(0)
            };
            panel.SizeChanged += delegate { ResizeRows(); };
            return panel;
        }

        private Panel BuildBottomBar()
        {
            var bottom = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                Padding = new Padding(30, 16, 30, 16)
            };
            bottom.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, bottom.Width, 0);
            };

            statusLabel = new Label
            {
                Text = "正在读取配置…",
                Font = AppTheme.Font(8.8f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Location = new Point(30, 24),
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
            };
            var restoreButton = new RoundedButton
            {
                Text = "恢复默认",
                Size = new Size(104, 40),
                FillColor = Color.White,
                HoverColor = AppTheme.DangerSoft,
                PressedColor = Color.FromArgb(250, 220, 220),
                BorderColor = AppTheme.Border,
                TextColor = AppTheme.Danger,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            restoreButton.Click += delegate { RestoreDefault(); };
            var reloadButton = new RoundedButton
            {
                Text = "重新读取",
                Size = new Size(104, 40),
                FillColor = Color.White,
                HoverColor = Color.FromArgb(245, 247, 249),
                PressedColor = Color.FromArgb(237, 240, 244),
                BorderColor = AppTheme.Border,
                TextColor = AppTheme.Text,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            reloadButton.Click += delegate { ReloadRequested(); };
            saveButton = new RoundedButton
            {
                Text = "保存并应用",
                Size = new Size(124, 40),
                FillColor = AppTheme.Accent,
                HoverColor = AppTheme.AccentHover,
                PressedColor = Color.FromArgb(30, 64, 175),
                BorderThickness = 0,
                TextColor = Color.White,
                Font = AppTheme.Font(9.5f, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            saveButton.Click += delegate { SaveConfiguration(); };

            bottom.Controls.Add(statusLabel);
            bottom.Controls.Add(restoreButton);
            bottom.Controls.Add(reloadButton);
            bottom.Controls.Add(saveButton);
            bottom.Resize += delegate
            {
                saveButton.Left = bottom.Width - 30 - saveButton.Width;
                saveButton.Top = 16;
                reloadButton.Left = saveButton.Left - 10 - reloadButton.Width;
                reloadButton.Top = 16;
                restoreButton.Left = reloadButton.Left - 10 - restoreButton.Width;
                restoreButton.Top = 16;
                statusLabel.Width = Math.Max(200, restoreButton.Left - 48);
            };
            return bottom;
        }

        private void OnCategoryClick(object sender, EventArgs e)
        {
            var button = sender as NavigationButton;
            if (button == null)
                return;
            selectedCategoryId = (string)button.Tag;
            searchBox.Text = string.Empty;
            foreach (NavigationButton nav in navigationButtons)
                nav.Selected = ReferenceEquals(nav, button);
            RenderRows();
        }

        private void RenderRows()
        {
            if (rowsPanel == null || state == null)
                return;

            rowsPanel.SuspendLayout();
            rowsPanel.Controls.Clear();
            string query = searchBox == null ? string.Empty : searchBox.Text.Trim();
            IEnumerable<ActionDefinition> actions;
            IEnumerable<NumericSettingDefinition> numericSettings;
            string sectionTitle;
            string sectionDescription;

            if (query.Length > 0)
            {
                actions = BindingCatalog.Actions.Where(
                    delegate(ActionDefinition action)
                    {
                        return action.Title.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                               action.Description.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
                    });
                numericSettings = BindingCatalog.NumericSettings.Where(
                    delegate(NumericSettingDefinition setting)
                    {
                        return setting.Title.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                               setting.Description.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
                    });
                sectionTitle = "搜索结果";
                sectionDescription = "匹配“" + query + "”的操作";
                pageTitle.Text = sectionTitle;
                pageDescription.Text = sectionDescription;
            }
            else
            {
                CategoryDefinition category = BindingCatalog.FindCategory(selectedCategoryId);
                actions = BindingCatalog.Actions.Where(
                    delegate(ActionDefinition action) { return action.CategoryId == selectedCategoryId; });
                numericSettings = BindingCatalog.NumericSettings.Where(
                    delegate(NumericSettingDefinition setting)
                    {
                        return setting.CategoryId == selectedCategoryId;
                    });
                sectionTitle = category.Title;
                sectionDescription = category.Description;
                pageTitle.Text = sectionTitle;
                pageDescription.Text = sectionDescription;
            }

            var section = new Panel
            {
                Height = 52,
                BackColor = AppTheme.Surface,
                Margin = new Padding(0)
            };
            var sectionLabel = new Label
            {
                Text = sectionTitle,
                Font = AppTheme.Font(11.5f, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                AutoSize = false,
                Location = new Point(0, 8),
                Height = 25
            };
            var countLabel = new Label
            {
                Text = (actions.Count() + numericSettings.Count()) + " 项设置",
                Font = AppTheme.Font(8.5f, FontStyle.Regular),
                ForeColor = AppTheme.MutedText,
                AutoSize = false,
                Location = new Point(0, 32),
                Height = 18
            };
            section.Controls.Add(sectionLabel);
            section.Controls.Add(countLabel);
            rowsPanel.Controls.Add(section);

            bool showAltTabToggle = query.Length == 0 && selectedCategoryId == "automation";
            if (showAltTabToggle)
            {
                var altTabToggle = new ToggleOptionRow(
                    "启用 Alt-Tab 自动居中",
                    "关闭后保留其他重映射，但不再监听窗口切换。")
                {
                    Checked = state.AltTabCenteringEnabled
                };
                altTabToggle.CheckedChanged += delegate
                {
                    if (suppressToggleEvents)
                        return;
                    state.AltTabCenteringEnabled = altTabToggle.Checked;
                    SetDirty(true);
                };
                rowsPanel.Controls.Add(altTabToggle);
            }

            foreach (NumericSettingDefinition setting in numericSettings)
            {
                NumericSettingDefinition currentSetting = setting;
                var row = new NumericOptionRow(
                    currentSetting,
                    state.GetNumericSetting(currentSetting.Id));
                row.ValueChanged += delegate
                {
                    state.SetNumericSetting(currentSetting.Id, row.Value);
                    SetDirty(true);
                    ShowStatus(
                        "已更新“" + currentSetting.Title + "”，尚未保存。",
                        AppTheme.Warning);
                };
                rowsPanel.Controls.Add(row);
            }

            foreach (ActionDefinition action in actions)
            {
                var row = new BindingRow(action);
                row.SetBindings(state.GetBindings(action.Id));
                row.EditRequested += OnEditBinding;
                row.ClearRequested += OnClearBinding;
                rowsPanel.Controls.Add(row);
            }

            if (!actions.Any() && !numericSettings.Any())
            {
                var empty = new Label
                {
                    Text = "没有找到匹配的操作。",
                    Font = AppTheme.Font(10f, FontStyle.Regular),
                    ForeColor = AppTheme.MutedText,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Height = 120,
                    Margin = new Padding(0)
                };
                rowsPanel.Controls.Add(empty);
            }

            ResizeRows();
            rowsPanel.ResumeLayout(true);
        }

        private void ResizeRows()
        {
            if (rowsPanel == null)
                return;
            int width = Math.Max(520, rowsPanel.ClientSize.Width - rowsPanel.Padding.Horizontal - 20);
            foreach (Control control in rowsPanel.Controls)
                control.Width = width;
        }

        private void OnEditBinding(object sender, EventArgs e)
        {
            var row = sender as BindingRow;
            if (row == null)
                return;
            using (var dialog = new KeyCaptureDialog(row.Definition, state.GetBindings(row.Definition.Id)))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                ApplyBindingEdit(row.Definition, dialog.Result);
            }
        }

        private void OnClearBinding(object sender, EventArgs e)
        {
            var row = sender as BindingRow;
            if (row == null)
                return;
            ApplyBindingEdit(row.Definition, new KeyChord[0]);
        }

        private void ApplyBindingEdit(ActionDefinition definition, IEnumerable<KeyChord> requested)
        {
            try
            {
                IList<ConflictChange> conflicts = ConflictResolver.ApplyEdit(state, definition, requested);
                SetDirty(true);
                RenderRows();
                if (conflicts.Count > 0)
                    ShowConflicts(definition, conflicts);
                else
                    ShowStatus("已更新“" + definition.Title + "”，尚未保存。", AppTheme.Warning);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "无法设置快捷键",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ShowConflicts(ActionDefinition current, IEnumerable<ConflictChange> changes)
        {
            var details = new List<string>();
            foreach (ConflictChange change in changes)
            {
                string removed = string.Join(
                    "、",
                    change.Removed.Select(delegate(KeyChord chord) { return chord.DisplayText(); }).ToArray());
                details.Add("“" + change.Action.Title + "”中的 " + removed);
            }
            string compact = "已保留“" + current.Title + "”的新设置，并清除冲突：" +
                             string.Join("；", details.ToArray());
            conflictLabel.Text = compact;
            conflictPanel.Visible = true;
            mainLayout.RowStyles[1].Height = 44f;
            System.Media.SystemSounds.Exclamation.Play();
            MessageBox.Show(
                this,
                compact,
                "按键冲突已自动处理",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ShowStatus("存在冲突，旧操作中的冲突按键已清除。", AppTheme.Warning);
        }

        private void HideConflictBanner()
        {
            conflictPanel.Visible = false;
            mainLayout.RowStyles[1].Height = 0f;
        }

        private void LoadConfiguration(bool showSuccess)
        {
            try
            {
                if (!File.Exists(configurationPath))
                    throw new FileNotFoundException("找不到 mousemaster.properties。", configurationPath);
                loadedSourceText = File.ReadAllText(configurationPath);
                state = engine.LoadState(loadedSourceText);
                dirty = false;
                suppressToggleEvents = true;
                focusToggle.Checked = state.FocusModeEnabled;
                suppressToggleEvents = false;
                UpdateFocusAppearance();
                saveButton.Enabled = true;
                RenderRows();
                HideConflictBanner();
                ShowStatus(
                    showSuccess ? "已重新读取配置文件。" : "已连接配置文件，所有修改会在保存后热加载。",
                    AppTheme.Success);
            }
            catch (Exception exception)
            {
                saveButton.Enabled = false;
                ShowStatus("无法读取配置文件：" + exception.Message, AppTheme.Danger);
                MessageBox.Show(
                    this,
                    exception.Message,
                    "读取配置失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SaveConfiguration()
        {
            if (state == null)
                return;
            try
            {
                string latest = File.ReadAllText(configurationPath);
                if (!string.Equals(latest, loadedSourceText, StringComparison.Ordinal))
                {
                    DialogResult result = MessageBox.Show(
                        this,
                        "配置文件在本程序之外发生了变化。是否把当前 GUI 设置合并到最新文件？",
                        "检测到外部修改",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (result != DialogResult.Yes)
                        return;
                }

                string output = engine.Apply(latest, state);
                AtomicFile.WriteAllText(configurationPath, output, true);
                loadedSourceText = output;
                state = engine.LoadState(output);
                dirty = false;
                suppressToggleEvents = true;
                focusToggle.Checked = state.FocusModeEnabled;
                suppressToggleEvents = false;
                UpdateFocusAppearance();
                RenderRows();
                HideConflictBanner();
                ShowStatus("已保存并应用；MouseMaster 会自动重新加载配置。", AppTheme.Success);
            }
            catch (Exception exception)
            {
                ShowStatus("保存失败：" + exception.Message, AppTheme.Danger);
                MessageBox.Show(
                    this,
                    exception.Message,
                    "保存配置失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ReloadRequested()
        {
            if (dirty)
            {
                DialogResult result = MessageBox.Show(
                    this,
                    "重新读取会丢弃尚未保存的 GUI 修改。是否继续？",
                    "放弃未保存修改",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result != DialogResult.Yes)
                    return;
            }
            LoadConfiguration(true);
        }

        private void RestoreDefault()
        {
            DialogResult result = MessageBox.Show(
                this,
                "将立即把 mousemaster.properties 恢复为配置器内置的原始默认版本。\n\n" +
                "当前文件会先保存为 mousemaster.properties.gui-backup。",
                "恢复默认设置",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;

            try
            {
                engine.RestoreDefault(configurationPath);
                LoadConfiguration(false);
                ShowStatus("已恢复默认设置；原配置保存在 .gui-backup 文件中。", AppTheme.Success);
            }
            catch (Exception exception)
            {
                ShowStatus("恢复失败：" + exception.Message, AppTheme.Danger);
                MessageBox.Show(
                    this,
                    exception.Message,
                    "恢复默认失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetDirty(bool value)
        {
            dirty = value;
            if (value)
                ShowStatus("有尚未保存的修改。", AppTheme.Warning);
        }

        private void ShowStatus(string message, Color color)
        {
            if (statusLabel == null)
                return;
            statusLabel.Text = message;
            statusLabel.ForeColor = color;
        }

        private void UpdateFocusAppearance()
        {
            bool enabled = state != null && state.FocusModeEnabled;
            focusTitle.ForeColor = enabled ? AppTheme.Success : AppTheme.Text;
            focusDescription.ForeColor = enabled ? AppTheme.Success : AppTheme.MutedText;
            focusDescription.Text = enabled
                ? "已启用：普通及子模式会吸收全部键盘事件"
                : "激活后吞掉全部键盘事件，并停用对外键盘宏";
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!dirty)
                return;
            DialogResult result = MessageBox.Show(
                this,
                "还有尚未保存的修改。确定关闭吗？",
                "未保存修改",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                e.Cancel = true;
        }
    }

    internal sealed class LogoControl : Control
    {
        public LogoControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (System.Drawing.Drawing2D.GraphicsPath path =
                RoundedButton.RoundedRectangle(bounds, 7))
            using (var background = new SolidBrush(AppTheme.Accent))
                e.Graphics.FillPath(background, path);

            using (var pen = new Pen(Color.White, 1.8f))
            {
                int centerX = Width / 2;
                int centerY = Height / 2;
                e.Graphics.DrawEllipse(pen, centerX - 6, centerY - 6, 12, 12);
                e.Graphics.DrawLine(pen, centerX, 7, centerX, 13);
                e.Graphics.DrawLine(pen, centerX, Height - 7, centerX, Height - 13);
                e.Graphics.DrawLine(pen, 7, centerY, 13, centerY);
                e.Graphics.DrawLine(pen, Width - 7, centerY, Width - 13, centerY);
            }
        }
    }
}
