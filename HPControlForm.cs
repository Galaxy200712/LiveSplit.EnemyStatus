using System;
using System.Drawing;
using System.Windows.Forms;

namespace LiveSplit.UI.Components
{
    public class HPControlForm : Form
    {
        
        // 1体目
        private ComboBox cmbEnemy1;
        private Button btnEnemy1Minus;
        private Button btnEnemy1Plus;
        private TextBox txtEnemy1Amount;

        private Button btnEnemy1FullHeal;

        // 2体目
        private ComboBox cmbEnemy2;
        private Button btnEnemy2Minus;
        private Button btnEnemy2Plus;
        private TextBox txtEnemy2Amount;
        private Button btnEnemy2FullHeal;

        // 3体目
        private ComboBox cmbEnemy3;
        private Button btnEnemy3Minus;
        private Button btnEnemy3Plus;
        private TextBox txtEnemy3Amount;
        private Button btnEnemy3FullHeal;

        // 4体目
        private ComboBox cmbEnemy4;
        private Button btnEnemy4Minus;
        private Button btnEnemy4Plus;
        private TextBox txtEnemy4Amount;
        private Button btnEnemy4FullHeal;

        // Subtract
        private bool Enemy1Subtract = true;
        private bool Enemy2Subtract = true;
        private bool Enemy3Subtract = true;
        private bool Enemy4Subtract = true;


        private TextBox txtEnemy1Percent;
        private Button btnEnemy1PercentHeal;

        private TextBox txtEnemy2Percent;
        private Button btnEnemy2PercentHeal;

        private TextBox txtEnemy3Percent;
        private Button btnEnemy3PercentHeal;

        private TextBox txtEnemy4Percent;
        private Button btnEnemy4PercentHeal;

        private EnemyStatusComponent Component;

        // HP Controlの前回表示位置
        private static Point? LastWindowLocation = null;

