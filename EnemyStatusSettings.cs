using LiveSplit.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using System.Xml;


namespace LiveSplit.UI.Components
{
    public class EnemyStatusData
    {
        public string Enemy1Name { get; set; }
        public string Enemy1Level { get; set; }
        public string Enemy1HP { get; set; }

        public string Enemy2Name { get; set; }
        public string Enemy2Level { get; set; }
        public string Enemy2HP { get; set; }

        public bool ShowLevel1 { get; set; }
        public bool ShowHP1 { get; set; }

        public bool ShowLevel2 { get; set; }
        public bool ShowHP2 { get; set; }

        public string IconPath { get; set; }

        
        public EnemyStatusData()
        {
            Enemy1Name = "Enemy1";
            Enemy1Level = "1";
            Enemy1HP = "10";

            Enemy2Name = "Enemy2";
            Enemy2Level = "1";
            Enemy2HP = "11";

            ShowLevel1 = true;
            ShowHP1 = true;

            ShowLevel2 = true;
            ShowHP2 = true;

            IconPath = "";
        }
    }

    public class EnemyStatusSettings : UserControl
    {
        private readonly LiveSplitState State;

        private ComboBox cmbSegment;
        private ComboBox cmbFont;

        private ComboBox cmbDisplayMode;
        private NumericUpDown numVisibleSplits;

        private CheckBox chkCurrentHighlight;
        private Button btnHighlightColor;
        private NumericUpDown numHighlightOpacity;

        private Color highlightColor =
            Color.FromArgb(51, 115, 244);

        private TextBox txtEnemy1Name;
        private TextBox txtEnemy1Level;
        private TextBox txtEnemy1HP;

        private TextBox txtEnemy2Name;
        private TextBox txtEnemy2Level;
        private TextBox txtEnemy2HP;

        private TextBox txtIconPath;
        private Button btnBrowseIcon;

        private NumericUpDown numNameFontSize;
        private NumericUpDown numInfoFontSize;

        private NumericUpDown numNameX;
        private NumericUpDown numLevelColumnX;
        private NumericUpDown numHPColumnX;

        private NumericUpDown numIconSize;
        private NumericUpDown numRowGap;

        private CheckBox chkOutline;
        private NumericUpDown numOutlineWidth;

        private CheckBox chkShowLevel1;
        private CheckBox chkShowLevel2;

        private CheckBox chkShowHP1;
        private CheckBox chkShowHP2;

        private Button btnNameColor;
        private Button btnInfoColor;
        private Button btnOutlineColor;

        private Color nameColor = Color.White;
        private Color infoColor = Color.White;
        private Color outlineColor = Color.Black;

        private List<string> SegmentNames =
            new List<string>();

        public bool CurrentHighlightEnabled
        {
            get { return chkCurrentHighlight.Checked; }
            set { chkCurrentHighlight.Checked = value; }
        }

        public Color HighlightColor
        {
            get { return highlightColor; }
            set
            {
                highlightColor = value;
                UpdateColorButton(
                    btnHighlightColor,
                    value);
            }
        }

        public int HighlightOpacity
        {
            get
            {
                return (int)numHighlightOpacity.Value;
            }
            set
            {
                if (value < numHighlightOpacity.Minimum)
                    value = (int)numHighlightOpacity.Minimum;

                if (value > numHighlightOpacity.Maximum)
                    value = (int)numHighlightOpacity.Maximum;

                numHighlightOpacity.Value = value;
            }
        }

        private bool LoadingValues;

        public List<EnemyStatusData> Enemies { get; private set; }

        public bool MultipleSplitsMode
        {
            get
            {
                return cmbDisplayMode != null &&
                       cmbDisplayMode.SelectedIndex == 1;
            }
            set
            {
                if (cmbDisplayMode == null)
                    return;

                cmbDisplayMode.SelectedIndex =
                    value ? 1 : 0;
            }
        }

        public int VisibleSplits
        {
            get
            {
                if (numVisibleSplits == null)
                    return 3;

                return (int)numVisibleSplits.Value;
            }
            set
            {
                if (numVisibleSplits == null)
                    return;

                decimal v = value;

                if (v < numVisibleSplits.Minimum)
                    v = numVisibleSplits.Minimum;

                if (v > numVisibleSplits.Maximum)
                    v = numVisibleSplits.Maximum;

                numVisibleSplits.Value = v;
            }
        }

        public string FontName
        {
            get
            {
                if (cmbFont.SelectedItem == null)
                    return "Segoe UI";

                return cmbFont.SelectedItem.ToString();
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "Segoe UI";

                if (cmbFont.Items.Contains(value))
                    cmbFont.SelectedItem = value;
                else
                    cmbFont.Text = value;
            }
        }

