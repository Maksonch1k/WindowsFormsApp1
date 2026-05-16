using System;
using System.Windows.Forms;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1
{
    public partial class TaskForm : Form
    {
        public AgriTask Task { get; private set; }

        public TaskForm()
        {
            InitializeComponent();
            comboStatus.Items.AddRange(new[] { "Планируется", "Выполняется", "Завершено", "Отменено" });
            comboStatus.SelectedIndex = 0;
            dateTimePicker.Value = DateTime.Today;
        }

        public TaskForm(AgriTask task) : this()
        {
            Task = task;
            textTitle.Text = task.Title;
            textField.Text = task.Field;
            textAssigned.Text = task.AssignedTo;
            dateTimePicker.Value = task.Date;
            comboStatus.Text = task.Status;
            textNotes.Text = task.Notes;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textTitle.Text))
            {
                MessageBox.Show("Введите название задачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Task == null)
                Task = new AgriTask();

            Task.Title = textTitle.Text.Trim();
            Task.Field = textField.Text.Trim();
            Task.AssignedTo = textAssigned.Text.Trim();
            Task.Date = dateTimePicker.Value.Date;
            Task.Status = comboStatus.Text;
            Task.Notes = textNotes.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}