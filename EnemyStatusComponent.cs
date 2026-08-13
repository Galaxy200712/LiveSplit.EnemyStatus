using LiveSplit.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace LiveSplit.UI.Components
{
    public class EnemyStatusComponent : IComponent
    {
        private readonly LiveSplitState State;
        private EnemyStatusSettings Settings;

        private long CurrentHP1;
        private long CurrentHP2;


        // 区間ごとの現在HPを記憶
        private readonly Dictionary<int, long> SavedHP1 =
            new Dictionary<int, long>();

        private readonly Dictionary<int, long> SavedHP2 =
            new Dictionary<int, long>();

        private int LastSplitIndex = -999;

        private HPControlForm HPControl;

        
        public EnemyStatusComponent(
            LiveSplitState state)
        {
            State = state;
            Settings =
                new EnemyStatusSettings(state);
        }

        public string ComponentName
        {
            get { return "Enemy Status"; }
        }

        public IDictionary<string, Action>
             ContextMenuControls
        {
            get
            {
                return new Dictionary<string, Action>
        {
            {
                "HP Control",
                ShowHPControl
            }
        };
            }
        }

        private void ShowHPControl()
        {
            if (HPControl == null ||
                HPControl.IsDisposed)
            {
                HPControl =
                    new HPControlForm(this);
            }

            HPControl.RefreshFromComponent();

            if (!HPControl.Visible)
                HPControl.Show();

            HPControl.BringToFront();
        }

        private long ParseHP(string value)
        {
            long hp;

            if (!long.TryParse(value, out hp))
                return 0;

            return Math.Max(0L, hp);
        }

        private void ResetCurrentHP(
    LiveSplitState state)
        {
            EnemyStatusData enemy =
                GetCurrentEnemy(state);

            if (enemy == null)
            {
                CurrentHP1 = 0;
                CurrentHP2 = 0;
                return;
            }

            int splitIndex =
                state.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;

            // =========================
            // Enemy 1
            // =========================

            long savedHP1;

            if (SavedHP1.TryGetValue(
                splitIndex,
                out savedHP1))
            {
                // 一度入ったことのある区間
                CurrentHP1 =
                    Math.Max(
                        0L,
                        Math.Min(
                            savedHP1,
                            ParseHP(enemy.Enemy1HP)));
            }
            else
            {
                // 初めて入る区間
                CurrentHP1 =
                    ParseHP(enemy.Enemy1HP);

                SavedHP1[splitIndex] =
                    CurrentHP1;
            }

            // =========================
            // Enemy 2
            // =========================

            long savedHP2;

            if (SavedHP2.TryGetValue(
                splitIndex,
                out savedHP2))
            {
                CurrentHP2 =
                    Math.Max(
                        0L,
                        Math.Min(
                            savedHP2,
                            ParseHP(enemy.Enemy2HP)));
            }
            else
            {
                CurrentHP2 =
                    ParseHP(enemy.Enemy2HP);

                SavedHP2[splitIndex] =
                    CurrentHP2;
            }

            if (HPControl != null &&
                !HPControl.IsDisposed)
            {
                HPControl.RefreshFromComponent();
            }
        }

        public float HorizontalWidth
        {
            get { return 500; }
        }

        public float MinimumWidth
        {
            get { return 250; }
        }

        public float VerticalHeight
        {
            get
            {
                float singleHeight =
                    GetSingleEnemyHeight();

                if (!Settings.MultipleSplitsMode)
                {
                    return singleHeight;
                }

                return singleHeight *
                       Math.Max(
                           1,
                           Settings.VisibleSplits);
            }
        }

        private float GetSingleEnemyHeight()
        {
            float iconHeight =
                Settings.IconSize + 16f;

            float nameHeight =
                Settings.NameFontSize * 1.6f;

            float infoHeight =
                Settings.InfoFontSize * 1.6f;

            float nameInfoGap = 4f;
            float enemyGap = 8f;

            float textHeight =
                6f +
                nameHeight +
                nameInfoGap +
                infoHeight +
                enemyGap +
                nameHeight +
                nameInfoGap +
                infoHeight +
                30f;

            return Math.Max(
                iconHeight,
                textHeight);
        }

        public float MinimumHeight
        {
            get { return 100; }
        }

        public float PaddingTop
        {
            get { return 0; }
        }

        public float PaddingBottom
        {
            get { return 0; }
        }

        public float PaddingLeft
        {
            get { return 0; }
        }

        public float PaddingRight
        {
            get { return 0; }
        }

        private EnemyStatusData GetCurrentEnemy(
            LiveSplitState state)
        {
            if (state == null ||
                state.Run == null ||
                state.Run.Count == 0)
            {
                return null;
            }

            int index =
                state.CurrentSplitIndex;

            if (index < 0)
                index = 0;

            if (index >= state.Run.Count)
                index = state.Run.Count - 1;

            return Settings.GetEnemy(index);
        }

        private EnemyStatusData GetEnemyByIndex(
            LiveSplitState state,
            int index)
        {
            if (state == null ||
                state.Run == null ||
                state.Run.Count == 0)
            {
                return null;
            }

            if (index < 0 ||
                index >= state.Run.Count)
            {
                return null;
            }

            return Settings.GetEnemy(index);
        }

        public void DrawHorizontal(
            Graphics g,
            LiveSplitState state,
            float height,
            Region clipRegion)
        {
            DrawEnemy(
                g,
                state,
                HorizontalWidth,
                height);
        }

        public void DrawVertical(
            Graphics g,
            LiveSplitState state,
            float width,
            Region clipRegion)
        {
            if (Settings.MultipleSplitsMode)
            {
                DrawMultipleEnemies(
                    g,
                    state,
                    width,
                    VerticalHeight);
            }
            else
            {
                DrawEnemy(
                    g,
                    state,
                    width,
                    VerticalHeight);
            }
        }

        private void DrawMultipleEnemies(
            Graphics g,
            LiveSplitState state,
            float width,
            float height)
        {
            if (state == null ||
                state.Run == null ||
                state.Run.Count == 0)
            {
                return;
            }

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            int currentIndex =
                state.CurrentSplitIndex;

            if (currentIndex < 0)
                currentIndex = 0;

            if (currentIndex >= state.Run.Count)
                currentIndex =
                    state.Run.Count - 1;

            int visibleCount =
                Math.Max(1, Settings.VisibleSplits);

            visibleCount =
                Math.Min(
                    visibleCount,
                    state.Run.Count);

            // 現在区間をなるべく中央にする
            int startIndex =
                currentIndex -
                (visibleCount / 2);

            if (startIndex < 0)
                startIndex = 0;

            if (startIndex + visibleCount >
                state.Run.Count)
            {
                startIndex =
                    state.Run.Count -
                    visibleCount;
            }

            if (startIndex < 0)
                startIndex = 0;

            float itemHeight =
                height / visibleCount;

            for (int i = 0;
                 i < visibleCount;
                 i++)
            {
                int splitIndex =
                    startIndex + i;

                EnemyStatusData enemy =
                    GetEnemyByIndex(
                        state,
                        splitIndex);

                if (enemy == null)
                    continue;

                float itemY =
                    i * itemHeight;

                bool isCurrent =
                    splitIndex ==
                    currentIndex;

                DrawEnemyItem(
                    g,
                    enemy,
                    width,
                    itemY,
                    itemHeight,
                    isCurrent,
                    splitIndex);
            }
        }

        private void DrawEnemyItem(
            Graphics g,
            EnemyStatusData enemy,
            float width,
            float y,
            float itemHeight,
            bool isCurrent,
            int splitIndex)
        {
            // 現在区間の背景をハイライト
            if (isCurrent &&
                Settings.CurrentHighlightEnabled)
            {
                Color baseColor =
                    Settings.HighlightColor;

                Color highlight =
                    Color.FromArgb(
                        Settings.HighlightOpacity,
                        baseColor.R,
                        baseColor.G,
                        baseColor.B);

                using (
                    Brush highlightBrush =
                        new SolidBrush(
                            highlight))
                {
                    g.FillRectangle(
                        highlightBrush,
                        0f,
                        y,
                        width,
                        itemHeight);
                }
            }

            float padding = 6f;

            float iconSize =
                Math.Min(
                    Settings.IconSize,
                    itemHeight - 12f);

            if (iconSize < 1f)
                iconSize = 1f;

            float iconX = 8f;

            float iconY =
                y +
                ((itemHeight - iconSize) / 2f);

            DrawIcon(
                g,
                enemy.IconPath,
                iconX,
                iconY,
                iconSize,
                iconSize);

            using (
                Font nameFont =
                    CreateSafeFont(
                        Settings.FontName,
                        Settings.NameFontSize,
                        FontStyle.Bold))
            using (
                Font infoFont =
                    CreateSafeFont(
                        Settings.FontName,
                        Settings.InfoFontSize,
                        FontStyle.Regular))
            {
                float nameHeight =
                    nameFont.GetHeight(g);

                float infoHeight =
                    infoFont.GetHeight(g);

                float nameInfoGap = 4f;
                float enemyGap = 8f;

                float row1NameY =
                    y + padding;

                float row1InfoY =
                    row1NameY +
                    nameHeight +
                    nameInfoGap;

                float row2NameY =
                    row1InfoY +
                    infoHeight +
                    enemyGap;

                float row2InfoY =
                    row2NameY +
                    nameHeight +
                    nameInfoGap;

                // 現在区間だけ現在HPを使用。
                // その他の区間は設定された最大HPを表示。
                long hp1;
                long hp2;

                if (isCurrent)
                {
                    hp1 = CurrentHP1;
                    hp2 = CurrentHP2;
                }
                else
                {
                    if (!SavedHP1.TryGetValue(
                        splitIndex,
                        out hp1))
                    {
                        hp1 =
                            ParseHP(
                                enemy.Enemy1HP);
                    }

                    if (!SavedHP2.TryGetValue(
                        splitIndex,
                        out hp2))
                    {
                        hp2 =
                            ParseHP(
                                enemy.Enemy2HP);
                    }
                }

                DrawEnemyRow(
                    g,
                    enemy.Enemy1Name,
                    enemy.Enemy1Level,
                    hp1,
                    ParseHP(enemy.Enemy1HP),
                    row1NameY,
                    row1InfoY,
                    nameFont,
                    infoFont,
                    enemy.ShowLevel1,
                    enemy.ShowHP1);

                if (!string.IsNullOrWhiteSpace(
                    enemy.Enemy2Name))
                {
                    DrawEnemyRow(
                        g,
                        enemy.Enemy2Name,
                        enemy.Enemy2Level,
                        hp2,
                        ParseHP(enemy.Enemy2HP),
                        row2NameY,
                        row2InfoY,
                        nameFont,
                        infoFont,
                        enemy.ShowLevel2,
                        enemy.ShowHP2);
                }
            }

            // 区切り線
            using (
                Pen separatorPen =
                    new Pen(
                        Color.FromArgb(
                            80,
                            255,
                            255,
                            255),
                        1f))
            {
                g.DrawLine(
                    separatorPen,
                    0f,
                    y + itemHeight - 1f,
                    width,
                    y + itemHeight - 1f);
            }

        }

        private void DrawEnemy(
            Graphics g,
            LiveSplitState state,
            float width,
            float height)
        {
            EnemyStatusData enemy =
                GetCurrentEnemy(state);

            if (enemy == null)
                return;

            g.SmoothingMode =
                SmoothingMode.AntiAlias;

            float iconSize =
                Settings.IconSize;

            float iconX = 8f;

            float iconY =
                (height - iconSize) / 2f;

            DrawIcon(
                g,
                enemy.IconPath,
                iconX,
                iconY,
                iconSize,
                iconSize);

            using (
                Font nameFont =
                    CreateSafeFont(
                        Settings.FontName,
                        Settings.NameFontSize,
                        FontStyle.Bold))
            using (
                Font infoFont =
                    CreateSafeFont(
                        Settings.FontName,
                        Settings.InfoFontSize,
                        FontStyle.Regular))
            {


                float topMargin = 6f;

                // 実際のフォント高さ
                float nameHeight = nameFont.GetHeight(g);
                float infoHeight = infoFont.GetHeight(g);

                // 名前 → Lv/HP の余白
                float nameInfoGap = 4f;

                // Enemy1 → Enemy2 の余白
                float enemyGap = 8f;

                // Enemy1 名前
                float row1NameY = topMargin;

                // Enemy1 Lv / HP
                float row1InfoY =
                    row1NameY +
                    nameHeight +
                    nameInfoGap;

                // Enemy2 名前
                float row2NameY =
                    row1InfoY +
                    infoHeight +
                    enemyGap;

                // Enemy2 Lv / HP
                float row2InfoY =
                    row2NameY +
                    nameHeight +
                    nameInfoGap;

                DrawEnemyRow(
                    g,
                    enemy.Enemy1Name,
                    enemy.Enemy1Level,
                    CurrentHP1,
                    ParseHP(enemy.Enemy1HP),
                    row1NameY,
                    row1InfoY,
                    nameFont,
                    infoFont,
                    enemy.ShowLevel1,
                    enemy.ShowHP1);

                if (!string.IsNullOrWhiteSpace(
                    enemy.Enemy2Name))
                {
                    DrawEnemyRow(
                        g,
                        enemy.Enemy2Name,
                        enemy.Enemy2Level,
                        CurrentHP2,
                        ParseHP(enemy.Enemy2HP),
                        row2NameY,
                        row2InfoY,
                        nameFont,
                        infoFont,
                        enemy.ShowLevel2,
                        enemy.ShowHP2);
                }
            }
        }

        private Font CreateSafeFont(
            string name,
            float size,
            FontStyle style)
        {
            try
            {
                return new Font(
                    name,
                    size,
                    style);
            }
            catch
            {
                return new Font(
                    "Segoe UI",
                    size,
                    style);
            }
        }

        private void DrawEnemyRow(
            Graphics g,
            string enemyName,
            string level,
            long currentHP,
            long maxHP,
            float nameY,
            float infoY,
            Font nameFont,
            Font infoFont,
            bool showLevel,
            bool showHP)
        {
            if (string.IsNullOrWhiteSpace(enemyName))
                return;

            string levelText =
                !showLevel ||
                string.IsNullOrWhiteSpace(level)
                ? ""
                : "Lv." + level;

            // 敵名
            DrawText(
                g,
                enemyName,
                nameFont,
                Settings.NameColor,
                Settings.NameX,
                nameY);

            // Lv
            if (!string.IsNullOrWhiteSpace(levelText))
            {
                DrawText(
                    g,
                    levelText,
                    infoFont,
                    Settings.InfoColor,
                    Settings.LevelColumnX,
                    infoY);
            }

            // ハート + 現在HP
            if (showHP)
            {
                DrawHeartHP(
                    g,
                    currentHP,
                    maxHP,
                    Settings.HPColumnX,
                    infoY,
                    infoFont);
            }
        }

        private void DrawHeartHP(
            Graphics g,
            long currentHP,
            long maxHP,
            float x,
            float y,
            Font font)
        {
            float heartSize =
                font.GetHeight(g);

            try
            {
                Image heart =
                    LiveSplit.EnemyStatus
                        .Properties
                        .Resources
                        .Heart;

                g.DrawImage(
                    heart,
                    x,
                    y,
                    heartSize,
                    heartSize);
            }
            catch
            {
                // リソース取得に失敗しても
                // LiveSplitを落とさない
            }

            string hpText =
                currentHP.ToString("N0") +
                " / " +
                maxHP.ToString("N0");

            DrawText(
                g,
                hpText,
                font,
                Settings.InfoColor,
                x + heartSize + 5f,
                y);
        }

        private void DrawText(
            Graphics g,
            string text,
            Font font,
            Color fillColor,
            float x,
            float y)
        {
            if (!Settings.OutlineEnabled)
            {
                using (
                    Brush brush =
                        new SolidBrush(fillColor))
                {
                    g.DrawString(
                        text,
                        font,
                        brush,
                        x,
                        y);
                }

                return;
            }

            using (
                GraphicsPath path =
                    new GraphicsPath())
            {
                float emSize =
                    g.DpiY *
                    font.SizeInPoints /
                    72f;

                path.AddString(
                    text,
                    font.FontFamily,
                    (int)font.Style,
                    emSize,
                    new PointF(x, y),
                    StringFormat.GenericDefault);

                using (
                    Pen outlinePen =
                        new Pen(
                            Settings.OutlineColor,
                            Settings.OutlineWidth))
                {
                    outlinePen.LineJoin =
                        LineJoin.Round;

                    g.DrawPath(
                        outlinePen,
                        path);
                }

                using (
                    Brush fillBrush =
                        new SolidBrush(
                            fillColor))
                {
                    g.FillPath(
                        fillBrush,
                        path);
                }
            }
        }

        private void DrawIcon(
            Graphics g,
            string path,
            float x,
            float y,
            float width,
            float height)
        {
            if (string.IsNullOrWhiteSpace(
                path))
                return;

            if (!File.Exists(path))
                return;

            try
            {
                using (
                    Image image =
                        Image.FromFile(path))
                {
                    RectangleF target =
                        GetAspectFitRectangle(
                            image.Width,
                            image.Height,
                            x,
                            y,
                            width,
                            height);

                    g.DrawImage(
                        image,
                        target);
                }
            }
            catch
            {
            }
        }

        private RectangleF GetAspectFitRectangle(
            float imageWidth,
            float imageHeight,
            float x,
            float y,
            float boxWidth,
            float boxHeight)
        {
            if (imageWidth <= 0 ||
                imageHeight <= 0)
            {
                return new RectangleF(
                    x,
                    y,
                    boxWidth,
                    boxHeight);
            }

            float scale =
                Math.Min(
                    boxWidth / imageWidth,
                    boxHeight / imageHeight);

            float drawWidth =
                imageWidth * scale;

            float drawHeight =
                imageHeight * scale;

            float drawX =
                x +
                (boxWidth - drawWidth)
                / 2f;

            float drawY =
                y +
                (boxHeight - drawHeight)
                / 2f;

            return new RectangleF(
                drawX,
                drawY,
                drawWidth,
                drawHeight);
        }

        public Control GetSettingsControl(
            LayoutMode mode)
        {
            return Settings;
        }

        public XmlNode GetSettings(
            XmlDocument document)
        {
            return Settings.GetSettings(
                document);
        }

        public void SetSettings(
            XmlNode settings)
        {
            Settings.SetSettings(settings);
        }

        public void Update(
            IInvalidator invalidator,
            LiveSplitState state,
            float width,
            float height,
            LayoutMode mode)
        {
            int splitIndex =
                state.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;

            if (splitIndex !=
                LastSplitIndex)
            {
                LastSplitIndex =
                    splitIndex;

                ResetCurrentHP(state);
            }

            if (invalidator != null)
            {
                invalidator.Invalidate(
                    0,
                    0,
                    width,
                    height);
            }
        }

        public void SetEnemy1HP(long value)
        {
            CurrentHP1 =
                Math.Max(
                    0L,
                    Math.Min(
                        value,
                        CurrentEnemy1MaxHP));

            int splitIndex =
                State.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;

            SavedHP1[splitIndex] =
                CurrentHP1;
        }

        public void SetEnemy2HP(long value)
        {
            CurrentHP2 =
                Math.Max(
                    0L,
                    Math.Min(
                        value,
                        CurrentEnemy2MaxHP));

            int splitIndex =
                State.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;

            SavedHP2[splitIndex] =
                CurrentHP2;
        }

        public string CurrentEnemy1Name
        {
            get
            {
                EnemyStatusData enemy =
                    GetCurrentEnemy(State);

                return enemy == null
                    ? ""
                    : enemy.Enemy1Name;
            }
        }

        public string CurrentEnemy2Name
        {
            get
            {
                EnemyStatusData enemy =
                    GetCurrentEnemy(State);

                return enemy == null
                    ? ""
                    : enemy.Enemy2Name;
            }
        }

        public long CurrentEnemy1MaxHP
        {
            get
            {
                EnemyStatusData enemy =
                    GetCurrentEnemy(State);

                return enemy == null
                    ? 0
                    : ParseHP(enemy.Enemy1HP);
            }
        }

        public long CurrentEnemy2MaxHP
        {
            get
            {
                EnemyStatusData enemy =
                    GetCurrentEnemy(State);

                return enemy == null
                    ? 0
                    : ParseHP(enemy.Enemy2HP);
            }
        }

        public long CurrentEnemy1HP
        {
            get
            {
                return CurrentHP1;
            }
        }

        public long CurrentEnemy2HP
        {
            get
            {
                return CurrentHP2;
            }
        }

        public void Dispose()
        {
        }
    }
}