        public float NameFontSize
        {
            get { return (float)numNameFontSize.Value; }
            set { SetNumericValue(numNameFontSize, value); }
        }

        public float InfoFontSize
        {
            get { return (float)numInfoFontSize.Value; }
            set { SetNumericValue(numInfoFontSize, value); }
        }

        public float NameX
        {
            get { return (float)numNameX.Value; }
            set { SetNumericValue(numNameX, value); }
        }

        public float LevelColumnX
        {
            get { return (float)numLevelColumnX.Value; }
            set { SetNumericValue(numLevelColumnX, value); }
        }

        public float HPColumnX
        {
            get { return (float)numHPColumnX.Value; }
            set { SetNumericValue(numHPColumnX, value); }
        }

        public float IconSize
        {
            get { return (float)numIconSize.Value; }
            set { SetNumericValue(numIconSize, value); }
        }

        public float RowGap
        {
            get { return (float)numRowGap.Value; }
            set { SetNumericValue(numRowGap, value); }
        }

        public bool OutlineEnabled
        {
            get { return chkOutline.Checked; }
            set { chkOutline.Checked = value; }
        }

        public float OutlineWidth
        {
            get { return (float)numOutlineWidth.Value; }
            set { SetNumericValue(numOutlineWidth, value); }
        }

        public Color NameColor
        {
            get { return nameColor; }
            set
            {
                nameColor = value;
                UpdateColorButton(btnNameColor, value);
            }
        }

        public Color InfoColor
        {
            get { return infoColor; }
            set
            {
                infoColor = value;
                UpdateColorButton(btnInfoColor, value);
            }
        }

        public Color OutlineColor
        {
            get { return outlineColor; }
            set
            {
                outlineColor = value;
                UpdateColorButton(btnOutlineColor, value);
            }
        }

        public EnemyStatusSettings(LiveSplitState state)
        {
            State = state;
            Enemies = new List<EnemyStatusData>();

            InitializeComponent();
            LoadFonts();
            SetDefaults();
            RefreshSegments();
        }

