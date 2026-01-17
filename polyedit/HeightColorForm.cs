using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace polyedit
{
    /// <summary>
    /// 高さ別色分け設定フォーム
    /// UIのみを担当し、Editor/Transactionは使用しない
    /// </summary>
    public partial class HeightColorForm : Form
    {
        private Color _outOfRangeColor = Color.Gray;
        private readonly ColorDialog _colorDialog;

        /// <summary>
        /// 設定結果を取得する
        /// </summary>
        public HeightColorSettings Settings { get; private set; }

        public HeightColorForm()
        {
            InitializeComponent();

            _colorDialog = new ColorDialog
            {
                AllowFullOpen = true,
                FullOpen = true
            };

            Settings = new HeightColorSettings();

            // イベントハンドラを登録
            buttonAddRange.Click += ButtonAddRange_Click;
            buttonExecute.Click += ButtonExecute_Click;
            buttonCancel.Click += ButtonCancel_Click;
            dataGridViewRanges.CellClick += DataGridViewRanges_CellClick;
            dataGridViewRanges.CellPainting += DataGridViewRanges_CellPainting;
            checkBoxOutOfRange.CheckedChanged += CheckBoxOutOfRange_CheckedChanged;
            panelOutOfRangeColor.Click += PanelOutOfRangeColor_Click;

            // 初期範囲を追加
            AddDefaultRanges();

            // 範囲外色パネルの初期色を設定
            panelOutOfRangeColor.BackColor = _outOfRangeColor;
        }

        /// <summary>
        /// デフォルトの範囲を追加
        /// </summary>
        private void AddDefaultRanges()
        {
            AddRangeRow(0.001, 10.0, Color.Red);
            AddRangeRow(10.0, 20.0, Color.Green);
            AddRangeRow(20.0, 50.0, Color.Blue);
        }

        /// <summary>
        /// 範囲行を追加
        /// </summary>
        private void AddRangeRow(double minHeight, double maxHeight, Color color)
        {
            int rowIndex = dataGridViewRanges.Rows.Add();
            var row = dataGridViewRanges.Rows[rowIndex];
            row.Cells[ColumnMinHeight.Index].Value = minHeight.ToString("F3");
            row.Cells[ColumnMaxHeight.Index].Value = maxHeight.ToString("F3");
            row.Cells[ColumnColor.Index].Tag = color;
            row.Cells[ColumnColor.Index].Style.BackColor = color;
        }

        /// <summary>
        /// 範囲追加ボタンクリック
        /// </summary>
        private void ButtonAddRange_Click(object? sender, EventArgs e)
        {
            // 最後の行の最大高さを取得して次の範囲の最小高さとする
            double lastMax = 0;
            if (dataGridViewRanges.Rows.Count > 0)
            {
                var lastRow = dataGridViewRanges.Rows[dataGridViewRanges.Rows.Count - 1];
                if (double.TryParse(lastRow.Cells[ColumnMaxHeight.Index].Value?.ToString(), out double val))
                {
                    lastMax = val;
                }
            }

            AddRangeRow(lastMax, lastMax + 10.0, Color.Yellow);
        }

        /// <summary>
        /// 実行ボタンクリック
        /// </summary>
        private void ButtonExecute_Click(object? sender, EventArgs e)
        {
            // 入力値を検証
            if (!ValidateInputs(out string? errorMessage))
            {
                MessageBox.Show(errorMessage, "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 設定を構築
            Settings = BuildSettings();

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// キャンセルボタンクリック
        /// </summary>
        private void ButtonCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// DataGridViewのセルクリック
        /// </summary>
        private void DataGridViewRanges_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 色セルがクリックされた場合
            if (e.ColumnIndex == ColumnColor.Index)
            {
                ShowColorDialogForCell(e.RowIndex);
            }
            // 削除ボタンがクリックされた場合
            else if (e.ColumnIndex == ColumnDelete.Index)
            {
                if (dataGridViewRanges.Rows.Count > 1)
                {
                    dataGridViewRanges.Rows.RemoveAt(e.RowIndex);
                }
                else
                {
                    MessageBox.Show("最低1つの範囲が必要です。", "削除できません", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 色選択ダイアログを表示
        /// </summary>
        private void ShowColorDialogForCell(int rowIndex)
        {
            var cell = dataGridViewRanges.Rows[rowIndex].Cells[ColumnColor.Index];
            if (cell.Tag is Color currentColor)
            {
                _colorDialog.Color = currentColor;
            }

            if (_colorDialog.ShowDialog() == DialogResult.OK)
            {
                cell.Tag = _colorDialog.Color;
                cell.Style.BackColor = _colorDialog.Color;
                dataGridViewRanges.InvalidateCell(cell);
            }
        }

        /// <summary>
        /// 色セルの描画をカスタマイズ
        /// </summary>
        private void DataGridViewRanges_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != ColumnColor.Index) return;

            var cell = dataGridViewRanges.Rows[e.RowIndex].Cells[ColumnColor.Index];
            if (cell.Tag is Color color)
            {
                e.PaintBackground(e.ClipBounds, true);

                // 色のプレビュー矩形を描画
                using (var brush = new SolidBrush(color))
                {
                    var rect = e.CellBounds;
                    rect.Inflate(-4, -4);
                    e.Graphics!.FillRectangle(brush, rect);
                    e.Graphics.DrawRectangle(Pens.Black, rect);
                }

                e.Handled = true;
            }
        }

        /// <summary>
        /// 範囲外チェックボックス変更
        /// </summary>
        private void CheckBoxOutOfRange_CheckedChanged(object? sender, EventArgs e)
        {
            bool enabled = checkBoxOutOfRange.Checked;
            panelOutOfRangeColor.Enabled = enabled;
            labelOutOfRangeColor.Enabled = enabled;
        }

        /// <summary>
        /// 範囲外色パネルクリック
        /// </summary>
        private void PanelOutOfRangeColor_Click(object? sender, EventArgs e)
        {
            if (!panelOutOfRangeColor.Enabled) return;

            _colorDialog.Color = _outOfRangeColor;
            if (_colorDialog.ShowDialog() == DialogResult.OK)
            {
                _outOfRangeColor = _colorDialog.Color;
                panelOutOfRangeColor.BackColor = _outOfRangeColor;
            }
        }

        /// <summary>
        /// 入力値を検証
        /// </summary>
        private bool ValidateInputs(out string? errorMessage)
        {
            errorMessage = null;

            if (dataGridViewRanges.Rows.Count == 0)
            {
                errorMessage = "少なくとも1つの範囲を設定してください。";
                return false;
            }

            for (int i = 0; i < dataGridViewRanges.Rows.Count; i++)
            {
                var row = dataGridViewRanges.Rows[i];

                // 最小高さの検証
                if (!double.TryParse(row.Cells[ColumnMinHeight.Index].Value?.ToString(), out double minHeight))
                {
                    errorMessage = $"行{i + 1}: 最小高さが不正です。";
                    return false;
                }

                // 最大高さの検証
                if (!double.TryParse(row.Cells[ColumnMaxHeight.Index].Value?.ToString(), out double maxHeight))
                {
                    errorMessage = $"行{i + 1}: 最大高さが不正です。";
                    return false;
                }

                // 範囲の妥当性
                if (minHeight >= maxHeight)
                {
                    errorMessage = $"行{i + 1}: 最小高さは最大高さより小さくしてください。";
                    return false;
                }

                // 色の検証
                if (row.Cells[ColumnColor.Index].Tag is not Color)
                {
                    errorMessage = $"行{i + 1}: 色が設定されていません。";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 設定を構築
        /// </summary>
        private HeightColorSettings BuildSettings()
        {
            var settings = new HeightColorSettings
            {
                ApplyToOutOfRange = checkBoxOutOfRange.Checked,
                OutOfRangeColor = checkBoxOutOfRange.Checked ? _outOfRangeColor : null
            };

            foreach (DataGridViewRow row in dataGridViewRanges.Rows)
            {
                double minHeight = double.Parse(row.Cells[ColumnMinHeight.Index].Value!.ToString()!);
                double maxHeight = double.Parse(row.Cells[ColumnMaxHeight.Index].Value!.ToString()!);
                Color color = (Color)row.Cells[ColumnColor.Index].Tag!;

                settings.Ranges.Add(new HeightColorRange(minHeight, maxHeight, color));
            }

            return settings;
        }
    }
}
