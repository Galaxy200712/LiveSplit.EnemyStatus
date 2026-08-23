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
    public class EnemyData
    {
        public string Name { get; set; }
        public string Level { get; set; }
        public string HP { get; set; }

        public List<string> Comments { get; set; }

        public EnemyData()
        {
            Name = "";
            Level = "";
            HP = "";

            Comments =
                new List<string>();

            // 最初からコメント1を用意
            Comments.Add("");
        }
        public void AddComment()
        {
            Comments.Add("");
        }
    }

    public class EnemyStatusData
    {
        
        public string IconPath { get; set; }

        public List<DisplayRowData> DisplayRows { get; set; }


        public List<EnemyData> Enemies { get; set; }

        
        public EnemyStatusData()
        {
            
            Enemies =
                new List<EnemyData>();

            Enemies.Add(
                new EnemyData());

            DisplayRows =
                new List<DisplayRowData>();

            DisplayRows.Add(
                new DisplayRowData());

            DisplayRows.Add(
                new DisplayRowData());

            DisplayRows.Add(
                new DisplayRowData());

            DisplayRows.Add(
                new DisplayRowData());


            IconPath = "";
        }

        public void AddEnemy()
        {
            Enemies.Add(
                new EnemyData());
        }

    }

    public class DisplayRowData
    {
        public int EnemyIndex { get; set; }
        public string DisplayType { get; set; }

        public int CommentIndex { get; set; }

        public DisplayRowData()
        {
            EnemyIndex = 0;
            DisplayType = "Name";
            CommentIndex = 0;
        }
    }

    public class EnemyStatusSettings : UserControl
    {
        private readonly LiveSplitState State;

        private ComboBox cmbSegment;
        private ComboBox cmbFont;

        private ComboBox cmbDisplayMode;
        private NumericUpDown numVisibleSplits;

        private ComboBox cmbEnemy;
        private ComboBox cmbRow1Display;
        private ComboBox cmbRow2Display;
        private ComboBox cmbRow3Display;
        private ComboBox cmbRow4Display;

        private ComboBox cmbRow1Enemy;
        private ComboBox cmbRow2Enemy;
        private ComboBox cmbRow3Enemy;
        private ComboBox cmbRow4Enemy;
        private ComboBox cmbComment;

        private ComboBox cmbRow1Comment;
        private ComboBox cmbRow2Comment;
        private ComboBox cmbRow3Comment;
        private ComboBox cmbRow4Comment;

        private Button btnAddEnemy;
        private Button btnAddComment;

        private CheckBox chkCurrentHighlight;
        private Button btnHighlightColor;
        private NumericUpDown numHighlightOpacity;

        private Color highlightColor =
            Color.FromArgb(51, 115, 244);

        private TextBox txtEnemyName;
        private TextBox txtEnemyLevel;
        private TextBox txtEnemyHP;
        private TextBox txtEnemyComment;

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

            // Row 1 Display
            AddLabel(
                "Row 1",
                labelX,
                row);

            
            AddLabel(
                "Enemy",
                labelX +90,
                row);

            
            AddLabel(
                "Contents",
                labelX +250,
                row);

            row += 20;

            // Row1 Enemy

            cmbRow1Enemy =
                new ComboBox();

            cmbRow1Enemy.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow1Enemy.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbRow1Enemy.Size =
                new Size(
                    130,
                    24);

            // Enemy候補をまとめているメソッドに引数を渡して呼び出す
            cmbRow1Enemy.SelectedIndexChanged +=
                RowEnemy_SelectedIndexChanged;

            Controls.Add(
                cmbRow1Enemy);

            cmbRow1Display =
                new ComboBox();

            cmbRow1Display.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow1Display.Location =
                new Point(
                    inputX + 180,
                    row - 3);

            cmbRow1Display.Size =
                new Size(
                    130,
                    24);

            // 要素をまとめているメソッドに引数を渡して呼び出す
            AddDisplayTypes(
                cmbRow1Display);

            cmbRow1Display.SelectedIndex = 0;

            cmbRow1Display.SelectedIndexChanged +=
                CmbRow1Display_SelectedIndexChanged;

            Controls.Add(
                cmbRow1Display);

            row += 30;

            // Row1 Comment
            AddLabel(
                "Comment_No.",
                labelX + 90,
                row);

            cmbRow1Comment =
                new ComboBox();

            cmbRow1Comment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow1Comment.Location =
                new Point(
                    inputX + 110,
                    row - 3);

            cmbRow1Comment.Size =
                new Size(
                    100,
                    24);

            cmbRow1Comment.SelectedIndexChanged +=
                RowComment_SelectedIndexChanged;

            cmbRow1Comment.Enabled = false;

            Controls.Add(
                cmbRow1Comment);

            row += 40;

            // Row 2 Display
            AddLabel(
                "Row 2",
                labelX,
                row);


            AddLabel(
                "Enemy",
                labelX + 90,
                row);


            AddLabel(
                "Contents",
                labelX + 250,
                row);

            row += 20;

            // Row2 Enemy

            cmbRow2Enemy =
                new ComboBox();

            cmbRow2Enemy.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow2Enemy.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbRow2Enemy.Size =
                new Size(
                    130,
                    24);

            // Enemy候補をまとめているメソッドに引数を渡して呼び出す
            cmbRow2Enemy.SelectedIndexChanged +=
                RowEnemy_SelectedIndexChanged;

            Controls.Add(
                cmbRow2Enemy);

            
            cmbRow2Display =
                new ComboBox();

            cmbRow2Display.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow2Display.Location =
                new Point(
                    inputX + 180,
                    row - 3);

            cmbRow2Display.Size =
                new Size(
                    130,
                    24);

            // 要素をまとめているメソッドに引数を渡して呼び出す
            AddDisplayTypes(
                cmbRow2Display);

            cmbRow2Display.SelectedIndex = 0;

            cmbRow2Display.SelectedIndexChanged +=
                CmbRow2Display_SelectedIndexChanged;

            Controls.Add(
                cmbRow2Display);

            row += 30;

            // Row2 Comment
            AddLabel(
                "Comment_No.",
                labelX + 90,
                row);

            cmbRow2Comment =
                new ComboBox();

            cmbRow2Comment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow2Comment.Location =
                new Point(
                    inputX + 110,
                    row - 3);

            cmbRow2Comment.Size =
                new Size(
                    100,
                    24);

            cmbRow2Comment.SelectedIndexChanged +=
                RowComment_SelectedIndexChanged;

            cmbRow2Comment.Enabled = false;

            Controls.Add(
                cmbRow2Comment);

            row += 40;

            // Row 3 Display
            AddLabel(
                "Row 3",
                labelX,
                row);


            AddLabel(
                "Enemy",
                labelX + 90,
                row);


            AddLabel(
                "Contents",
                labelX + 250,
                row);

            row += 20;

            // Row3 Enemy

            cmbRow3Enemy =
                new ComboBox();

            cmbRow3Enemy.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow3Enemy.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbRow3Enemy.Size =
                new Size(
                    130,
                    24);

            // Enemy候補をまとめているメソッドに引数を渡して呼び出す
            cmbRow3Enemy.SelectedIndexChanged +=
                RowEnemy_SelectedIndexChanged;

            Controls.Add(
                cmbRow3Enemy);

            cmbRow3Display =
                new ComboBox();

            cmbRow3Display.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow3Display.Location =
                new Point(
                    inputX + 180,
                    row - 3);

            cmbRow3Display.Size =
                new Size(
                    130,
                    24);

            // 要素をまとめているメソッドに引数を渡して呼び出す
            AddDisplayTypes(
                cmbRow3Display);

            cmbRow3Display.SelectedIndex = 0;

            cmbRow3Display.SelectedIndexChanged +=
                CmbRow3Display_SelectedIndexChanged;

            Controls.Add(
                cmbRow3Display);

            row += 30;

            // Row3 Comment
            AddLabel(
                "Comment_No.",
                labelX + 90,
                row);

            cmbRow3Comment =
                new ComboBox();

            cmbRow3Comment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow3Comment.Location =
                new Point(
                    inputX + 110,
                    row - 3);

            cmbRow3Comment.Size =
                new Size(
                    100,
                    24);

            cmbRow3Comment.SelectedIndexChanged +=
                RowComment_SelectedIndexChanged;

            cmbRow3Comment.Enabled = false;

            Controls.Add(
                cmbRow3Comment);

            row += 40;

            // Row 4 Display
            AddLabel(
                "Row 4",
                labelX,
                row);


            AddLabel(
                "Enemy",
                labelX + 90,
                row);


            AddLabel(
                "Contents",
                labelX + 250,
                row);

            row += 20;

            // Row4 Enemy

            cmbRow4Enemy =
                new ComboBox();

            cmbRow4Enemy.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow4Enemy.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbRow4Enemy.Size =
                new Size(
                    130,
                    24);

            // Enemy候補をまとめているメソッドに引数を渡して呼び出す
            cmbRow4Enemy.SelectedIndexChanged +=
                RowEnemy_SelectedIndexChanged;

            Controls.Add(
                cmbRow4Enemy);

            cmbRow4Display =
                new ComboBox();

            cmbRow4Display.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow4Display.Location =
                new Point(
                    inputX + 180,
                    row - 3);

            cmbRow4Display.Size =
                new Size(
                    130,
                    24);

            // 要素をまとめているメソッドに引数を渡して呼び出す
            AddDisplayTypes(
                cmbRow4Display);

            cmbRow4Display.SelectedIndex = 0;

            cmbRow4Display.SelectedIndexChanged +=
                CmbRow4Display_SelectedIndexChanged;

            Controls.Add(
                cmbRow4Display);

            row += 30;

            // Row4 Comment
            AddLabel(
                "Comment_No.",
                labelX + 90,
                row);

            cmbRow4Comment =
                new ComboBox();

            cmbRow4Comment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRow4Comment.Location =
                new Point(
                    inputX + 110,
                    row - 3);

            cmbRow4Comment.Size =
                new Size(
                    100,
                    24);

            cmbRow4Comment.SelectedIndexChanged +=
                RowComment_SelectedIndexChanged;

            cmbRow4Comment.Enabled = false;

            Controls.Add(
                cmbRow4Comment);

            row += 40;

            // =========================
            // Data
            // =========================

            Label dataHeader =
                new Label();

            dataHeader.AutoSize = true;

            dataHeader.Location =
                new Point(
                    labelX,
                    row);

            dataHeader.Text =
                "Data";

            dataHeader.Font =
                new Font(
                    dataHeader.Font,
                    FontStyle.Bold);

            Controls.Add(
                dataHeader);

            row += 35;

            // Enemy Select
            AddLabel(
                "Enemy Select",
                labelX,
                row);

            cmbEnemy =
                new ComboBox();

            cmbEnemy.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbEnemy.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbEnemy.Size =
                new Size(
                    170,
                    24);

            cmbEnemy.SelectedIndexChanged +=
                CmbEnemy_SelectedIndexChanged;

            Controls.Add(
                cmbEnemy);

            btnAddEnemy =
                 new Button();

            btnAddEnemy.Location =
                new Point(
                    inputX + 200,
                    row - 3);

            btnAddEnemy.Size =
                new Size(
                    80,
                    24);

            btnAddEnemy.Text =
                "Add Enemy";

            btnAddEnemy.Click +=
                BtnAddEnemy_Click;

            Controls.Add(
                btnAddEnemy);

            row += 40;

            // Enemy Data
            AddLabel(
                "Name",
                labelX,
                row);

            txtEnemyName =
                AddTextBox(
                    inputX + 20,
                    row - 3,
                    170);

            txtEnemyName.TextChanged +=
                ValueChanged;

            row += gap;


            AddLabel(
                "Lv.",
                labelX + 90,
                row);

            txtEnemyLevel =
                AddTextBox(
                    inputX + 50,
                    row - 3,
                    30);

            txtEnemyLevel.TextChanged +=
                ValueChanged;

            AddLabel(
                "HP",
                labelX + 180,
                row);

            txtEnemyHP =
                AddTextBox(
                    inputX + 140,
                    row - 3,
                    90);

            txtEnemyHP.TextChanged +=
                ValueChanged;

            row += gap;


            // Comment
            AddLabel(
                "Comment",
                labelX,
                row);

            cmbComment =
                new ComboBox();

            cmbComment.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbComment.Location =
                new Point(
                    inputX + 20,
                    row - 3);

            cmbComment.Size =
                new Size(
                    100,
                    24);

            cmbComment.SelectedIndexChanged +=
                CmbComment_SelectedIndexChanged;

            Controls.Add(
                cmbComment);


            btnAddComment =
                new Button();

            btnAddComment.Location =
                new Point(
                    inputX + 130,
                    row - 3);

            btnAddComment.Size =
                new Size(
                    100,
                    24);

            btnAddComment.Text =
                "Add Comment";

            btnAddComment.Click +=
                BtnAddComment_Click;

            Controls.Add(
                btnAddComment);

            row += gap;


            // Comment入力欄
            txtEnemyComment =
                AddTextBox(
                    inputX + 20,
                    row - 3,
                    280);

            txtEnemyComment.TextChanged +=
                ValueChanged;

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

            SyncSegmentData();

            cmbSegment.Items.Clear();

            if (State == null ||
                State.Run == null)
                return;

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

            RefreshEnemyList();

            RefreshRowEnemyList(cmbRow1Enemy);
            RefreshRowEnemyList(cmbRow2Enemy);
            RefreshRowEnemyList(cmbRow3Enemy);
            RefreshRowEnemyList(cmbRow4Enemy);

            if (Enemies[index].DisplayRows != null &&
                    Enemies[index].DisplayRows.Count >= 4)
            {
                // =========================
                // Row 1
                // =========================

                cmbRow1Display.SelectedItem =
                    Enemies[index].DisplayRows[0].DisplayType;

                cmbRow1Enemy.SelectedIndex =
                    Enemies[index].DisplayRows[0].EnemyIndex;

                RefreshRowCommentList(
                    cmbRow1Comment,
                    cmbRow1Enemy);

                int row1CommentIndex =
                    Enemies[index]
                        .DisplayRows[0]
                        .CommentIndex;

                if (row1CommentIndex >= 0 &&
                    row1CommentIndex <
                    cmbRow1Comment.Items.Count)
                {
                    cmbRow1Comment.SelectedIndex =
                        row1CommentIndex;
                }

                cmbRow1Comment.Enabled =
                    cmbRow1Display.Text == "Comment";


                // =========================
                // Row 2
                // =========================

                cmbRow2Display.SelectedItem =
                    Enemies[index].DisplayRows[1].DisplayType;

                cmbRow2Enemy.SelectedIndex =
                    Enemies[index].DisplayRows[1].EnemyIndex;

                RefreshRowCommentList(
                    cmbRow2Comment,
                    cmbRow2Enemy);

                int row2CommentIndex =
                    Enemies[index]
                        .DisplayRows[1]
                        .CommentIndex;

                if (row2CommentIndex >= 0 &&
                    row2CommentIndex <
                    cmbRow2Comment.Items.Count)
                {
                    cmbRow2Comment.SelectedIndex =
                        row2CommentIndex;
                }

                cmbRow2Comment.Enabled =
                    cmbRow2Display.Text == "Comment";


                // =========================
                // Row 3
                // =========================

                cmbRow3Display.SelectedItem =
                    Enemies[index].DisplayRows[2].DisplayType;

                cmbRow3Enemy.SelectedIndex =
                    Enemies[index].DisplayRows[2].EnemyIndex;

                RefreshRowCommentList(
                    cmbRow3Comment,
                    cmbRow3Enemy);

                int row3CommentIndex =
                    Enemies[index]
                        .DisplayRows[2]
                        .CommentIndex;

                if (row3CommentIndex >= 0 &&
                    row3CommentIndex <
                    cmbRow3Comment.Items.Count)
                {
                    cmbRow3Comment.SelectedIndex =
                        row3CommentIndex;
                }

                cmbRow3Comment.Enabled =
                    cmbRow3Display.Text == "Comment";


                // =========================
                // Row 4
                // =========================

                cmbRow4Display.SelectedItem =
                    Enemies[index].DisplayRows[3].DisplayType;

                cmbRow4Enemy.SelectedIndex =
                    Enemies[index].DisplayRows[3].EnemyIndex;

                RefreshRowCommentList(
                    cmbRow4Comment,
                    cmbRow4Enemy);

                int row4CommentIndex =
                    Enemies[index]
                        .DisplayRows[3]
                        .CommentIndex;

                if (row4CommentIndex >= 0 &&
                    row4CommentIndex <
                    cmbRow4Comment.Items.Count)
                {
                    cmbRow4Comment.SelectedIndex =
                        row4CommentIndex;
                }

                cmbRow4Comment.Enabled =
                    cmbRow4Display.Text == "Comment";
            }

            
            txtIconPath.Text =
                GetShortIconPath(
                    Enemies[index].IconPath);

            LoadingValues = false;

            LoadSelectedEnemy();
        }

        private void RefreshEnemyList()
        {
            cmbEnemy.Items.Clear();

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null)
                return;

            for (int i = 0;
                 i < data.Enemies.Count;
                 i++)
            {
                string name =
                    data.Enemies[i].Name;

                if (string.IsNullOrWhiteSpace(name))
                {
                    name =
                        "Enemy " +
                        (i + 1).ToString();
                }

                cmbEnemy.Items.Add(
                    name);
            }

            // 最初のEnemyを初期選択
            if (cmbEnemy.Items.Count > 0)
            {
                cmbEnemy.SelectedIndex = 0;
            }
        }

        private void ValueChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            int enemyIndex =
                cmbEnemy.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
             data.Enemies[enemyIndex];

            if (enemy.Comments == null)
            {
                enemy.Comments =
                    new List<string>();
            }

            if (enemy.Comments.Count == 0)
            {
                enemy.Comments.Add("");
            }

            enemy.Name =
                txtEnemyName.Text;

            enemy.Level =
                txtEnemyLevel.Text;

            enemy.HP =
                txtEnemyHP.Text;

            if (sender == txtEnemyName)
            {
                RefreshEnemyListKeepSelection();
            }

            // Enemy名を変更した場合、
            // Row側のEnemy表示名も更新
            if (sender == txtEnemyName)
            {
                RefreshRowEnemyListKeepSelection(
                    cmbRow1Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow2Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow3Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow4Enemy);
            }

            int commentIndex =
                cmbComment.SelectedIndex;

            if (commentIndex >= 0 &&
                commentIndex < enemy.Comments.Count)
            {
                enemy.Comments[commentIndex] =
                    txtEnemyComment.Text;
            }

            // 各Rowが現在のEnemyを選択している場合、
            // Comment一覧を更新
            if (cmbRow1Enemy.SelectedIndex ==
                enemyIndex)
            {
                RefreshRowCommentList(
                    cmbRow1Comment,
                    cmbRow1Enemy);
            }

            if (cmbRow2Enemy.SelectedIndex ==
                enemyIndex)
            {
                RefreshRowCommentList(
                    cmbRow2Comment,
                    cmbRow2Enemy);
            }

            if (cmbRow3Enemy.SelectedIndex ==
                enemyIndex)
            {
                RefreshRowCommentList(
                    cmbRow3Comment,
                    cmbRow3Enemy);
            }

            if (cmbRow4Enemy.SelectedIndex ==
                enemyIndex)
            {
                RefreshRowCommentList(
                    cmbRow4Comment,
                    cmbRow4Enemy);
            }

            if (sender == txtEnemyName)
            {
                RefreshEnemyListKeepSelection();

                RefreshRowEnemyListKeepSelection(
                    cmbRow1Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow2Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow3Enemy);

                RefreshRowEnemyListKeepSelection(
                    cmbRow4Enemy);
            }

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
            SyncSegmentData();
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

                XmlElement enemyListNode =
                document.CreateElement(
                    "EnemyList");

                for (int j = 0;
                     j < Enemies[i].Enemies.Count;
                     j++)
                {
                    EnemyData enemyData =
                        Enemies[i].Enemies[j];

                    XmlElement enemyDataNode =
                        document.CreateElement(
                            "EnemyData");

                    enemyDataNode.SetAttribute(
                        "Index",
                        j.ToString());

                    AddTextNode(
                        document,
                        enemyDataNode,
                        "Name",
                        enemyData.Name);

                    AddTextNode(
                        document,
                        enemyDataNode,
                        "Level",
                        enemyData.Level);

                    AddTextNode(
                        document,
                        enemyDataNode,
                        "HP",
                        enemyData.HP);


                    // Comments
                    XmlElement commentsNode =
                        document.CreateElement(
                            "Comments");

                    for (int k = 0;
                         k < enemyData.Comments.Count;
                         k++)
                    {
                        XmlElement commentNode =
                            document.CreateElement(
                                "Comment");

                        commentNode.SetAttribute(
                            "Index",
                            k.ToString());

                        commentNode.InnerText =
                            enemyData.Comments[k] ?? "";

                        commentsNode.AppendChild(
                            commentNode);
                    }

                    enemyDataNode.AppendChild(
                        commentsNode);

                    enemyListNode.AppendChild(
                        enemyDataNode);
                }

                // EnemyListをEnemyに追加
                enemy.AppendChild(
                    enemyListNode);


                // =========================
                // DisplayRows
                // =========================

                XmlElement displayRowsNode =
                    document.CreateElement(
                        "DisplayRows");

                for (int j = 0;
                     j < Enemies[i].DisplayRows.Count;
                     j++)
                {
                    DisplayRowData rowData =
                        Enemies[i].DisplayRows[j];

                    XmlElement rowNode =
                        document.CreateElement(
                            "Row");

                    rowNode.SetAttribute(
                        "Index",
                        j.ToString());

                    AddTextNode(
                        document,
                        rowNode,
                        "DisplayType",
                        rowData.DisplayType);

                    AddTextNode(
                        document,
                        rowNode,
                        "EnemyIndex",
                        rowData.EnemyIndex.ToString());

                    AddTextNode(
                        document,
                        rowNode,
                        "CommentIndex",
                        rowData.CommentIndex.ToString());

                    displayRowsNode.AppendChild(
                        rowNode);
                }

                enemy.AppendChild(
                    displayRowsNode);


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

                    // =========================
                    // EnemyList
                    // =========================

                    XmlNodeList enemyDataNodes =
                        enemy.SelectNodes(
                            "EnemyList/EnemyData");

                    if (enemyDataNodes != null &&
                        enemyDataNodes.Count > 0)
                    {
                        // デフォルトで作られているEnemyを一度消す
                        Enemies[index].Enemies.Clear();

                        foreach (
                            XmlNode enemyDataNode
                            in enemyDataNodes)
                        {
                            int enemyIndex;

                            if (!int.TryParse(
                                enemyDataNode.Attributes?[
                                    "Index"]?.Value,
                                out enemyIndex))
                                continue;

                            if (enemyIndex < 0)
                                continue;

                            // IndexまでEnemyDataを用意
                            while (
                                Enemies[index].Enemies.Count <=
                                enemyIndex)
                            {
                                Enemies[index].Enemies.Add(
                                    new EnemyData());
                            }

                            EnemyData enemyData =
                                Enemies[index]
                                    .Enemies[enemyIndex];

                            enemyData.Name =
                                ReadNode(
                                    enemyDataNode,
                                    "Name",
                                    "");

                            enemyData.Level =
                                ReadNode(
                                    enemyDataNode,
                                    "Level",
                                    "");

                            enemyData.HP =
                                ReadNode(
                                    enemyDataNode,
                                    "HP",
                                    "");


                            // =========================
                            // Comments
                            // =========================

                            XmlNodeList commentNodes =
                                enemyDataNode.SelectNodes(
                                    "Comments/Comment");

                            enemyData.Comments.Clear();

                            if (commentNodes != null)
                            {
                                foreach (
                                    XmlNode commentNode
                                    in commentNodes)
                                {
                                    enemyData.Comments.Add(
                                        commentNode.InnerText ?? "");
                                }
                            }

                            // Commentは最低1個保証
                            if (enemyData.Comments.Count == 0)
                            {
                                enemyData.Comments.Add("");
                            }
                        }
                    }


                    // =========================
                    // DisplayRows
                    // =========================

                    XmlNodeList rowNodes =
                        enemy.SelectNodes(
                            "DisplayRows/Row");

                    if (rowNodes != null &&
                        rowNodes.Count > 0)
                    {
                        Enemies[index].DisplayRows.Clear();

                        foreach (
                            XmlNode rowNode
                            in rowNodes)
                        {
                            int rowIndex;

                            if (!int.TryParse(
                                rowNode.Attributes?[
                                    "Index"]?.Value,
                                out rowIndex))
                                continue;

                            if (rowIndex < 0)
                                continue;

                            while (
                                Enemies[index].DisplayRows.Count <=
                                rowIndex)
                            {
                                Enemies[index].DisplayRows.Add(
                                    new DisplayRowData());
                            }

                            DisplayRowData rowData =
                                Enemies[index]
                                    .DisplayRows[rowIndex];

                            rowData.DisplayType =
                                ReadNode(
                                    rowNode,
                                    "DisplayType",
                                    "Name");

                            int enemyIndex;

                            if (int.TryParse(
                                ReadNode(
                                    rowNode,
                                    "EnemyIndex",
                                    "0"),
                                out enemyIndex))
                            {
                                rowData.EnemyIndex =
                                    enemyIndex;
                            }

                            int commentIndex;

                            if (int.TryParse(
                                ReadNode(
                                    rowNode,
                                    "CommentIndex",
                                    "0"),
                                out commentIndex))
                            {
                                rowData.CommentIndex =
                                    commentIndex;
                            }
                        }
                    }


                    // Rowは最低4個保証
                    while (
                        Enemies[index].DisplayRows.Count < 4)
                    {
                        Enemies[index].DisplayRows.Add(
                            new DisplayRowData());
                    }


                    // =========================
                    // その他
                    // =========================

                    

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

            MarkChanged();
        }

        private void CmbEnemy_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            LoadSelectedEnemy();
        }

        private void LoadSelectedEnemy()
        {
            int segmentIndex =
                cmbSegment.SelectedIndex;

            int enemyIndex =
                cmbEnemy.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
                data.Enemies[enemyIndex];

            if (enemy.Comments == null)
            {
                enemy.Comments =
                    new List<string>();
            }

            if (enemy.Comments.Count == 0)
            {
                enemy.Comments.Add("");
            }

            LoadingValues = true;

            txtEnemyName.Text =
                enemy.Name;

            txtEnemyLevel.Text =
                enemy.Level;

            txtEnemyHP.Text =
                enemy.HP;

            RefreshCommentList();

            if (cmbComment.Items.Count > 0)
            {
                cmbComment.SelectedIndex = 0;

                txtEnemyComment.Text =
                    enemy.Comments[0];
            }
            else
            {
                txtEnemyComment.Text = "";
            }
            LoadingValues = false;
        }

        private void CmbRow1Display_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            cmbRow1Comment.Enabled =
                cmbRow1Display.Text == "Comment";

            if (cmbRow1Comment.Enabled)
            {
                RefreshRowCommentList(
                    cmbRow1Comment,
                    cmbRow1Enemy);
            }

            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                Enemies[segmentIndex].DisplayRows.Count < 1)
                return;

            Enemies[segmentIndex]
                .DisplayRows[0]
                .DisplayType =
                    cmbRow1Display.Text;

            MarkChanged();
        }

        private void CmbRow2Display_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            cmbRow2Comment.Enabled =
                cmbRow2Display.Text == "Comment";

            if (cmbRow2Comment.Enabled)
            {
                RefreshRowCommentList(
                    cmbRow2Comment,
                    cmbRow2Enemy);
            }

            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                Enemies[segmentIndex].DisplayRows.Count < 2)
                return;

            Enemies[segmentIndex]
                .DisplayRows[1]
                .DisplayType =
                    cmbRow2Display.Text;

            MarkChanged();
        }

        private void CmbRow3Display_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            cmbRow3Comment.Enabled =
                cmbRow3Display.Text == "Comment";

            if (cmbRow3Comment.Enabled)
            {
                RefreshRowCommentList(
                    cmbRow3Comment,
                    cmbRow3Enemy);
            }

            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                Enemies[segmentIndex].DisplayRows.Count < 3)
                return;

            Enemies[segmentIndex]
                .DisplayRows[2]
                .DisplayType =
                    cmbRow3Display.Text;

            MarkChanged();
        }

        private void CmbRow4Display_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            cmbRow4Comment.Enabled =
                cmbRow4Display.Text == "Comment";

            if (cmbRow4Comment.Enabled)
            {
                RefreshRowCommentList(
                    cmbRow4Comment,
                    cmbRow4Enemy);
            }

            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                Enemies[segmentIndex].DisplayRows.Count < 4)
                return;

            Enemies[segmentIndex]
                .DisplayRows[3]
                .DisplayType =
                    cmbRow4Display.Text;

            MarkChanged();
        }

        // Enemy候補を入れるメソッド
        
        private void RowEnemy_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            ComboBox comboBox =
                sender as ComboBox;

            if (comboBox == null)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            int rowIndex;

            if (comboBox == cmbRow1Enemy)
                rowIndex = 0;
            else if (comboBox == cmbRow2Enemy)
                rowIndex = 1;
            else if (comboBox == cmbRow3Enemy)
                rowIndex = 2;
            else if (comboBox == cmbRow4Enemy)
                rowIndex = 3;
            else
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                rowIndex >= Enemies[segmentIndex].DisplayRows.Count)
                return;

            Enemies[segmentIndex]
                .DisplayRows[rowIndex]
                .EnemyIndex =
                    comboBox.SelectedIndex;

            if (rowIndex == 0)
            {
                RefreshRowCommentList(
                    cmbRow1Comment,
                    cmbRow1Enemy);
            }
            else if (rowIndex == 1)
            {
                RefreshRowCommentList(
                    cmbRow2Comment,
                    cmbRow2Enemy);
            }
            else if (rowIndex == 2)
            {
                RefreshRowCommentList(
                    cmbRow3Comment,
                    cmbRow3Enemy);
            }
            else if (rowIndex == 3)
            {
                RefreshRowCommentList(
                    cmbRow4Comment,
                    cmbRow4Enemy);
            }

            MarkChanged();
        }


        private void RefreshRowEnemyList(
             ComboBox comboBox)
        {
            comboBox.Items.Clear();

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null)
                return;

            for (int i = 0;
                 i < data.Enemies.Count;
                 i++)
            {
                string name =
                    data.Enemies[i].Name;

                if (string.IsNullOrWhiteSpace(name))
                {
                    name =
                        "Enemy " +
                        (i + 1).ToString();
                }

                comboBox.Items.Add(
                    name);
            }

            if (comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }
        }

        private void BtnAddEnemy_Click(
            object sender,
            EventArgs e)
        {
            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            data.AddEnemy();

            RefreshEnemyList();

            RefreshRowEnemyList(
                cmbRow1Enemy);

            RefreshRowEnemyList(
                cmbRow2Enemy);

            RefreshRowEnemyList(
                cmbRow3Enemy);

            RefreshRowEnemyList(
                cmbRow4Enemy);

            cmbEnemy.SelectedIndex =
                data.Enemies.Count - 1;

            MarkChanged();
        }

        private void RefreshEnemyListKeepSelection()
        {
            int previousIndex =
                cmbEnemy.SelectedIndex;

            cmbEnemy.Items.Clear();

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null)
                return;

            for (int i = 0;
                 i < data.Enemies.Count;
                 i++)
            {
                string name =
                    data.Enemies[i].Name;

                if (string.IsNullOrWhiteSpace(name))
                {
                    name =
                        "Enemy " +
                        (i + 1).ToString();
                }

                cmbEnemy.Items.Add(
                    name);
            }

            if (previousIndex >= 0 &&
                previousIndex < cmbEnemy.Items.Count)
            {
                cmbEnemy.SelectedIndex =
                    previousIndex;
            }
            else if (cmbEnemy.Items.Count > 0)
            {
                cmbEnemy.SelectedIndex = 0;
            }
        }

        // コメント追加
        private void BtnAddComment_Click(
            object sender,
            EventArgs e)
        {
            int segmentIndex =
                cmbSegment.SelectedIndex;

            int enemyIndex =
                cmbEnemy.SelectedIndex;

            int commentIndex =
                cmbComment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
                data.Enemies[enemyIndex];

            // 現在編集中のCommentを先に保存
            if (enemy.Comments != null &&
                commentIndex >= 0 &&
                commentIndex < enemy.Comments.Count)
            {
                enemy.Comments[commentIndex] =
                    txtEnemyComment.Text;
            }

            // 新しいCommentを追加
            enemy.AddComment();

            LoadingValues = true;

            RefreshCommentList();

            // 追加したCommentを選択
            cmbComment.SelectedIndex =
                enemy.Comments.Count - 1;

            txtEnemyComment.Text =
                enemy.Comments[
                    enemy.Comments.Count - 1];

            LoadingValues = false;

            // Row1がこのEnemyを選択している場合、
            // Row1のComment一覧も更新
            if (cmbRow1Enemy.SelectedIndex ==
                enemyIndex)
            {
                RefreshRowCommentList(
                    cmbRow1Comment,
                    cmbRow1Enemy);
            }

            MarkChanged();
        }

        private void RefreshCommentList()
        {
            cmbComment.Items.Clear();

            int segmentIndex =
                cmbSegment.SelectedIndex;

            int enemyIndex =
                cmbEnemy.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
                data.Enemies[enemyIndex];

            if (enemy.Comments == null)
                return;

            for (int i = 0;
                 i < enemy.Comments.Count;
                 i++)
            {
                cmbComment.Items.Add(
                    "Comment " +
                    (i + 1).ToString());
            }

            if (cmbComment.Items.Count > 0)
            {
                cmbComment.SelectedIndex = 0;
            }
        }
        private void RefreshRowCommentList(
            ComboBox commentComboBox,
            ComboBox enemyComboBox)
        {
            int previousIndex =
                commentComboBox.SelectedIndex;

            commentComboBox.Items.Clear();

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            int enemyIndex =
                enemyComboBox.SelectedIndex;

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
                data.Enemies[enemyIndex];

            if (enemy.Comments == null)
                return;

            for (int i = 0;
                 i < enemy.Comments.Count;
                 i++)
            {
                commentComboBox.Items.Add(
                    "Comment " +
                    (i + 1).ToString());
            }

            if (commentComboBox.Items.Count > 0)
            {
                if (previousIndex >= 0 &&
                    previousIndex <
                    commentComboBox.Items.Count)
                {
                    commentComboBox.SelectedIndex =
                        previousIndex;
                }
                else
                {
                    commentComboBox.SelectedIndex = 0;
                }
            }
        }

        private void CmbComment_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            int enemyIndex =
                cmbEnemy.SelectedIndex;

            int commentIndex =
                cmbComment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            EnemyStatusData data =
                Enemies[segmentIndex];

            if (data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
                return;

            EnemyData enemy =
                data.Enemies[enemyIndex];

            if (enemy.Comments == null ||
                commentIndex < 0 ||
                commentIndex >= enemy.Comments.Count)
                return;

            LoadingValues = true;

            txtEnemyComment.Text =
                enemy.Comments[commentIndex];

            LoadingValues = false;
        }

        private void RowComment_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (LoadingValues)
                return;

            ComboBox comboBox =
                sender as ComboBox;

            if (comboBox == null)
                return;

            int segmentIndex =
                cmbSegment.SelectedIndex;

            if (segmentIndex < 0 ||
                segmentIndex >= Enemies.Count)
                return;

            int rowIndex;

            if (comboBox == cmbRow1Comment)
                rowIndex = 0;
            else if (comboBox == cmbRow2Comment)
                rowIndex = 1;
            else if (comboBox == cmbRow3Comment)
                rowIndex = 2;
            else if (comboBox == cmbRow4Comment)
                rowIndex = 3;
            else
                return;

            if (Enemies[segmentIndex].DisplayRows == null ||
                rowIndex >= Enemies[segmentIndex].DisplayRows.Count)
                return;

            Enemies[segmentIndex]
                .DisplayRows[rowIndex]
                .CommentIndex =
                    comboBox.SelectedIndex;

            MarkChanged();
        }

        private void RefreshRowEnemyListKeepSelection(
            ComboBox comboBox)
        {
            int previousIndex =
                comboBox.SelectedIndex;

            RefreshRowEnemyList(
                comboBox);

            if (previousIndex >= 0 &&
                previousIndex < comboBox.Items.Count)
            {
                comboBox.SelectedIndex =
                    previousIndex;
            }
        }

        // Enemy追加時のバグ修正するとComment Select出来なくなるため追加
        private void SyncSegmentData()
        {
            if (State == null ||
                State.Run == null)
            {
                return;
            }

            List<string> currentSegmentNames =
                new List<string>();

            for (int i = 0;
                 i < State.Run.Count;
                 i++)
            {
                currentSegmentNames.Add(
                    State.Run[i].Name ?? "");
            }

            if (SegmentNames.Count > 0)
            {
                // =========================
                // Segment追加
                // =========================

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

                // =========================
                // Segment削除
                // =========================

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

            EnsureEnemyCount(
                State.Run.Count);

            SegmentNames =
                currentSegmentNames;
        }

        // ここで要素数を設定する。
        // 将来のメンテナンスを踏まえ、本メソッドは必ず最後に入れる
        private void AddDisplayTypes(
            ComboBox comboBox)
        {
            comboBox.Items.Add(
                "Name");

            comboBox.Items.Add(
                "Level");

            comboBox.Items.Add(
                "HP");

            comboBox.Items.Add(
                "Name + Level");

            comboBox.Items.Add(
                "Name + HP");

            comboBox.Items.Add(
                "Level + HP");

            comboBox.Items.Add(
                "Name + Level + HP");

            comboBox.Items.Add(
                "Comment");
            comboBox.Items.Add(
                "None");
        }

        // メンテナンスを踏まえ、この下にはメソッドを書かない

    }
}