        public HPControlForm(
             EnemyStatusComponent component)
        {
            Component = component;

            InitializeComponent();
            RefreshFromComponent();

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        private void InitializeComponent()
        {
            Text = "Enemy HP Control";

            TopMost = true;

            Size = new Size(260, 480);

            FormBorderStyle =
                FormBorderStyle.FixedToolWindow;

            if (LastWindowLocation.HasValue)
            {
                StartPosition =
                    FormStartPosition.Manual;

                Location =
                    LastWindowLocation.Value;
            }
            else
            {
                StartPosition =
                    FormStartPosition.CenterScreen;
            }

            MaximizeBox = false;

            // =========================
            // Enemy 1
            // =========================

            cmbEnemy1 = new ComboBox();
            cmbEnemy1.Location =
                new Point(15, 15);
            cmbEnemy1.Size =
                new Size(200, 25);

            cmbEnemy1.DropDownStyle =
                ComboBoxStyle.DropDownList;

            

            // − ボタン
            btnEnemy1Minus = new Button();
            btnEnemy1Minus.Location =
                new Point(15, 45);
            btnEnemy1Minus.Size =
                new Size(65, 30);
            btnEnemy1Minus.Text = "−";

            btnEnemy1Minus.Click +=
                BtnEnemy1Minus_Click;


            // ＋ ボタン
            btnEnemy1Plus = new Button();
            btnEnemy1Plus.Location =
                new Point(85, 45);
            btnEnemy1Plus.Size =
                new Size(65, 30);
            btnEnemy1Plus.Text = "＋";

            btnEnemy1Plus.Click +=
                BtnEnemy1Plus_Click;


            // ダメージ量 / 回復量
            txtEnemy1Amount = new TextBox();
            txtEnemy1Amount.Location =
                new Point(155, 49);
            txtEnemy1Amount.Size =
                new Size(85, 25);

            // 初期入力値
            txtEnemy1Amount.Text = "10";

            txtEnemy1Amount.KeyDown +=
                TxtEnemy1Amount_KeyDown;

            // 全回復ボタン
            btnEnemy1FullHeal = new Button();
            btnEnemy1FullHeal.Location =
                new Point(40, 80);
            btnEnemy1FullHeal.Size =
                new Size(85, 30);
            btnEnemy1FullHeal.Text = "全回復";

            btnEnemy1FullHeal.Click +=
                BtnEnemy1FullHeal_Click;

            // 色は Color.Gold のような色名、
            // または Color.FromArgb(R, G, B) で指定可能
            btnEnemy1FullHeal.ForeColor =
                Color.Red;

            // 太字
            btnEnemy1FullHeal.Font =
                new Font(
                    btnEnemy1FullHeal.Font,
                    FontStyle.Bold);

            // N%回復の割合入力
            txtEnemy1Percent = new TextBox();
            txtEnemy1Percent.Location =
                new Point(140, 80);
            txtEnemy1Percent.Size =
                new Size(30, 37);
            // 初期値
            txtEnemy1Percent.Text = "50";
            txtEnemy1Percent.Font =
                new Font(
                    txtEnemy1Percent.Font.FontFamily,
                    14,
                    FontStyle.Bold);


            //N%回復ボタン
            btnEnemy1PercentHeal = new Button();
            btnEnemy1PercentHeal.Location =
                new Point(170, 80);
            btnEnemy1PercentHeal.Size =
                new Size(60, 30);
            btnEnemy1PercentHeal.Text = "％回復";
            btnEnemy1PercentHeal.ForeColor =
                Color.Blue;
            btnEnemy1PercentHeal.Font =
                new Font(
                    btnEnemy1PercentHeal.Font,
                    FontStyle.Bold);
            btnEnemy1PercentHeal.Click +=
                BtnEnemy1PercentHeal_Click;

            // =========================
            // Enemy 2
            // =========================

            cmbEnemy2 = new ComboBox();
            cmbEnemy2.Location =
                new Point(15, 115);
            cmbEnemy2.Size =
                new Size(200, 25);

            cmbEnemy2.DropDownStyle =
                ComboBoxStyle.DropDownList;



            // − ボタン
            btnEnemy2Minus = new Button();
            btnEnemy2Minus.Location =
                new Point(15, 145);
            btnEnemy2Minus.Size =
                new Size(65, 30);
            btnEnemy2Minus.Text = "−";

            btnEnemy2Minus.Click +=
                BtnEnemy2Minus_Click;


            // ＋ ボタン
            btnEnemy2Plus = new Button();
            btnEnemy2Plus.Location =
                new Point(85, 145);
            btnEnemy2Plus.Size =
                new Size(65, 30);
            btnEnemy2Plus.Text = "＋";

            btnEnemy2Plus.Click +=
                BtnEnemy2Plus_Click;


            // ダメージ量 / 回復量
            txtEnemy2Amount = new TextBox();
            txtEnemy2Amount.Location =
                new Point(155, 149);
            txtEnemy2Amount.Size =
                new Size(85, 25);

            // 初期入力値
            txtEnemy2Amount.Text = "10";

            txtEnemy2Amount.KeyDown +=
                TxtEnemy2Amount_KeyDown;

            // 全回復ボタン
            btnEnemy2FullHeal = new Button();
            btnEnemy2FullHeal.Location =
                new Point(40, 180);
            btnEnemy2FullHeal.Size =
                new Size(85, 30);
            btnEnemy2FullHeal.Text = "全回復";

            btnEnemy2FullHeal.Click +=
                BtnEnemy2FullHeal_Click;

            // 色は Color.Gold のような色名、
            // または Color.FromArgb(R, G, B) で指定可能
            btnEnemy2FullHeal.ForeColor =
                Color.Red;

            // 太字
            btnEnemy2FullHeal.Font =
                new Font(
                    btnEnemy2FullHeal.Font,
                    FontStyle.Bold);


            // N%回復の割合入力
            txtEnemy2Percent = new TextBox();
            txtEnemy2Percent.Location =
                new Point(140, 180);
            txtEnemy2Percent.Size =
                new Size(30, 37);
            // 初期値
            txtEnemy2Percent.Text = "50";
            txtEnemy2Percent.Font =
                new Font(
                    txtEnemy2Percent.Font.FontFamily,
                    14,
                    FontStyle.Bold);


            //N%回復ボタン
            btnEnemy2PercentHeal = new Button();
            btnEnemy2PercentHeal.Location =
                new Point(170, 180);
            btnEnemy2PercentHeal.Size =
                new Size(60, 30);
            btnEnemy2PercentHeal.Text = "％回復";
            btnEnemy2PercentHeal.ForeColor =
                Color.Blue;
            btnEnemy2PercentHeal.Font =
                new Font(
                    btnEnemy2PercentHeal.Font,
                    FontStyle.Bold);
            btnEnemy2PercentHeal.Click +=
                BtnEnemy2PercentHeal_Click;

            // =========================
            // Enemy 3
            // =========================

            cmbEnemy3 = new ComboBox();
            cmbEnemy3.Location =
                new Point(15, 215);
            cmbEnemy3.Size =
                new Size(200, 25);

            cmbEnemy3.DropDownStyle =
                ComboBoxStyle.DropDownList;



            // − ボタン
            btnEnemy3Minus = new Button();
            btnEnemy3Minus.Location =
                new Point(15, 245);
            btnEnemy3Minus.Size =
                new Size(65, 30);
            btnEnemy3Minus.Text = "−";

            btnEnemy3Minus.Click +=
                BtnEnemy3Minus_Click;


            // ＋ ボタン
            btnEnemy3Plus = new Button();
            btnEnemy3Plus.Location =
                new Point(85, 245);
            btnEnemy3Plus.Size =
                new Size(65, 30);
            btnEnemy3Plus.Text = "＋";

            btnEnemy3Plus.Click +=
                BtnEnemy3Plus_Click;


            // ダメージ量 / 回復量
            txtEnemy3Amount = new TextBox();
            txtEnemy3Amount.Location =
                new Point(155, 249);
            txtEnemy3Amount.Size =
                new Size(85, 25);

            // 初期入力値
            txtEnemy3Amount.Text = "10";

            txtEnemy3Amount.KeyDown +=
                TxtEnemy3Amount_KeyDown;

            // 全回復ボタン
            btnEnemy3FullHeal = new Button();
            btnEnemy3FullHeal.Location =
                new Point(40, 280);
            btnEnemy3FullHeal.Size =
                new Size(85, 30);
            btnEnemy3FullHeal.Text = "全回復";

            btnEnemy3FullHeal.Click +=
                BtnEnemy3FullHeal_Click;

            // 色は Color.Gold のような色名、
            // または Color.FromArgb(R, G, B) で指定可能
            btnEnemy3FullHeal.ForeColor =
                Color.Red;

            // 太字
            btnEnemy3FullHeal.Font =
                new Font(
                    btnEnemy3FullHeal.Font,
                    FontStyle.Bold);


            // N%回復の割合入力
            txtEnemy3Percent = new TextBox();
            txtEnemy3Percent.Location =
                new Point(140, 280);
            txtEnemy3Percent.Size =
                new Size(30, 37);
            // 初期値
            txtEnemy3Percent.Text = "50";
            txtEnemy3Percent.Font =
                new Font(
                    txtEnemy3Percent.Font.FontFamily,
                    14,
                    FontStyle.Bold);


            //N%回復ボタン
            btnEnemy3PercentHeal = new Button();
            btnEnemy3PercentHeal.Location =
                new Point(170, 280);
            btnEnemy3PercentHeal.Size =
                new Size(60, 30);
            btnEnemy3PercentHeal.Text = "％回復";
            btnEnemy3PercentHeal.ForeColor =
                Color.Blue;
            btnEnemy3PercentHeal.Font =
                new Font(
                    btnEnemy3PercentHeal.Font,
                    FontStyle.Bold);
            btnEnemy3PercentHeal.Click +=
                BtnEnemy3PercentHeal_Click;

            // =========================
            // Enemy 4
            // =========================

            cmbEnemy4 = new ComboBox();
            cmbEnemy4.Location =
                new Point(15, 315);
            cmbEnemy4.Size =
                new Size(200, 25);

            cmbEnemy4.DropDownStyle =
                ComboBoxStyle.DropDownList;



            // − ボタン
            btnEnemy4Minus = new Button();
            btnEnemy4Minus.Location =
                new Point(15, 345);
            btnEnemy4Minus.Size =
                new Size(65, 30);
            btnEnemy4Minus.Text = "−";

            btnEnemy4Minus.Click +=
                BtnEnemy4Minus_Click;


            // ＋ ボタン
            btnEnemy4Plus = new Button();
            btnEnemy4Plus.Location =
                new Point(85, 345);
            btnEnemy4Plus.Size =
                new Size(65, 30);
            btnEnemy4Plus.Text = "＋";

            btnEnemy4Plus.Click +=
                BtnEnemy4Plus_Click;


            // ダメージ量 / 回復量
            txtEnemy4Amount = new TextBox();
            txtEnemy4Amount.Location =
                new Point(155, 349);
            txtEnemy4Amount.Size =
                new Size(85, 25);

            // 初期入力値
            txtEnemy4Amount.Text = "10";

            txtEnemy4Amount.KeyDown +=
                TxtEnemy4Amount_KeyDown;

            // 全回復ボタン
            btnEnemy4FullHeal = new Button();
            btnEnemy4FullHeal.Location =
                new Point(40, 380);
            btnEnemy4FullHeal.Size =
                new Size(85, 30);
            btnEnemy4FullHeal.Text = "全回復";

            btnEnemy4FullHeal.Click +=
                BtnEnemy4FullHeal_Click;

            // 色は Color.Gold のような色名、
            // または Color.FromArgb(R, G, B) で指定可能
            btnEnemy4FullHeal.ForeColor =
                Color.Red;

            // 太字
            btnEnemy4FullHeal.Font =
                new Font(
                    btnEnemy4FullHeal.Font,
                    FontStyle.Bold);


            // N%回復の割合入力
            txtEnemy4Percent = new TextBox();
            txtEnemy4Percent.Location =
                new Point(140, 380);
            txtEnemy4Percent.Size =
                new Size(30, 37);
            // 初期値
            txtEnemy4Percent.Text = "50";
            txtEnemy4Percent.Font =
                new Font(
                    txtEnemy4Percent.Font.FontFamily,
                    14,
                    FontStyle.Bold);


            //N%回復ボタン
            btnEnemy4PercentHeal = new Button();
            btnEnemy4PercentHeal.Location =
                new Point(170, 380);
            btnEnemy4PercentHeal.Size =
                new Size(60, 30);
            btnEnemy4PercentHeal.Text = "％回復";
            btnEnemy4PercentHeal.ForeColor =
                Color.Blue;
            btnEnemy4PercentHeal.Font =
                new Font(
                    btnEnemy4PercentHeal.Font,
                    FontStyle.Bold);
            btnEnemy4PercentHeal.Click +=
                BtnEnemy4PercentHeal_Click;


            // =========================
            // Controls追加
            // =========================



            Controls.Add(btnEnemy1Minus);
            Controls.Add(btnEnemy1Plus);
            Controls.Add(txtEnemy1Amount);
            Controls.Add(btnEnemy1FullHeal);
            Controls.Add(txtEnemy1Percent);
            Controls.Add(btnEnemy1PercentHeal);
            Controls.Add(cmbEnemy1);

            

            Controls.Add(btnEnemy2Minus);
            Controls.Add(btnEnemy2Plus);
            Controls.Add(txtEnemy2Amount);
            Controls.Add(btnEnemy2FullHeal);
            Controls.Add(txtEnemy2Percent);
            Controls.Add(btnEnemy2PercentHeal);
            Controls.Add(cmbEnemy2);

            Controls.Add(btnEnemy3Minus);
            Controls.Add(btnEnemy3Plus);
            Controls.Add(txtEnemy3Amount);
            Controls.Add(btnEnemy3FullHeal);
            Controls.Add(txtEnemy3Percent);
            Controls.Add(btnEnemy3PercentHeal);
            Controls.Add(cmbEnemy3);

            Controls.Add(btnEnemy4Minus);
            Controls.Add(btnEnemy4Plus);
            Controls.Add(txtEnemy4Amount);
            Controls.Add(btnEnemy4FullHeal);
            Controls.Add(txtEnemy4Percent);
            Controls.Add(btnEnemy4PercentHeal);
            Controls.Add(cmbEnemy4);


            // 初期状態は「ダメージ」
            UpdateEnemy1ModeButtons();
            UpdateEnemy2ModeButtons();
            UpdateEnemy3ModeButtons();
            UpdateEnemy4ModeButtons();

            Shown += HPControlForm_Shown;

        }


        // =========================
        // Componentから表示更新
        // =========================

        public void RefreshFromComponent()
        {
            if (Component == null)
                return;

            Text =
                "Enemy HP Control";


            // =========================
            // 上段
            // =========================

            cmbEnemy1.Items.Clear();

            for (int i = 0;
                 i < Component.CurrentEnemyCount;
                 i++)
            {
                cmbEnemy1.Items.Add(
                    Component.GetCurrentEnemyName(i));
            }

            if (cmbEnemy1.Items.Count > 0)
            {
                cmbEnemy1.SelectedIndex = 0;
            }


            // =========================
            // 下段
            // =========================

            cmbEnemy2.Items.Clear();

            for (int i = 0;
                 i < Component.CurrentEnemyCount;
                 i++)
            {
                cmbEnemy2.Items.Add(
                    Component.GetCurrentEnemyName(i));
            }

            if (cmbEnemy2.Items.Count >= 2)
            {
                // 下段は初期状態でEnemy2
                cmbEnemy2.SelectedIndex = 1;
            }
            else if (cmbEnemy2.Items.Count == 1)
            {
                cmbEnemy2.SelectedIndex = 0;
            }

            // 3段目
            cmbEnemy3.Items.Clear();

            for (int i = 0;
                 i < Component.CurrentEnemyCount;
                 i++)
            {
                cmbEnemy3.Items.Add(
                    Component.GetCurrentEnemyName(i));
            }

            if (cmbEnemy3.Items.Count >= 3)
            {
                // Enemy 3
                cmbEnemy3.SelectedIndex = 2;
            }
            else if (cmbEnemy3.Items.Count > 0)
            {
                // Enemy 3がいなければ最後のEnemy
                cmbEnemy3.SelectedIndex =
                    cmbEnemy3.Items.Count - 1;
            }


           
            // 4段目
            cmbEnemy4.Items.Clear();

            for (int i = 0;
                 i < Component.CurrentEnemyCount;
                 i++)
            {
                cmbEnemy4.Items.Add(
                    Component.GetCurrentEnemyName(i));
            }

            if (cmbEnemy4.Items.Count >= 4)
            {
                // Enemy 4
                cmbEnemy4.SelectedIndex = 3;
            }
            else if (cmbEnemy4.Items.Count > 0)
            {
                // Enemy 4がいなければ最後のEnemy
                cmbEnemy4.SelectedIndex =
                    cmbEnemy4.Items.Count - 1;
            }
        }

        // =========================
        // Enemy1 − / ＋ 選択
        // =========================

        private void BtnEnemy1Minus_Click(
            object sender,
            EventArgs e)
        {
            Enemy1Subtract = true;

            UpdateEnemy1ModeButtons();

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        private void BtnEnemy1Plus_Click(
            object sender,
            EventArgs e)
        {
            Enemy1Subtract = false;

            UpdateEnemy1ModeButtons();

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        // =========================
        // Enemy2 − / ＋ 選択
        // =========================

        private void BtnEnemy2Minus_Click(
            object sender,
            EventArgs e)
        {
            Enemy2Subtract = true;

            UpdateEnemy2ModeButtons();

            txtEnemy2Amount.Focus();
            txtEnemy2Amount.SelectAll();
        }

        private void BtnEnemy2Plus_Click(
            object sender,
            EventArgs e)
        {
            Enemy2Subtract = false;

            UpdateEnemy2ModeButtons();

            txtEnemy2Amount.Focus();
            txtEnemy2Amount.SelectAll();
        }

        // =========================
        // Enemy3 − / ＋ 選択
        // =========================

        private void BtnEnemy3Minus_Click(
            object sender,
            EventArgs e)
        {
            Enemy3Subtract = true;

            UpdateEnemy3ModeButtons();

            txtEnemy3Amount.Focus();
            txtEnemy3Amount.SelectAll();
        }

        private void BtnEnemy3Plus_Click(
            object sender,
            EventArgs e)
        {
            Enemy3Subtract = false;

            UpdateEnemy3ModeButtons();

            txtEnemy3Amount.Focus();
            txtEnemy3Amount.SelectAll();
        }

        // =========================
        // Enemy4 − / ＋ 選択
        // =========================

        private void BtnEnemy4Minus_Click(
            object sender,
            EventArgs e)
        {
            Enemy4Subtract = true;

            UpdateEnemy4ModeButtons();

            txtEnemy4Amount.Focus();
            txtEnemy4Amount.SelectAll();
        }

        private void BtnEnemy4Plus_Click(
            object sender,
            EventArgs e)
        {
            Enemy4Subtract = false;

            UpdateEnemy4ModeButtons();

            txtEnemy4Amount.Focus();
            txtEnemy4Amount.SelectAll();
        }

        // =========================
        // 選択状態を見た目に反映
        // =========================

        private void UpdateEnemy1ModeButtons()
        {
            if (Enemy1Subtract)
            {
                // − 選択中
                btnEnemy1Minus.BackColor =
                    Color.LightCoral;

                btnEnemy1Plus.BackColor =
                    SystemColors.Control;
            }
            else
            {
                // ＋ 選択中
                btnEnemy1Minus.BackColor =
                    SystemColors.Control;

                btnEnemy1Plus.BackColor =
                    Color.LightGreen;
            }
        }

        private void UpdateEnemy2ModeButtons()
        {
            if (Enemy2Subtract)
            {
                // − 選択中
                btnEnemy2Minus.BackColor =
                    Color.LightCoral;

                btnEnemy2Plus.BackColor =
                    SystemColors.Control;
            }
            else
            {
                // ＋ 選択中
                btnEnemy2Minus.BackColor =
                    SystemColors.Control;

                btnEnemy2Plus.BackColor =
                    Color.LightGreen;
            }
        }

        private void UpdateEnemy3ModeButtons()
        {
            if (Enemy3Subtract)
            {
                // − 選択中
                btnEnemy3Minus.BackColor =
                    Color.LightCoral;

                btnEnemy3Plus.BackColor =
                    SystemColors.Control;
            }
            else
            {
                // ＋ 選択中
                btnEnemy3Minus.BackColor =
                    SystemColors.Control;

                btnEnemy3Plus.BackColor =
                    Color.LightGreen;
            }
        }

        private void UpdateEnemy4ModeButtons()
        {
            if (Enemy4Subtract)
            {
                // − 選択中
                btnEnemy4Minus.BackColor =
                    Color.LightCoral;

                btnEnemy4Plus.BackColor =
                    SystemColors.Control;
            }
            else
            {
                // ＋ 選択中
                btnEnemy4Minus.BackColor =
                    SystemColors.Control;

                btnEnemy4Plus.BackColor =
                    Color.LightGreen;
            }
        }

        // =========================
        // Enterキー
        // =========================

        private void TxtEnemy1Amount_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            // テンキー「−」でダメージモード
            if (e.KeyCode == Keys.Subtract)
            {
                Enemy1Subtract = true;

                UpdateEnemy1ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            // テンキー「＋」で回復モード
            if (e.KeyCode == Keys.Add)
            {
                Enemy1Subtract = false;

                UpdateEnemy1ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            if (e.KeyCode != Keys.Enter)
                return;

            ApplyEnemy1Amount();

            // Enter時のWindows警告音を防止
            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private void TxtEnemy2Amount_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            // テンキー「−」でダメージモード
            if (e.KeyCode == Keys.Subtract)
            {
                Enemy2Subtract = true;

                UpdateEnemy2ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            // テンキー「＋」で回復モード
            if (e.KeyCode == Keys.Add)
            {
                Enemy2Subtract = false;

                UpdateEnemy2ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            if (e.KeyCode != Keys.Enter)
                return;

            ApplyEnemy2Amount();

            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private void TxtEnemy3Amount_KeyDown(
           object sender,
           KeyEventArgs e)
        {
            // テンキー「−」でダメージモード
            if (e.KeyCode == Keys.Subtract)
            {
                Enemy3Subtract = true;

                UpdateEnemy3ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            // テンキー「＋」で回復モード
            if (e.KeyCode == Keys.Add)
            {
                Enemy3Subtract = false;

                UpdateEnemy3ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            if (e.KeyCode != Keys.Enter)
                return;

            ApplyEnemy3Amount();

            // Enter時のWindows警告音を防止
            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private void TxtEnemy4Amount_KeyDown(
           object sender,
           KeyEventArgs e)
        {
            // テンキー「−」でダメージモード
            if (e.KeyCode == Keys.Subtract)
            {
                Enemy4Subtract = true;

                UpdateEnemy4ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            // テンキー「＋」で回復モード
            if (e.KeyCode == Keys.Add)
            {
                Enemy4Subtract = false;

                UpdateEnemy4ModeButtons();

                e.SuppressKeyPress = true;
                e.Handled = true;

                return;
            }

            if (e.KeyCode != Keys.Enter)
                return;

            ApplyEnemy4Amount();

            // Enter時のWindows警告音を防止
            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        // =========================
        // Enemy1 HP変更
        // =========================

        private void ApplyEnemy1Amount()
        {
            long amount;

            if (!long.TryParse(
                    txtEnemy1Amount.Text,
                    System.Globalization.NumberStyles.AllowThousands,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out amount))
            {
                txtEnemy1Amount.SelectAll();
                return;
            }

            amount =
                Math.Abs(amount);

            int enemyIndex =
                cmbEnemy1.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long current =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long newHP;

            if (Enemy1Subtract)
            {
                newHP =
                    current - amount;
            }
            else
            {
                newHP =
                    current + amount;
            }

            Component.SetEnemyHP(
                enemyIndex,
                newHP);

            

            txtEnemy1Amount.Text =
                amount.ToString("N0");

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        // =========================
        // Enemy2 HP変更
        // =========================

        private void ApplyEnemy2Amount()
        {
            long amount;

            if (!long.TryParse(
                    txtEnemy2Amount.Text,
                    System.Globalization.NumberStyles.AllowThousands,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out amount))
            {
                txtEnemy2Amount.SelectAll();
                return;
            }

            amount =
                Math.Abs(amount);

            int enemyIndex =
                cmbEnemy2.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long current =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long newHP;

            if (Enemy2Subtract)
            {
                newHP =
                    current - amount;
            }
            else
            {
                newHP =
                    current + amount;
            }

            Component.SetEnemyHP(
                enemyIndex,
                newHP);

           

            txtEnemy2Amount.Text =
                amount.ToString("N0");

            txtEnemy2Amount.Focus();
            txtEnemy2Amount.SelectAll();
        }

        // =========================
        // Enemy3 HP変更
        // =========================

        private void ApplyEnemy3Amount()
        {
            long amount;

            if (!long.TryParse(
                    txtEnemy3Amount.Text,
                    System.Globalization.NumberStyles.AllowThousands,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out amount))
            {
                txtEnemy3Amount.SelectAll();
                return;
            }

            amount =
                Math.Abs(amount);

            int enemyIndex =
                cmbEnemy3.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long current =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long newHP;

            if (Enemy3Subtract)
            {
                newHP =
                    current - amount;
            }
            else
            {
                newHP =
                    current + amount;
            }

            Component.SetEnemyHP(
                enemyIndex,
                newHP);



            txtEnemy3Amount.Text =
                amount.ToString("N0");

            txtEnemy3Amount.Focus();
            txtEnemy3Amount.SelectAll();
        }

        // =========================
        // Enemy4 HP変更
        // =========================

        private void ApplyEnemy4Amount()
        {
            long amount;

            if (!long.TryParse(
                    txtEnemy4Amount.Text,
                    System.Globalization.NumberStyles.AllowThousands,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out amount))
            {
                txtEnemy4Amount.SelectAll();
                return;
            }

            amount =
                Math.Abs(amount);

            int enemyIndex =
                cmbEnemy4.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long current =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long newHP;

            if (Enemy4Subtract)
            {
                newHP =
                    current - amount;
            }
            else
            {
                newHP =
                    current + amount;
            }

            Component.SetEnemyHP(
                enemyIndex,
                newHP);



            txtEnemy4Amount.Text =
                amount.ToString("N0");

            txtEnemy4Amount.Focus();
            txtEnemy4Amount.SelectAll();
        }


        private void ApplyEnemy1Percent()
        {
            int percent;

            if (!int.TryParse(
                txtEnemy1Percent.Text,
                out percent))
            {
                txtEnemy1Percent.SelectAll();
                return;
            }

            percent =
                Math.Max(
                    0,
                    Math.Min(
                        100,
                        percent));

            int enemyIndex =
                cmbEnemy1.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            long currentHP =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long healAmount =
                maxHP *
                percent /
                100;

            long newHP =
                currentHP +
                healAmount;

            Component.SetEnemyHP(
                enemyIndex,
                newHP);

            

            txtEnemy1Percent.Focus();
            txtEnemy1Percent.SelectAll();
        }

        private void ApplyEnemy2Percent()
        {
            int percent;

            if (!int.TryParse(
                txtEnemy2Percent.Text,
                out percent))
            {
                txtEnemy2Percent.SelectAll();
                return;
            }

            percent =
                Math.Max(
                    0,
                    Math.Min(
                        100,
                        percent));

            int enemyIndex =
                cmbEnemy2.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            long currentHP =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long healAmount =
                maxHP *
                percent /
                100;

            long newHP =
                currentHP +
                healAmount;

            Component.SetEnemyHP(
                enemyIndex,
                newHP);



            txtEnemy2Percent.Focus();
            txtEnemy2Percent.SelectAll();
        }

        private void ApplyEnemy3Percent()
        {
            int percent;

            if (!int.TryParse(
                txtEnemy3Percent.Text,
                out percent))
            {
                txtEnemy3Percent.SelectAll();
                return;
            }

            percent =
                Math.Max(
                    0,
                    Math.Min(
                        100,
                        percent));

            int enemyIndex =
                cmbEnemy3.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            long currentHP =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long healAmount =
                maxHP *
                percent /
                100;

            long newHP =
                currentHP +
                healAmount;

            Component.SetEnemyHP(
                enemyIndex,
                newHP);


            txtEnemy3Percent.Focus();
            txtEnemy3Percent.SelectAll();
        }

        private void ApplyEnemy4Percent()
        {
            int percent;

            if (!int.TryParse(
                txtEnemy4Percent.Text,
                out percent))
            {
                txtEnemy4Percent.SelectAll();
                return;
            }

            percent =
                Math.Max(
                    0,
                    Math.Min(
                        100,
                        percent));

            int enemyIndex =
                cmbEnemy4.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            long currentHP =
                Component.GetCurrentEnemyHP(
                    enemyIndex);

            long healAmount =
                maxHP *
                percent /
                100;

            long newHP =
                currentHP +
                healAmount;

            Component.SetEnemyHP(
                enemyIndex,
                newHP);



            txtEnemy4Percent.Focus();
            txtEnemy4Percent.SelectAll();
        }

        // =========================
        // 表示更新
        // =========================


        private void BtnEnemy1FullHeal_Click(
            object sender,
            EventArgs e)
        {
            int enemyIndex =
                cmbEnemy1.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            Component.SetEnemyHP(
                enemyIndex,
                maxHP);

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        private void BtnEnemy2FullHeal_Click(
            object sender,
            EventArgs e)
        {
            int enemyIndex =
                cmbEnemy2.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            Component.SetEnemyHP(
                enemyIndex,
                maxHP);

            txtEnemy2Amount.Focus();
            txtEnemy2Amount.SelectAll();
        }

        private void BtnEnemy3FullHeal_Click(
            object sender,
            EventArgs e)
        {
            int enemyIndex =
                cmbEnemy3.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            Component.SetEnemyHP(
                enemyIndex,
                maxHP);

            txtEnemy3Amount.Focus();
            txtEnemy3Amount.SelectAll();
        }

        private void BtnEnemy4FullHeal_Click(
            object sender,
            EventArgs e)
        {
            int enemyIndex =
                cmbEnemy4.SelectedIndex;

            if (enemyIndex < 0)
                return;

            long maxHP =
                Component.GetCurrentEnemyMaxHP(
                    enemyIndex);

            Component.SetEnemyHP(
                enemyIndex,
                maxHP);

            txtEnemy4Amount.Focus();
            txtEnemy4Amount.SelectAll();
        }

        
        private void BtnEnemy1PercentHeal_Click(
            object sender,
            EventArgs e)
        {
            ApplyEnemy1Percent();
        }

        private void BtnEnemy2PercentHeal_Click(
            object sender,
            EventArgs e)
        {
            ApplyEnemy2Percent();
        }

        private void BtnEnemy3PercentHeal_Click(
           object sender,
           EventArgs e)
        {
            ApplyEnemy3Percent();
        }

        private void BtnEnemy4PercentHeal_Click(
           object sender,
           EventArgs e)
        {
            ApplyEnemy4Percent();
        }

        private void HPControlForm_Shown(
            object sender,
            EventArgs e)
        {
            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
                {
                    LastWindowLocation =
                        Location;

                    base.OnFormClosing(e);
                }

    }
}