using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NoteManagerApp.Forms
{
    public partial class AddNoteForm : Form
    {
        public AddNoteForm()
        {
            InitializeComponent();

            ComboBoxOfPriority.TextChanged += IsTextChanged!;
            DTPDate.TextChanged += IsTextChanged!;
        }

        private void ButtonOfAddNote_Click(object sender, EventArgs e)
        {
            
        }

        private void IsTextChanged(object sender, EventArgs e)
        {
            ButtonOfAddNote.Enabled = !string.IsNullOrWhiteSpace(TextBoxOfName.Text) &&
                !string.IsNullOrWhiteSpace(ComboBoxOfPriority.Text) &&
                !string.IsNullOrWhiteSpace(DTPDate.Text);
        }
    }
}

