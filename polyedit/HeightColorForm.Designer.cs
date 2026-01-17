namespace polyedit
{
    partial class HeightColorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewRanges = new System.Windows.Forms.DataGridView();
            this.ColumnMinHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnMaxHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnColor = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColumnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.buttonAddRange = new System.Windows.Forms.Button();
            this.checkBoxOutOfRange = new System.Windows.Forms.CheckBox();
            this.panelOutOfRangeColor = new System.Windows.Forms.Panel();
            this.labelOutOfRangeColor = new System.Windows.Forms.Label();
            this.buttonExecute = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelOutOfRange = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRanges)).BeginInit();
            this.panelOutOfRange.SuspendLayout();
            this.SuspendLayout();
            //
            // dataGridViewRanges
            //
            this.dataGridViewRanges.AllowUserToAddRows = false;
            this.dataGridViewRanges.AllowUserToDeleteRows = false;
            this.dataGridViewRanges.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewRanges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRanges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnMinHeight,
            this.ColumnMaxHeight,
            this.ColumnColor,
            this.ColumnDelete});
            this.dataGridViewRanges.Location = new System.Drawing.Point(12, 35);
            this.dataGridViewRanges.Name = "dataGridViewRanges";
            this.dataGridViewRanges.RowHeadersVisible = false;
            this.dataGridViewRanges.RowTemplate.Height = 28;
            this.dataGridViewRanges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRanges.Size = new System.Drawing.Size(410, 180);
            this.dataGridViewRanges.TabIndex = 0;
            //
            // ColumnMinHeight
            //
            this.ColumnMinHeight.HeaderText = "最小高さ";
            this.ColumnMinHeight.Name = "ColumnMinHeight";
            this.ColumnMinHeight.Width = 100;
            //
            // ColumnMaxHeight
            //
            this.ColumnMaxHeight.HeaderText = "最大高さ";
            this.ColumnMaxHeight.Name = "ColumnMaxHeight";
            this.ColumnMaxHeight.Width = 100;
            //
            // ColumnColor
            //
            this.ColumnColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColumnColor.HeaderText = "色";
            this.ColumnColor.Name = "ColumnColor";
            this.ColumnColor.Text = "";
            this.ColumnColor.UseColumnTextForButtonValue = false;
            this.ColumnColor.Width = 120;
            //
            // ColumnDelete
            //
            this.ColumnDelete.HeaderText = "削除";
            this.ColumnDelete.Name = "ColumnDelete";
            this.ColumnDelete.Text = "×";
            this.ColumnDelete.UseColumnTextForButtonValue = true;
            this.ColumnDelete.Width = 50;
            //
            // buttonAddRange
            //
            this.buttonAddRange.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonAddRange.Location = new System.Drawing.Point(12, 221);
            this.buttonAddRange.Name = "buttonAddRange";
            this.buttonAddRange.Size = new System.Drawing.Size(100, 28);
            this.buttonAddRange.TabIndex = 1;
            this.buttonAddRange.Text = "範囲追加";
            this.buttonAddRange.UseVisualStyleBackColor = true;
            //
            // checkBoxOutOfRange
            //
            this.checkBoxOutOfRange.AutoSize = true;
            this.checkBoxOutOfRange.Location = new System.Drawing.Point(3, 3);
            this.checkBoxOutOfRange.Name = "checkBoxOutOfRange";
            this.checkBoxOutOfRange.Size = new System.Drawing.Size(210, 19);
            this.checkBoxOutOfRange.TabIndex = 2;
            this.checkBoxOutOfRange.Text = "範囲外のオブジェクトも処理する";
            this.checkBoxOutOfRange.UseVisualStyleBackColor = true;
            //
            // panelOutOfRangeColor
            //
            this.panelOutOfRangeColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOutOfRangeColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelOutOfRangeColor.Enabled = false;
            this.panelOutOfRangeColor.Location = new System.Drawing.Point(68, 28);
            this.panelOutOfRangeColor.Name = "panelOutOfRangeColor";
            this.panelOutOfRangeColor.Size = new System.Drawing.Size(60, 24);
            this.panelOutOfRangeColor.TabIndex = 3;
            //
            // labelOutOfRangeColor
            //
            this.labelOutOfRangeColor.AutoSize = true;
            this.labelOutOfRangeColor.Enabled = false;
            this.labelOutOfRangeColor.Location = new System.Drawing.Point(23, 32);
            this.labelOutOfRangeColor.Name = "labelOutOfRangeColor";
            this.labelOutOfRangeColor.Size = new System.Drawing.Size(31, 15);
            this.labelOutOfRangeColor.TabIndex = 4;
            this.labelOutOfRangeColor.Text = "色:";
            //
            // buttonExecute
            //
            this.buttonExecute.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExecute.Location = new System.Drawing.Point(236, 325);
            this.buttonExecute.Name = "buttonExecute";
            this.buttonExecute.Size = new System.Drawing.Size(90, 30);
            this.buttonExecute.TabIndex = 5;
            this.buttonExecute.Text = "実行";
            this.buttonExecute.UseVisualStyleBackColor = true;
            //
            // buttonCancel
            //
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(332, 325);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 30);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "キャンセル";
            this.buttonCancel.UseVisualStyleBackColor = true;
            //
            // labelTitle
            //
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(12, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(143, 15);
            this.labelTitle.TabIndex = 7;
            this.labelTitle.Text = "高さ範囲と色の設定";
            //
            // panelOutOfRange
            //
            this.panelOutOfRange.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelOutOfRange.Controls.Add(this.checkBoxOutOfRange);
            this.panelOutOfRange.Controls.Add(this.labelOutOfRangeColor);
            this.panelOutOfRange.Controls.Add(this.panelOutOfRangeColor);
            this.panelOutOfRange.Location = new System.Drawing.Point(12, 255);
            this.panelOutOfRange.Name = "panelOutOfRange";
            this.panelOutOfRange.Size = new System.Drawing.Size(410, 60);
            this.panelOutOfRange.TabIndex = 8;
            //
            // HeightColorForm
            //
            this.AcceptButton = this.buttonExecute;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(434, 367);
            this.Controls.Add(this.panelOutOfRange);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonExecute);
            this.Controls.Add(this.buttonAddRange);
            this.Controls.Add(this.dataGridViewRanges);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HeightColorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "高さ別色分け設定";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRanges)).EndInit();
            this.panelOutOfRange.ResumeLayout(false);
            this.panelOutOfRange.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewRanges;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnMinHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnMaxHeight;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnColor;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnDelete;
        private System.Windows.Forms.Button buttonAddRange;
        private System.Windows.Forms.CheckBox checkBoxOutOfRange;
        private System.Windows.Forms.Panel panelOutOfRangeColor;
        private System.Windows.Forms.Label labelOutOfRangeColor;
        private System.Windows.Forms.Button buttonExecute;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelOutOfRange;
    }
}
