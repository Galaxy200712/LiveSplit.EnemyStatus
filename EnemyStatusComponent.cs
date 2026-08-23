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

        

        // =========================
        // 可変Enemy用 HP管理
        // =========================

        // 現在区間の各EnemyのHP
        private readonly Dictionary<int, long> CurrentHP =
            new Dictionary<int, long>();

        // 区間ごとの各EnemyのHP
        // Key1 = SplitIndex
        // Key2 = EnemyIndex
        private readonly Dictionary<
            int,
            Dictionary<int, long>>
            SavedHP =
                new Dictionary<
                    int,
                    Dictionary<int, long>>();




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
            EnemyStatusData data =
                GetCurrentEnemy(state);

            CurrentHP.Clear();

            if (data == null ||
                data.Enemies == null)
            {
                return;
            }

            int splitIndex =
                state.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;


            // =========================
            // この区間の保存領域を取得
            // =========================

            Dictionary<int, long> splitHP;

            if (!SavedHP.TryGetValue(
                splitIndex,
                out splitHP))
            {
                splitHP =
                    new Dictionary<int, long>();

                SavedHP[splitIndex] =
                    splitHP;
            }


            // =========================
            // 全EnemyのHPを復元
            // =========================

            for (int enemyIndex = 0;
                 enemyIndex < data.Enemies.Count;
                 enemyIndex++)
            {
                EnemyData enemy =
                    data.Enemies[enemyIndex];

                long maxHP =
                    ParseHP(
                        enemy.HP);

                long savedHP;

                if (splitHP.TryGetValue(
                    enemyIndex,
                    out savedHP))
                {
                    // 一度入ったことのある区間
                    CurrentHP[enemyIndex] =
                        Math.Max(
                            0L,
                            Math.Min(
                                savedHP,
                                maxHP));
                }
                else
                {
                    // 初めて入る区間
                    CurrentHP[enemyIndex] =
                        maxHP;

                    splitHP[enemyIndex] =
                        maxHP;
                }
            }


            // =========================
            // HP Control更新
            // =========================

            if (HPControl != null &&
                !HPControl.IsDisposed)
            {
                HPControl.RefreshFromComponent();
            }
        }

        public long GetCurrentEnemyHP(
            int enemyIndex)
        {
            long hp;

            if (CurrentHP.TryGetValue(
                enemyIndex,
                out hp))
            {
                return hp;
            }

            return 0;
        }

        public long GetCurrentEnemyMaxHP(
            int enemyIndex)
        {
            EnemyStatusData data =
                GetCurrentEnemy(State);

            if (data == null ||
                data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
            {
                return 0;
            }

            return ParseHP(
                data.Enemies[enemyIndex].HP);
        }

        public void SetEnemyHP(
            int enemyIndex,
            long value)
        {
            EnemyStatusData data =
                GetCurrentEnemy(State);

            if (data == null ||
                data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
            {
                return;
            }

            long maxHP =
                GetCurrentEnemyMaxHP(
                    enemyIndex);

            long newHP =
                Math.Max(
                    0L,
                    Math.Min(
                        value,
                        maxHP));

            CurrentHP[enemyIndex] =
                newHP;

            int splitIndex =
                State.CurrentSplitIndex;

            if (splitIndex < 0)
                splitIndex = 0;

            Dictionary<int, long> splitHP;

            if (!SavedHP.TryGetValue(
                splitIndex,
                out splitHP))
            {
                splitHP =
                    new Dictionary<int, long>();

                SavedHP[splitIndex] =
                    splitHP;
            }

            splitHP[enemyIndex] =
                newHP;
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

            float rowHeight =
                Math.Max(
                    Settings.NameFontSize * 1.6f,
                    Settings.InfoFontSize * 1.6f);

            float textHeight =
                6f +
                (rowHeight * 4f) +
                (Settings.RowGap * 3f) +
                50f;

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
                float rowHeight =
                    Math.Max(
                        nameFont.GetHeight(g),
                        infoFont.GetHeight(g));

                float row1Y =
                    y + padding;

                float row2Y =
                    row1Y +
                    rowHeight +
                    Settings.RowGap;

                float row3Y =
                    row2Y +
                    rowHeight +
                    Settings.RowGap;

                float row4Y =
                    row3Y +
                    rowHeight +
                    Settings.RowGap;



                Dictionary<int, long> hpValues;

                if (isCurrent)
                {
                    // 現在区間
                    hpValues = CurrentHP;
                }
                else if (SavedHP.TryGetValue(
                    splitIndex,
                    out hpValues))
                {
                    // 過去に入ったことがある区間
                    // 保存済みHPをそのまま使用
                }
                else
                {
                    // まだ入ったことがない未来区間
                    // 最大HPを表示
                    hpValues =
                        new Dictionary<int, long>();

                    for (int i = 0;
                         i < enemy.Enemies.Count;
                         i++)
                    {
                        hpValues[i] =
                            ParseHP(
                                enemy.Enemies[i].HP);
                    }
                }

                
                DrawDisplayRow(
                    g,
                    enemy,
                    0,
                    row1Y,
                    nameFont,
                    infoFont,
                    hpValues);

                DrawDisplayRow(
                    g,
                    enemy,
                    1,
                    row2Y,
                    nameFont,
                    infoFont,
                    hpValues);

                DrawDisplayRow(
                    g,
                    enemy,
                    2,
                    row3Y,
                    nameFont,
                    infoFont,
                    hpValues);

                DrawDisplayRow(
                    g,
                    enemy,
                    3,
                    row4Y,
                    nameFont,
                    infoFont,
                    hpValues);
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
                float padding = 6f;

                float rowHeight =
                    Math.Max(
                        nameFont.GetHeight(g),
                        infoFont.GetHeight(g));

                float row1Y =
                    padding;

                float row2Y =
                    row1Y +
                    rowHeight +
                    Settings.RowGap;

                float row3Y =
                    row2Y +
                    rowHeight +
                    Settings.RowGap;

                float row4Y =
                    row3Y +
                    rowHeight +
                    Settings.RowGap;

                DrawDisplayRow(
                    g,
                    enemy,
                    0,
                    row1Y,
                    nameFont,
                    infoFont,
                    CurrentHP);

                DrawDisplayRow(
                    g,
                    enemy,
                    1,
                    row2Y,
                    nameFont,
                    infoFont,
                    CurrentHP);

                DrawDisplayRow(
                    g,
                    enemy,
                    2,
                    row3Y,
                    nameFont,
                    infoFont,
                    CurrentHP);

                DrawDisplayRow(
                    g,
                    enemy,
                    3,
                    row4Y,
                    nameFont,
                    infoFont,
                    CurrentHP);
            }

        }

        private void DrawDisplayRow(
            Graphics g,
            EnemyStatusData data,
            int rowIndex,
            float y,
            Font nameFont,
            Font infoFont,
            Dictionary<int, long> hpValues)
        {
            if (data == null ||
                data.DisplayRows == null ||
                rowIndex < 0 ||
                rowIndex >= data.DisplayRows.Count)
            {
                return;
            }

            DisplayRowData row =
                data.DisplayRows[rowIndex];

            if (data.Enemies == null ||
                row.EnemyIndex < 0 ||
                row.EnemyIndex >= data.Enemies.Count)
            {
                return;
            }

            EnemyData enemy =
                data.Enemies[row.EnemyIndex];

            string text = "";

            switch (row.DisplayType)
            {
                case "Name":
                    text =
                        enemy.Name;
                    break;

                case "Level":
                    {
                        float currentX =
                             Settings.NameX;
                        if (!string.IsNullOrWhiteSpace(
                            enemy.Level))
                        {
                            string levelText =
                                "Lv." +
                                enemy.Level;

                            DrawText(
                                g,
                                levelText,
                                infoFont,
                                Settings.InfoColor,
                                currentX,
                                y);

                            SizeF levelSize =
                                g.MeasureString(
                                    levelText,
                                    infoFont);

                            currentX +=
                                levelSize.Width +
                                10f;
                        }
                        return;
                    }

                case "HP":
                    {
                        long currentHP;

                        if (!hpValues.TryGetValue(
                            row.EnemyIndex,
                            out currentHP))
                        {
                            currentHP =
                                ParseHP(
                                    enemy.HP);
                        }

                        long maxHP =
                            ParseHP(
                                enemy.HP);

                        DrawHeartHP(
                            g,
                            currentHP,
                            maxHP,
                            Settings.NameX,
                            y,
                            infoFont);

                        return;
                    }

                case "Name + Level":
                    {
                        float currentX =
                             Settings.NameX;

                        // =========================
                        // Name
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Name))
                        {
                            DrawText(
                                g,
                                enemy.Name,
                                nameFont,
                                Settings.NameColor,
                                currentX,
                                y);

                            SizeF nameSize =
                                g.MeasureString(
                                    enemy.Name,
                                    nameFont);

                            currentX +=
                                nameSize.Width +
                                10f;
                        }


                        // =========================
                        // Level
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Level))
                        {
                            string levelText =
                                "Lv." +
                                enemy.Level;

                            DrawText(
                                g,
                                levelText,
                                infoFont,
                                Settings.InfoColor,
                                currentX,
                                y);

                            SizeF levelSize =
                                g.MeasureString(
                                    levelText,
                                    infoFont);

                            currentX +=
                                levelSize.Width +
                                10f;
                        }

                        return;
                    }

                case "Name + HP":
                    {
                        float currentX =
                            Settings.NameX;

                        // =========================
                        // Name
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Name))
                        {
                            DrawText(
                                g,
                                enemy.Name,
                                nameFont,
                                Settings.NameColor,
                                currentX,
                                y);

                            SizeF nameSize =
                                g.MeasureString(
                                    enemy.Name,
                                    nameFont);

                            currentX +=
                                nameSize.Width +
                                10f;
                        }


                        // =========================
                        // HP
                        // =========================

                        long currentHP;

                        if (!hpValues.TryGetValue(
                            row.EnemyIndex,
                            out currentHP))
                        {
                            currentHP =
                                ParseHP(
                                    enemy.HP);
                        }

                        long maxHP =
                            ParseHP(
                                enemy.HP);

                        DrawHeartHP(
                            g,
                            currentHP,
                            maxHP,
                            currentX,
                            y,
                            infoFont);

                        return;
                    }

                case "Level + HP":
                    {
                        float currentX =
                            Settings.NameX;

                        // =========================
                        // Level
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Level))
                        {
                            string levelText =
                                "Lv." +
                                enemy.Level;

                            DrawText(
                                g,
                                levelText,
                                infoFont,
                                Settings.InfoColor,
                                currentX,
                                y);

                            SizeF levelSize =
                                g.MeasureString(
                                    levelText,
                                    infoFont);

                            currentX +=
                                levelSize.Width +
                                10f;
                        }


                        // =========================
                        // HP
                        // =========================

                        long currentHP;

                        if (!hpValues.TryGetValue(
                            row.EnemyIndex,
                            out currentHP))
                        {
                            currentHP =
                                ParseHP(
                                    enemy.HP);
                        }

                        long maxHP =
                            ParseHP(
                                enemy.HP);

                        DrawHeartHP(
                            g,
                            currentHP,
                            maxHP,
                            currentX,
                            y,
                            infoFont);

                        return;
                    }

                case "Name + Level + HP":
                    {
                        float currentX =
                            Settings.NameX;

                        // =========================
                        // Name
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Name))
                        {
                            DrawText(
                                g,
                                enemy.Name,
                                nameFont,
                                Settings.NameColor,
                                currentX,
                                y);

                            SizeF nameSize =
                                g.MeasureString(
                                    enemy.Name,
                                    nameFont);

                            currentX +=
                                nameSize.Width +
                                10f;
                        }


                        // =========================
                        // Level
                        // =========================

                        if (!string.IsNullOrWhiteSpace(
                            enemy.Level))
                        {
                            string levelText =
                                "Lv." +
                                enemy.Level;

                            DrawText(
                                g,
                                levelText,
                                infoFont,
                                Settings.InfoColor,
                                currentX,
                                y);

                            SizeF levelSize =
                                g.MeasureString(
                                    levelText,
                                    infoFont);

                            currentX +=
                                levelSize.Width +
                                10f;
                        }


                        // =========================
                        // HP
                        // =========================

                        long currentHP;

                        if (!hpValues.TryGetValue(
                            row.EnemyIndex,
                            out currentHP))
                        {
                            currentHP =
                                ParseHP(
                                    enemy.HP);
                        }

                        long maxHP =
                            ParseHP(
                                enemy.HP);

                        DrawHeartHP(
                            g,
                            currentHP,
                            maxHP,
                            currentX,
                            y,
                            infoFont);

                        return;
                    }



                case "Comment":
                    {
                        if (enemy.Comments != null &&
                            row.CommentIndex >= 0 &&
                            row.CommentIndex <
                                enemy.Comments.Count)
                        {
                            text =
                                enemy.Comments[
                                    row.CommentIndex];
                        }
                        break;
                    }

                case "None":
                    return;

            }

            if (string.IsNullOrWhiteSpace(text))
                return;

            Font font =
                row.DisplayType == "Name"
                ? nameFont
                : infoFont;

            Color color;

            if (row.DisplayType == "Name")
            {
                color =
                    Settings.NameColor;
            }
            else if (row.DisplayType == "Comment")
            {
                color =
                    Color.White;
            }
            else
            {
                color =
                    Settings.InfoColor;
            }

            DrawText(
                g,
                text,
                font,
                color,
                Settings.NameX,
                y);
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


        public int CurrentEnemyCount
        {
            get
            {
                EnemyStatusData data =
                    GetCurrentEnemy(State);

                if (data == null ||
                    data.Enemies == null)
                {
                    return 0;
                }

                return data.Enemies.Count;
            }
        }

        public string GetCurrentEnemyName(
            int enemyIndex)
        {
            EnemyStatusData data =
                GetCurrentEnemy(State);

            if (data == null ||
                data.Enemies == null ||
                enemyIndex < 0 ||
                enemyIndex >= data.Enemies.Count)
            {
                return "";
            }

            string name =
                data.Enemies[enemyIndex].Name;

            if (string.IsNullOrWhiteSpace(name))
            {
                name =
                    "Enemy " +
                    (enemyIndex + 1).ToString();
            }

            return name;
        }

        
        public void Dispose()
        {
        }
    }
}