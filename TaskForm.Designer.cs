namespace WindowsFormsApp1
{
    partial class TaskForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textTitle;
        private System.Windows.Forms.TextBox textField;
        private System.Windows.Forms.TextBox textAssigned;
        private System.Windows.Forms.DateTimePicker dateTimePicker;
        private System.Windows.Forms.ComboBox comboStatus;
        private System.Windows.Forms.TextBox textNotes;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textTitle = new System.Windows.Forms.TextBox();
            this.textField = new System.Windows.Forms.TextBox();
            this.textAssigned = new System.Windows.Forms.TextBox();
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.comboStatus = new System.Windows.Forms.ComboBox();
            this.textNotes = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Text = "Название:";
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.AutoSize = true;
            // 
            // textTitle
            // 
            this.textTitle.Location = new System.Drawing.Point(110, 12);
            this.textTitle.Width = 300;
            // 
            // label2
            // 
            this.label2.Text = "Участок/Поле:";
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.AutoSize = true;
            // 
            // textField
            // 
            this.textField.Location = new System.Drawing.Point(110, 42);
            this.textField.Width = 200;
            // 
            // label3
            // 
            this.label3.Text = "Ответственный:";
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.AutoSize = true;
            // 
            // textAssigned
            // 
            this.textAssigned.Location = new System.Drawing.Point(110, 72);
            this.textAssigned.Width = 200;
            // 
            // label4
            // 
            this.label4.Text = "Дата:";
            this.label4.Location = new System.Drawing.Point(12, 105);
            this.label4.AutoSize = true;
            // 
            // dateTimePicker
            // 
            this.dateTimePicker.Location = new System.Drawing.Point(110, 102);
            this.dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // label5
            // 
            this.label5.Text = "Статус:";
            this.label5.Location = new System.Drawing.Point(12, 135);
            this.label5.AutoSize = true;
            // 
            // comboStatus
            // 
            this.comboStatus.Location = new System.Drawing.Point(110, 132);
            this.comboStatus.Width = 150;
            this.comboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // textNotes
            // 
            this.textNotes.Location = new System.Drawing.Point(15, 165);
            this.textNotes.Multiline = true;
            this.textNotes.Width = 395;
            this.textNotes.Height = 80;
            // 
            // btnOK
            // 
            this.btnOK.Text = "OK";
            this.btnOK.Location = new System.Drawing.Point(245, 255);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(320, 255);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // TaskForm
            // 
            this.ClientSize = new System.Drawing.Size(430, 300);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textTitle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textField);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textAssigned);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePicker);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboStatus);
            this.Controls.Add(this.textNotes);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Задача";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}