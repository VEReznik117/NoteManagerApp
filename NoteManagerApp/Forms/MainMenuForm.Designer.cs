namespace NoteManagerApp
{
    partial class MainMenuForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DGVOfNotes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGVOfNotes).BeginInit();
            SuspendLayout();
            // 
            // DGVOfNotes
            // 
            DGVOfNotes.BackgroundColor = SystemColors.Control;
            DGVOfNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVOfNotes.Location = new Point(12, 12);
            DGVOfNotes.Name = "DGVOfNotes";
            DGVOfNotes.RowHeadersWidth = 62;
            DGVOfNotes.Size = new Size(768, 776);
            DGVOfNotes.TabIndex = 0;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aquamarine;
            ClientSize = new Size(1234, 939);
            Controls.Add(DGVOfNotes);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главное меню";
            ((System.ComponentModel.ISupportInitialize)DGVOfNotes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DGVOfNotes;
    }
}
