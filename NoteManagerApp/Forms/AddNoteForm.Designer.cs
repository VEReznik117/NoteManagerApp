namespace NoteManagerApp.Forms
{
    partial class AddNoteForm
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
            LabelOfAddNote = new Label();
            TextBoxOfName = new TextBox();
            ComboBoxOfPriority = new ComboBox();
            DTPDate = new DateTimePicker();
            LabelOfName = new Label();
            LabelOfPriority = new Label();
            LabelOfDate = new Label();
            ButtonOfAddNote = new Button();
            ButtonOfCancel = new Button();
            SuspendLayout();
            // 
            // LabelOfAddNote
            // 
            LabelOfAddNote.AutoSize = true;
            LabelOfAddNote.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelOfAddNote.Location = new Point(170, 91);
            LabelOfAddNote.Name = "LabelOfAddNote";
            LabelOfAddNote.Size = new Size(434, 54);
            LabelOfAddNote.TabIndex = 0;
            LabelOfAddNote.Text = "Добавление заметки";
            // 
            // TextBoxOfName
            // 
            TextBoxOfName.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TextBoxOfName.Location = new Point(359, 217);
            TextBoxOfName.Name = "TextBoxOfName";
            TextBoxOfName.Size = new Size(379, 45);
            TextBoxOfName.TabIndex = 1;
            TextBoxOfName.TextChanged += IsTextChanged;
            // 
            // ComboBoxOfPriority
            // 
            ComboBoxOfPriority.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ComboBoxOfPriority.FormattingEnabled = true;
            ComboBoxOfPriority.Location = new Point(359, 296);
            ComboBoxOfPriority.Name = "ComboBoxOfPriority";
            ComboBoxOfPriority.Size = new Size(379, 46);
            ComboBoxOfPriority.TabIndex = 2;
            // 
            // DTPDate
            // 
            DTPDate.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DTPDate.Location = new Point(359, 380);
            DTPDate.Name = "DTPDate";
            DTPDate.Size = new Size(379, 45);
            DTPDate.TabIndex = 3;
            // 
            // LabelOfName
            // 
            LabelOfName.AutoSize = true;
            LabelOfName.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelOfName.Location = new Point(99, 217);
            LabelOfName.Name = "LabelOfName";
            LabelOfName.Size = new Size(170, 45);
            LabelOfName.TabIndex = 4;
            LabelOfName.Text = "Название";
            // 
            // LabelOfPriority
            // 
            LabelOfPriority.AutoSize = true;
            LabelOfPriority.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelOfPriority.Location = new Point(99, 294);
            LabelOfPriority.Name = "LabelOfPriority";
            LabelOfPriority.Size = new Size(191, 45);
            LabelOfPriority.TabIndex = 5;
            LabelOfPriority.Text = "Приоритет";
            // 
            // LabelOfDate
            // 
            LabelOfDate.AutoSize = true;
            LabelOfDate.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelOfDate.Location = new Point(99, 380);
            LabelOfDate.Name = "LabelOfDate";
            LabelOfDate.Size = new Size(241, 45);
            LabelOfDate.TabIndex = 6;
            LabelOfDate.Text = "Напоминание";
            // 
            // ButtonOfAddNote
            // 
            ButtonOfAddNote.FlatAppearance.BorderColor = Color.Black;
            ButtonOfAddNote.FlatAppearance.BorderSize = 4;
            ButtonOfAddNote.FlatAppearance.MouseDownBackColor = Color.Gray;
            ButtonOfAddNote.FlatAppearance.MouseOverBackColor = Color.LightGray;
            ButtonOfAddNote.FlatStyle = FlatStyle.Flat;
            ButtonOfAddNote.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            ButtonOfAddNote.Location = new Point(107, 489);
            ButtonOfAddNote.Name = "ButtonOfAddNote";
            ButtonOfAddNote.Size = new Size(257, 73);
            ButtonOfAddNote.TabIndex = 7;
            ButtonOfAddNote.Text = "Добавить";
            ButtonOfAddNote.UseVisualStyleBackColor = true;
            ButtonOfAddNote.Click += ButtonOfAddNote_Click;
            // 
            // ButtonOfCancel
            // 
            ButtonOfCancel.FlatAppearance.BorderColor = Color.Black;
            ButtonOfCancel.FlatAppearance.BorderSize = 4;
            ButtonOfCancel.FlatAppearance.MouseDownBackColor = Color.Gray;
            ButtonOfCancel.FlatAppearance.MouseOverBackColor = Color.LightGray;
            ButtonOfCancel.FlatStyle = FlatStyle.Flat;
            ButtonOfCancel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            ButtonOfCancel.Location = new Point(387, 489);
            ButtonOfCancel.Name = "ButtonOfCancel";
            ButtonOfCancel.Size = new Size(280, 73);
            ButtonOfCancel.TabIndex = 8;
            ButtonOfCancel.Text = "Отменить";
            ButtonOfCancel.UseVisualStyleBackColor = true;
            // 
            // AddNoteForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(798, 715);
            Controls.Add(ButtonOfCancel);
            Controls.Add(ButtonOfAddNote);
            Controls.Add(LabelOfDate);
            Controls.Add(LabelOfPriority);
            Controls.Add(LabelOfName);
            Controls.Add(DTPDate);
            Controls.Add(ComboBoxOfPriority);
            Controls.Add(TextBoxOfName);
            Controls.Add(LabelOfAddNote);
            Name = "AddNoteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавление новой заметки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelOfAddNote;
        private TextBox TextBoxOfName;
        private ComboBox ComboBoxOfPriority;
        private DateTimePicker DTPDate;
        private Label LabelOfName;
        private Label LabelOfPriority;
        private Label LabelOfDate;
        private Button ButtonOfAddNote;
        private Button ButtonOfCancel;
    }
}