        private void InitializeComponent()
        {
            AutoScroll = true;


            int labelX = 10;
            int inputX = 80;
            int row = 12;
            int gap = 34;

            // Display
            Label display = new Label();
            display.AutoSize = true;
            display.Location =
                new Point(labelX, row);
            display.Text = "Display";
            display.Font =
                new Font(
                    display.Font,
                    FontStyle.Bold);

            Controls.Add(display);

            row += 35;


            // Display Mode
            AddLabel(
                "Display Mode",
                labelX,
                row);

            cmbDisplayMode =
                new ComboBox();

            cmbDisplayMode.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbDisplayMode.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbDisplayMode.Size =
                new Size(
                    100,
                    24);

            cmbDisplayMode.Items.Add(
                "Current Only");

            cmbDisplayMode.Items.Add(
                "Multiple Splits");

            cmbDisplayMode.SelectedIndex = 0;

            cmbDisplayMode.SelectedIndexChanged +=
                AppearanceChanged;

            Controls.Add(
                cmbDisplayMode);

            row += gap;


            // Visible Splits
            AddLabel(
                "Visible Splits",
                labelX,
                row);

            numVisibleSplits =
                AddNumeric(
                    inputX + 20,
                    row - 3,
                    1,
                    10,
                    3,
                    1);

            row += 45;

            // Segment
            AddLabel("Segment", labelX, row);

            cmbSegment = new ComboBox();
            cmbSegment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSegment.Location = new Point(inputX + 20, row - 3);
            cmbSegment.Size = new Size(170, 24);
            cmbSegment.SelectedIndexChanged += CmbSegment_SelectedIndexChanged;
            Controls.Add(cmbSegment);

            row += 40;

            // Enemy 1
            AddLabel("Enemy 1 Name", labelX, row);

            txtEnemy1Name = AddTextBox(inputX + 20, row - 3, 170);
            txtEnemy1Name.TextChanged += ValueChanged;

            row += gap;

            AddLabel("Enemy 1 Lv.", labelX, row);

            txtEnemy1Level = AddTextBox(inputX, row - 3, 30);
            txtEnemy1Level.TextChanged += ValueChanged;

            AddLabel("HP", 120, row);

            txtEnemy1HP = AddTextBox(140, row - 3, 90);
            txtEnemy1HP.TextChanged += ValueChanged;

            row += 40;

            // Enemy 2
            AddLabel("Enemy 2 Name", labelX, row);

            txtEnemy2Name = AddTextBox(inputX + 20, row - 3, 170);
            txtEnemy2Name.TextChanged += ValueChanged;

            row += gap;

            AddLabel("Enemy 2 Lv.", labelX, row);

            txtEnemy2Level = AddTextBox(inputX, row - 3, 30);
            txtEnemy2Level.TextChanged += ValueChanged;

            AddLabel("HP", 120, row);

            txtEnemy2HP = AddTextBox(140, row - 3, 90);
            txtEnemy2HP.TextChanged += ValueChanged;

            row += 40;

            // Icon
            AddLabel("Icon", labelX, row);

            txtIconPath = AddTextBox(inputX, row - 3, 170);
            txtIconPath.ReadOnly = true;

            txtIconPath.BackColor =
            SystemColors.Window;

            txtIconPath.ForeColor =
            SystemColors.WindowText;

            btnBrowseIcon = new Button();
            btnBrowseIcon.Location = new Point(270, row - 4);
            btnBrowseIcon.Size = new Size(70, 25);
            btnBrowseIcon.Text = "Browse...";
            btnBrowseIcon.Click += BtnBrowseIcon_Click;
            Controls.Add(btnBrowseIcon);

            row += 45;

            Label appearance = new Label();
            appearance.AutoSize = true;
            appearance.Location = new Point(labelX, row);
            appearance.Text = "Appearance";
            appearance.Font = new Font(
                appearance.Font,
                FontStyle.Bold);
            Controls.Add(appearance);

            row += 35;

            // Enemy 1 Display
            AddLabel(
                "Enemy 1",
                labelX,
                row);

            AddLabel(
                "Lv",
                90,
                row);

            chkShowLevel1 =
                new CheckBox();

            chkShowLevel1.Location =
                new Point(
                    115,
                    row - 2);

            chkShowLevel1.AutoSize = true;

            chkShowLevel1.CheckedChanged +=
                EnemyDisplayChanged;

            Controls.Add(
                chkShowLevel1);


            AddLabel(
                "HP",
                155,
                row);

            chkShowHP1 =
                new CheckBox();

            chkShowHP1.Location =
                new Point(
                    180,
                    row - 2);

            chkShowHP1.AutoSize = true;

            chkShowHP1.CheckedChanged +=
                EnemyDisplayChanged;

            Controls.Add(
                chkShowHP1);

            row += gap;


            // Enemy 2 Display
            AddLabel(
                "Enemy 2",
                labelX,
                row);

            AddLabel(
                "Lv",
                90,
                row);

            chkShowLevel2 =
                new CheckBox();

            chkShowLevel2.Location =
                new Point(
                    115,
                    row - 2);

            chkShowLevel2.AutoSize = true;

            chkShowLevel2.CheckedChanged +=
                EnemyDisplayChanged;

            Controls.Add(
                chkShowLevel2);


            AddLabel(
                "HP",
                155,
                row);

            chkShowHP2 =
                new CheckBox();

            chkShowHP2.Location =
                new Point(
                    180,
                    row - 2);

            chkShowHP2.AutoSize = true;

            chkShowHP2.CheckedChanged +=
                EnemyDisplayChanged;

            Controls.Add(
                chkShowHP2);

            row += gap;

            // Font
            AddLabel("Font", labelX, row);

            cmbFont = new ComboBox();
            cmbFont.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFont.Location = new Point(inputX + 40, row - 3);
            cmbFont.Size = new Size(200, 24);
            cmbFont.SelectedIndexChanged += AppearanceChanged;
            Controls.Add(cmbFont);

            row += gap;

            // Font sizes
            AddLabel("Name Font Size", labelX, row);
            numNameFontSize = AddNumeric(
                inputX + 40, row - 3,
                6, 50, 13, 1);

            row += gap;

            AddLabel("Lv / HP Size", labelX, row);
            numInfoFontSize = AddNumeric(
                inputX + 40, row - 3,
                6, 50, 11, 1);

            row += gap;

            // X positions
            AddLabel("Name X", labelX, row);
            numNameX = AddNumeric(
                inputX + 40, row - 3,
                0, 1000, 84, 5);

            row += gap;

            AddLabel("Lv Column X", labelX, row);
            numLevelColumnX = AddNumeric(
                inputX + 40, row - 3,
                0, 1000, 240, 5);

            row += gap;

            AddLabel("HP Column X", labelX, row);
            numHPColumnX = AddNumeric(
                inputX + 40, row - 3,
                0, 1200, 300, 5);

            row += gap;

            // Icon / rows
            AddLabel("Icon Size", labelX, row);
            numIconSize = AddNumeric(
                inputX + 40, row - 3,
                16, 200, 64, 2);

            row += gap;

            AddLabel("Row Gap", labelX, row);
            numRowGap = AddNumeric(
                inputX + 40, row - 3,
                15, 100, 34, 1);

            row += gap;

            // Colors
            AddLabel("Name Color", labelX, row);
            btnNameColor = AddColorButton(inputX + 40, row - 4);
            btnNameColor.Click += BtnNameColor_Click;

            row += gap;

            AddLabel("Lv / HP Color", labelX, row);
            btnInfoColor = AddColorButton(inputX + 40, row - 4);
            btnInfoColor.Click += BtnInfoColor_Click;

            row += gap;

            // Outline
            AddLabel("Text Outline", labelX, row);

            chkOutline = new CheckBox();
            chkOutline.Location = new Point(inputX + 40, row - 2);
            chkOutline.AutoSize = true;
            chkOutline.CheckedChanged += AppearanceChanged;
            Controls.Add(chkOutline);

            row += gap;

            AddLabel("Outline Width", labelX, row);
            numOutlineWidth = AddNumeric(
                inputX + 40, row - 3,
                1, 10, 2, 1);

            row += gap;

            AddLabel("Outline Color", labelX, row);
            btnOutlineColor = AddColorButton(inputX + 40, row - 4);
            btnOutlineColor.Click += BtnOutlineColor_Click;

            Name = "EnemyStatusSettings";
            Size = new Size(480, 580);

            row += 45;

            Label highlightHeader =
                new Label();

            highlightHeader.AutoSize = true;
            highlightHeader.Location =
                new Point(labelX, row);

            highlightHeader.Text =
                "Current Split Highlight";

            highlightHeader.Font =
                new Font(
                    highlightHeader.Font,
                    FontStyle.Bold);

            Controls.Add(highlightHeader);

            row += 35;


            // Enabled
            AddLabel(
                "Enabled",
                labelX,
                row);

            chkCurrentHighlight =
                new CheckBox();

            chkCurrentHighlight.Location =
                new Point(
                    inputX + 40,
                    row - 2);

            chkCurrentHighlight.AutoSize = true;

            chkCurrentHighlight.CheckedChanged +=
                AppearanceChanged;

            Controls.Add(
                chkCurrentHighlight);

            row += gap;


            // Highlight Color
            AddLabel(
                "Highlight Color",
                labelX,
                row);

            btnHighlightColor =
                AddColorButton(
                    inputX + 40,
                    row - 4);

            btnHighlightColor.Click +=
                BtnHighlightColor_Click;

            row += gap;


            // Highlight Opacity
            AddLabel(
                "Highlight Opacity",
                labelX,
                row);

            numHighlightOpacity =
                AddNumeric(
                    inputX + 40,
                    row - 3,
                    0,
                    255,
                    45,
                    5);

            Name = "EnemyStatusSettings";
            Size = new Size(480, 700);

        }

