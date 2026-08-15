using System;
using System.Drawing;
using System.Windows.Forms;

namespace LiveSplit.UI.Components
{
    public class HPControlForm : Form
    {
        private Label lblEnemy1;
        private Label lblEnemy1Value;
        

        private Button btnEnemy1Minus;
        private Button btnEnemy1Plus;
        private TextBox txtEnemy1Amount;

        private Button btnEnemy1FullHeal;

        private Label lblEnemy2;
        private Label lblEnemy2Value;
        

        private Button btnEnemy2Minus;
        private Button btnEnemy2Plus;
        private TextBox txtEnemy2Amount;

        private Button btnEnemy2FullHeal;
        
        private bool Enemy1Subtract = true;
        private bool Enemy2Subtract = true;

        private TextBox txtEnemy1Percent;
        private Button btnEnemy1PercentHeal;

        private TextBox txtEnemy2Percent;
        private Button btnEnemy2PercentHeal;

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

            Size = new Size(260, 260);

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

            lblEnemy1 = new Label();
            lblEnemy1.Location =
                new Point(15, 15);
            lblEnemy1.Size =
                new Size(300, 25);

            lblEnemy1Value = new Label();
            lblEnemy1Value.Location =
                new Point(250, 15);
            lblEnemy1Value.Size =
                new Size(100, 25);
            lblEnemy1Value.TextAlign =
                ContentAlignment.MiddleRight;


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

            lblEnemy2 = new Label();
            lblEnemy2.Location =
                new Point(15, 115);
            lblEnemy2.Size =
                new Size(300, 25);

            lblEnemy2Value = new Label();
            lblEnemy2Value.Location =
                new Point(250, 115);
            lblEnemy2Value.Size =
                new Size(100, 25);
            lblEnemy2Value.TextAlign =
                ContentAlignment.MiddleRight;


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
            // Controls追加
            // =========================

            Controls.Add(lblEnemy1);
  
            Controls.Add(btnEnemy1Minus);
            Controls.Add(btnEnemy1Plus);
            Controls.Add(txtEnemy1Amount);
            Controls.Add(btnEnemy1FullHeal);
            Controls.Add(txtEnemy1Percent);
            Controls.Add(btnEnemy1PercentHeal);

            Controls.Add(lblEnemy2);

            Controls.Add(btnEnemy2Minus);
            Controls.Add(btnEnemy2Plus);
            Controls.Add(txtEnemy2Amount);
            Controls.Add(btnEnemy2FullHeal);
            Controls.Add(txtEnemy2Percent);
            Controls.Add(btnEnemy2PercentHeal);

            // 初期状態は「ダメージ」
            UpdateEnemy1ModeButtons();
            UpdateEnemy2ModeButtons();

            Shown += HPControlForm_Shown;

        }


        // =========================
        // Componentから表示更新
        // =========================

        public void RefreshFromComponent()
        {
            if (Component == null)
                return;

            

            // =========================
            // Enemy 1
            // =========================

            string name1 =
                Component.CurrentEnemy1Name;

            long current1 =
                Component.CurrentEnemy1HP;

            lblEnemy1.Text =
                string.IsNullOrWhiteSpace(name1)
                ? "Enemy 1"
                : name1;

            lblEnemy1Value.Text =
                current1.ToString();


            // =========================
            // Enemy 2
            // =========================

            string name2 =
                Component.CurrentEnemy2Name;

            bool hasEnemy2 =
                !string.IsNullOrWhiteSpace(name2);

            lblEnemy2.Enabled =
                hasEnemy2;

            lblEnemy2Value.Enabled =
                hasEnemy2;

            btnEnemy2Minus.Enabled =
                hasEnemy2;

            btnEnemy2Plus.Enabled =
                hasEnemy2;

            txtEnemy2Amount.Enabled =
                hasEnemy2;

            btnEnemy2PercentHeal.Enabled =
                hasEnemy2;

            txtEnemy2Percent.Enabled =
                hasEnemy2;

            btnEnemy2FullHeal.Enabled =
                hasEnemy2;


            if (hasEnemy2)
            {
                long current2 =
                    Component.CurrentEnemy2HP;

                lblEnemy2.Text =
                    name2;

                lblEnemy2Value.Text =
                    current2.ToString();
            }
            else
            {
                lblEnemy2.Text =
                    "Enemy 2";

                lblEnemy2Value.Text =
                    "";

                txtEnemy2Amount.Clear();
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

            long current =
                Component.CurrentEnemy1HP;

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

            Component.SetEnemy1HP(
                newHP);

            RefreshEnemy1Display();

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
                out amount))
            {
                txtEnemy2Amount.SelectAll();
                return;
            }

            amount =
                Math.Abs(amount);

            long current =
                Component.CurrentEnemy2HP;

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

            Component.SetEnemy2HP(
                newHP);

            RefreshEnemy2Display();

            txtEnemy2Amount.Text =
                amount.ToString("N0");

            txtEnemy2Amount.Focus();
            txtEnemy2Amount.SelectAll();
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
                Math.Max(0, Math.Min(100, percent));

            long maxHP =
                Component.CurrentEnemy2MaxHP;

            long currentHP =
                Component.CurrentEnemy2HP;

            long healAmount =
                 maxHP * percent / 100;

            long newHP =
                currentHP + healAmount;

            Component.SetEnemy2HP(newHP);

            RefreshEnemy2Display();

            txtEnemy2Percent.Focus();
            txtEnemy2Percent.SelectAll();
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
                Math.Max(0, Math.Min(100, percent));

            long maxHP =
                Component.CurrentEnemy1MaxHP;

            long currentHP =
                Component.CurrentEnemy1HP;

            long healAmount =
                 maxHP * percent / 100;

            long newHP =
                currentHP + healAmount;

            Component.SetEnemy1HP(newHP);

            RefreshEnemy1Display();

            txtEnemy1Percent.Focus();
            txtEnemy1Percent.SelectAll();
        }

        // =========================
        // 表示更新
        // =========================

        private void RefreshEnemy1Display()
        {
            long hp =
                Component.CurrentEnemy1HP;

            lblEnemy1Value.Text =
                hp.ToString();
        }

        private void RefreshEnemy2Display()
        {
            long hp =
                Component.CurrentEnemy2HP;

            lblEnemy2Value.Text =
                hp.ToString();
        }

        private void BtnEnemy1FullHeal_Click(
            object sender,
            EventArgs e)
        {
            Component.SetEnemy1HP(
                Component.CurrentEnemy1MaxHP);

            RefreshEnemy1Display();

            txtEnemy1Amount.Focus();
            txtEnemy1Amount.SelectAll();
        }

        private void BtnEnemy2FullHeal_Click(
            object sender,
            EventArgs e)
        {
            Component.SetEnemy2HP(
                Component.CurrentEnemy2MaxHP);

            RefreshEnemy2Display();

        }

        private void BtnEnemy2PercentHeal_Click(
            object sender,
            EventArgs e)
        {
            ApplyEnemy2Percent();
        }

        private void BtnEnemy1PercentHeal_Click(
            object sender,
            EventArgs e)
        {
            ApplyEnemy1Percent();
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