        private void BtnHighlightColor_Click(
            object sender,
            EventArgs e)
        {
            HighlightColor =
                SelectColor(
                    HighlightColor);

            MarkChanged();
        }


        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Location = new Point(x, y);
            label.Text = text;
            Controls.Add(label);
        }

        private TextBox AddTextBox(
            int x,
            int y,
            int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(width, 23);
            Controls.Add(box);
            return box;
        }

        private NumericUpDown AddNumeric(
            int x,
            int y,
            decimal min,
            decimal max,
            decimal value,
            decimal increment)
        {
            NumericUpDown numeric =
                new NumericUpDown();

            numeric.Location =
                new Point(x, y);

            numeric.Size =
                new Size(100, 23);

            numeric.Minimum = min;
            numeric.Maximum = max;
            numeric.Value = value;
            numeric.Increment = increment;

            numeric.ValueChanged +=
                AppearanceChanged;

            Controls.Add(numeric);

            return numeric;
        }

        private Button AddColorButton(
            int x,
            int y)
        {
            Button button = new Button();

            button.Location =
                new Point(x, y);

            button.Size =
                new Size(120, 25);

            button.Text = "Select...";

            Controls.Add(button);

            return button;
        }

        private void LoadFonts()
        {
            InstalledFontCollection fonts =
                new InstalledFontCollection();

            foreach (
                FontFamily family
                in fonts.Families)
            {
                cmbFont.Items.Add(
                    family.Name);
            }

            if (cmbFont.Items.Contains(
                "Segoe UI"))
            {
                cmbFont.SelectedItem =
                    "Segoe UI";
            }
            else if (
                cmbFont.Items.Count > 0)
            {
                cmbFont.SelectedIndex = 0;
            }
        }

        private void SetDefaults()
        {

            CurrentHighlightEnabled = true;

            HighlightColor =
                Color.FromArgb(
                    51,
                    115,
                    244);

            HighlightOpacity = 45;

            NameFontSize = 13;
            InfoFontSize = 11;

            NameX = 84;
            LevelColumnX = 240;
            HPColumnX = 300;

            IconSize = 64;
            RowGap = 34;

            OutlineEnabled = true;
            OutlineWidth = 2;

            NameColor = Color.White;
            InfoColor = Color.White;
            OutlineColor = Color.Black;
        }

        private void SetNumericValue(
            NumericUpDown control,
            float value)
        {
            decimal v = (decimal)value;

            if (v < control.Minimum)
                v = control.Minimum;

            if (v > control.Maximum)
                v = control.Maximum;

            control.Value = v;
        }

        private void RefreshSegments()
        {
            int previous =
                cmbSegment.SelectedIndex;

            cmbSegment.Items.Clear();

            if (State == null ||
                State.Run == null)
                return;


            // =========================
            // 現在のSegment名一覧
            // =========================

            List<string> currentSegmentNames =
                new List<string>();

            for (int i = 0;
                 i < State.Run.Count;
                 i++)
            {
                currentSegmentNames.Add(
                    State.Run[i].Name ?? "");
            }


            // =========================
            // 以前のSegment情報がある場合だけ
            // 追加 / 削除位置を確認
            // =========================

            if (SegmentNames.Count > 0)
            {
                // Segment追加
                if (currentSegmentNames.Count >
                    SegmentNames.Count)
                {
                    int insertIndex = 0;

                    while (
                        insertIndex < SegmentNames.Count &&
                        insertIndex < currentSegmentNames.Count &&
                        SegmentNames[insertIndex] ==
                        currentSegmentNames[insertIndex])
                    {
                        insertIndex++;
                    }

                    if (insertIndex >= 0 &&
                        insertIndex <= Enemies.Count)
                    {
                        Enemies.Insert(
                            insertIndex,
                            new EnemyStatusData());
                    }
                }

                // Segment削除
                else if (
                    currentSegmentNames.Count <
                    SegmentNames.Count)
                {
                    int removeIndex = 0;

                    while (
                        removeIndex < currentSegmentNames.Count &&
                        removeIndex < SegmentNames.Count &&
                        currentSegmentNames[removeIndex] ==
                        SegmentNames[removeIndex])
                    {
                        removeIndex++;
                    }

                    if (removeIndex >= 0 &&
                        removeIndex < Enemies.Count)
                    {
                        Enemies.RemoveAt(
                            removeIndex);
                    }
                }
            }


            // 最終的に個数を合わせる
            EnsureEnemyCount(
                State.Run.Count);

            // 現在のSegment一覧を保存
            SegmentNames =
                currentSegmentNames;


            // =========================
            // ComboBox更新
            // =========================

            for (int i = 0;
                 i < State.Run.Count;
                 i++)
            {
                string splitName =
                    State.Run[i].Name;

                if (string.IsNullOrWhiteSpace(
                    splitName))
                {
                    splitName =
                        "(Unnamed)";
                }

                cmbSegment.Items.Add(
                    (i + 1).ToString() +
                    " - " +
                    splitName);
            }


            if (cmbSegment.Items.Count > 0)
            {
                if (previous >= 0 &&
                    previous <
                    cmbSegment.Items.Count)
                {
                    cmbSegment.SelectedIndex =
                        previous;
                }
                else
                {
                    cmbSegment.SelectedIndex = 0;
                }
            }
        }

        private void EnsureEnemyCount(int count)
        {
            while (Enemies.Count < count)
            {
                Enemies.Add(
                    new EnemyStatusData());
            }

            while (Enemies.Count > count)
            {
                Enemies.RemoveAt(
                    Enemies.Count - 1);
            }
        }

        private void CmbSegment_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadSelectedSegment();
        }

        private void LoadSelectedSegment()
        {
            int index =
                cmbSegment.SelectedIndex;

            if (index < 0 ||
                index >= Enemies.Count)
                return;

            LoadingValues = true;

            chkShowLevel1.Checked =
                Enemies[index].ShowLevel1;

            chkShowHP1.Checked =
                Enemies[index].ShowHP1;

            chkShowLevel2.Checked =
                Enemies[index].ShowLevel2;

            chkShowHP2.Checked =
                Enemies[index].ShowHP2;


            txtEnemy1Name.Text =
                Enemies[index].Enemy1Name;

            txtEnemy1Level.Text =
                Enemies[index].Enemy1Level;

            txtEnemy1HP.Text =
                Enemies[index].Enemy1HP;

            txtEnemy2Name.Text =
                Enemies[index].Enemy2Name;

            txtEnemy2Level.Text =
                Enemies[index].Enemy2Level;

            txtEnemy2HP.Text =
                Enemies[index].Enemy2HP;

            txtIconPath.Text =
                GetShortIconPath(
                    Enemies[index].IconPath);

            LoadingValues = false;


        }

        private void ValueChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            int index =
                cmbSegment.SelectedIndex;

            if (index < 0 ||
                index >= Enemies.Count)
                return;

            Enemies[index].Enemy1Name =
                txtEnemy1Name.Text;

            Enemies[index].Enemy1Level =
                txtEnemy1Level.Text;

            Enemies[index].Enemy1HP =
                txtEnemy1HP.Text;

            Enemies[index].Enemy2Name =
                txtEnemy2Name.Text;

            Enemies[index].Enemy2Level =
                txtEnemy2Level.Text;

            Enemies[index].Enemy2HP =
                txtEnemy2HP.Text;

            

            MarkChanged();
        }

        private void AppearanceChanged(
            object sender,
            EventArgs e)
        {
            if (!LoadingValues)
                MarkChanged();
        }

        private void MarkChanged()
        {
            if (State != null &&
                State.Layout != null)
            {
                State.Layout.HasChanged = true;
            }
        }

        private void BtnBrowseIcon_Click(
            object sender,
            EventArgs e)
        {
            using (
                OpenFileDialog dialog =
                    new OpenFileDialog())
            {
                dialog.Title =
                    "Select Enemy Icon";

                dialog.Filter =
                    "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|" +
                    "All Files|*.*";

                if (dialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    int index =
                        cmbSegment.SelectedIndex;

                    if (index < 0 ||
                        index >= Enemies.Count)
                        return;

                    // 内部にはフルパスを保存
                    Enemies[index].IconPath =
                        dialog.FileName;

                    // 画面上には親フォルダ\ファイル名だけ表示
                    txtIconPath.Text =
                        GetShortIconPath(
                            dialog.FileName);

                    MarkChanged();
                }
            }
        }

        private void BtnNameColor_Click(
            object sender,
            EventArgs e)
        {
            NameColor =
                SelectColor(NameColor);
            MarkChanged();
        }

        private void BtnInfoColor_Click(
            object sender,
            EventArgs e)
        {
            InfoColor =
                SelectColor(InfoColor);
            MarkChanged();
        }

        private void BtnOutlineColor_Click(
            object sender,
            EventArgs e)
        {
            OutlineColor =
                SelectColor(OutlineColor);
            MarkChanged();
        }

        private Color SelectColor(Color current)
        {
            using (
                ColorDialog dialog =
                    new ColorDialog())
            {
                dialog.Color = current;
                dialog.FullOpen = true;

                if (dialog.ShowDialog() ==
                    DialogResult.OK)
                {
                    return dialog.Color;
                }
            }

            return current;
        }

        private void UpdateColorButton(
            Button button,
            Color color)
        {
            if (button == null)
                return;

            button.BackColor = color;

            int brightness =
                color.R +
                color.G +
                color.B;

            button.ForeColor =
                brightness > 380
                ? Color.Black
                : Color.White;

            button.Text =
                "#" +
                color.R.ToString("X2") +
                color.G.ToString("X2") +
                color.B.ToString("X2");
        }

        public EnemyStatusData GetEnemy(int index)
        {
            if (State == null ||
                State.Run == null)
                return null;

            EnsureEnemyCount(
                State.Run.Count);

            if (index < 0 ||
                index >= Enemies.Count)
                return null;

            return Enemies[index];
        }

        public XmlNode GetSettings(
            XmlDocument document)
        {
            XmlElement root =
                document.CreateElement(
                    "Settings");

            AddTextNode(
            document,
            root,
            "CurrentHighlightEnabled",
            CurrentHighlightEnabled.ToString());

            AddTextNode(
                document,
                root,
                "HighlightColor",
                HighlightColor.ToArgb().ToString());

            AddTextNode(
                document,
                root,
                "HighlightOpacity",
                HighlightOpacity.ToString());

            AddTextNode(
                document,
                root,
                "MultipleSplitsMode",
                MultipleSplitsMode.ToString());

            AddTextNode(
                document,
                root,
                "VisibleSplits",
                VisibleSplits.ToString());


            AddTextNode(
                document, root,
                "FontName",
                FontName);

            AddTextNode(
                document, root,
                "NameFontSize",
                FloatText(NameFontSize));

            AddTextNode(
                document, root,
                "InfoFontSize",
                FloatText(InfoFontSize));

            AddTextNode(
                document, root,
                "NameX",
                FloatText(NameX));

            AddTextNode(
                document, root,
                "LevelColumnX",
                FloatText(LevelColumnX));

            AddTextNode(
                document, root,
                "HPColumnX",
                FloatText(HPColumnX));

            AddTextNode(
                document, root,
                "IconSize",
                FloatText(IconSize));

            AddTextNode(
                document, root,
                "RowGap",
                FloatText(RowGap));

            AddTextNode(
                document, root,
                "OutlineEnabled",
                OutlineEnabled.ToString());

            AddTextNode(
                document, root,
                "OutlineWidth",
                FloatText(OutlineWidth));

            AddTextNode(
                document, root,
                "NameColor",
                NameColor.ToArgb().ToString());

            AddTextNode(
                document, root,
                "InfoColor",
                InfoColor.ToArgb().ToString());

            AddTextNode(
                document, root,
                "OutlineColor",
                OutlineColor.ToArgb().ToString());

            XmlElement enemiesNode =
                document.CreateElement(
                    "Enemies");

            for (
                int i = 0;
                i < Enemies.Count;
                i++)
            {
                XmlElement enemy =
                    document.CreateElement(
                        "Enemy");

                enemy.SetAttribute(
                    "Index",
                    i.ToString());

                AddTextNode(
                    document, enemy,
                    "Enemy1Name",
                    Enemies[i].Enemy1Name);

                AddTextNode(
                    document, enemy,
                    "Enemy1Level",
                    Enemies[i].Enemy1Level);

                AddTextNode(
                    document, enemy,
                    "Enemy1HP",
                    Enemies[i].Enemy1HP);

                AddTextNode(
                    document, enemy,
                    "ShowLevel1",
                    Enemies[i].ShowLevel1.ToString());

                AddTextNode(
                    document, enemy,
                    "ShowHP1",
                    Enemies[i].ShowHP1.ToString());

                AddTextNode(
                    document, enemy,
                    "Enemy2Name",
                    Enemies[i].Enemy2Name);

                AddTextNode(
                    document, enemy,
                    "Enemy2Level",
                    Enemies[i].Enemy2Level);

                AddTextNode(
                    document, enemy,
                    "Enemy2HP",
                    Enemies[i].Enemy2HP);

                AddTextNode(
                    document, enemy,
                    "ShowLevel2",
                    Enemies[i].ShowLevel2.ToString());

                AddTextNode(
                    document, enemy,
                    "ShowHP2",
                    Enemies[i].ShowHP2.ToString());

                AddTextNode(
                    document, enemy,
                    "IconPath",
                    Enemies[i].IconPath);

                enemiesNode.AppendChild(enemy);
            }

            root.AppendChild(enemiesNode);

            return root;
        }

        private string FloatText(float value)
        {
            return value.ToString(
                System.Globalization
                    .CultureInfo
                    .InvariantCulture);
        }

        private void AddTextNode(
            XmlDocument document,
            XmlElement parent,
            string name,
            string value)
        {
            XmlElement node =
                document.CreateElement(name);

            node.InnerText =
                value ?? "";

            parent.AppendChild(node);
        }

        public void SetSettings(
            XmlNode settings)
        {
            LoadingValues = true;

            CurrentHighlightEnabled =
                ReadBool(
                    settings,
                    "CurrentHighlightEnabled",
                    true);

            HighlightColor =
                ReadColor(
                    settings,
                    "HighlightColor",
                    Color.FromArgb(
                        51,
                        115,
                        244));

            HighlightOpacity =
                (int)ReadFloat(
                    settings,
                    "HighlightOpacity",
                    45);


            MultipleSplitsMode =
                ReadBool(
                    settings,
                    "MultipleSplitsMode",
                    false);

                VisibleSplits =
                    (int)ReadFloat(
                          settings,
                          "VisibleSplits",
                           3);

            FontName =
                ReadNode(
                    settings,
                    "FontName",
                    "Segoe UI");

            NameFontSize =
                ReadFloat(
                    settings,
                    "NameFontSize",
                    13);

            InfoFontSize =
                ReadFloat(
                    settings,
                    "InfoFontSize",
                    11);

            NameX =
                ReadFloat(
                    settings,
                    "NameX",
                    84);

            LevelColumnX =
                ReadFloat(
                    settings,
                    "LevelColumnX",
                    240);

            HPColumnX =
                ReadFloat(
                    settings,
                    "HPColumnX",
                    300);

            IconSize =
                ReadFloat(
                    settings,
                    "IconSize",
                    64);

            RowGap =
                ReadFloat(
                    settings,
                    "RowGap",
                    34);

            OutlineEnabled =
                ReadBool(
                    settings,
                    "OutlineEnabled",
                    true);

            OutlineWidth =
                ReadFloat(
                    settings,
                    "OutlineWidth",
                    2);

            NameColor =
                ReadColor(
                    settings,
                    "NameColor",
                    Color.White);

            InfoColor =
                ReadColor(
                    settings,
                    "InfoColor",
                    Color.White);

            OutlineColor =
                ReadColor(
                    settings,
                    "OutlineColor",
                    Color.Black);

            Enemies.Clear();

            if (State != null &&
                State.Run != null)
            {
                EnsureEnemyCount(
                    State.Run.Count);
            }

            XmlNodeList enemyNodes =
                settings.SelectNodes(
                    "Enemies/Enemy");

            if (enemyNodes != null)
            {
                foreach (
                    XmlNode enemy
                    in enemyNodes)
                {
                    int index;

                    if (!int.TryParse(
                        enemy.Attributes?[
                            "Index"]?.Value,
                        out index))
                        continue;

                    if (index < 0)
                        continue;

                    while (
                        Enemies.Count <= index)
                    {
                        Enemies.Add(
                            new EnemyStatusData());
                    }

                    Enemies[index].Enemy1Name =
                        ReadNode(
                            enemy,
                            "Enemy1Name",
                            "Enemy1");

                    Enemies[index].Enemy1Level =
                        ReadNode(
                            enemy,
                            "Enemy1Level",
                            "1");

                    Enemies[index].Enemy1HP =
                        ReadNode(
                            enemy,
                            "Enemy1HP",
                            "5000");

                    Enemies[index].ShowLevel1 =
                        ReadBool(
                            enemy,
                            "ShowLevel1",
                            true);

                    Enemies[index].ShowHP1 =
                        ReadBool(
                            enemy,
                            "ShowHP1",
                            true);

                    Enemies[index].Enemy2Name =
                        ReadNode(
                            enemy,
                            "Enemy2Name",
                            "");

                    Enemies[index].Enemy2Level =
                        ReadNode(
                            enemy,
                            "Enemy2Level",
                            "");

                    Enemies[index].Enemy2HP =
                        ReadNode(
                            enemy,
                            "Enemy2HP",
                            "");

                    Enemies[index].ShowLevel2 =
                        ReadBool(
                            enemy,
                            "ShowLevel2",
                            true);

                    Enemies[index].ShowHP2 =
                        ReadBool(
                            enemy,
                            "ShowHP2",
                            true);

                    Enemies[index].IconPath =
                        ReadNode(
                            enemy,
                            "IconPath",
                            "");
                }
            }

            LoadingValues = false;

            RefreshSegments();
        }

        private string ReadNode(
            XmlNode parent,
            string name,
            string defaultValue)
        {
            XmlNode node =
                parent.SelectSingleNode(name);

            return node == null
                ? defaultValue
                : node.InnerText;
        }

        private float ReadFloat(
            XmlNode parent,
            string name,
            float defaultValue)
        {
            float result;

            if (float.TryParse(
                ReadNode(
                    parent,
                    name,
                    ""),
                System.Globalization
                    .NumberStyles.Float,
                System.Globalization
                    .CultureInfo
                    .InvariantCulture,
                out result))
            {
                return result;
            }

            return defaultValue;
        }

        private bool ReadBool(
            XmlNode parent,
            string name,
            bool defaultValue)
        {
            bool result;

            if (bool.TryParse(
                ReadNode(
                    parent,
                    name,
                    ""),
                out result))
            {
                return result;
            }

            return defaultValue;
        }

        private Color ReadColor(
            XmlNode parent,
            string name,
            Color defaultValue)
        {
            int argb;

            if (int.TryParse(
                ReadNode(
                    parent,
                    name,
                    ""),
                out argb))
            {
                return Color.FromArgb(argb);
            }

            return defaultValue;
        }

        private string GetShortIconPath(
            string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return "";

            try
            {
                string fileName =
                    Path.GetFileName(fullPath);

                string directory =
                    Path.GetDirectoryName(fullPath);

                if (string.IsNullOrWhiteSpace(directory))
                    return fileName;

                string parentFolder =
                    new DirectoryInfo(directory).Name;

                return parentFolder +
                    "\\" +
                    fileName;
            }
            catch
            {
                return fullPath;
            }
        }

        private void EnemyDisplayChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            int index =
                cmbSegment.SelectedIndex;

            if (index < 0 ||
                index >= Enemies.Count)
                return;

            Enemies[index].ShowLevel1 =
                chkShowLevel1.Checked;

            Enemies[index].ShowHP1 =
                chkShowHP1.Checked;

            Enemies[index].ShowLevel2 =
                chkShowLevel2.Checked;

            Enemies[index].ShowHP2 =
                chkShowHP2.Checked;

            MarkChanged();
        }

    }
}