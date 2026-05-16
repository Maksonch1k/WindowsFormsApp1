using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private BindingList<AgriTask> _tasks;
        private BindingSource _source;

        public Form1()
        {
            InitializeComponent();
            _tasks = new BindingList<AgriTask>(Storage.Load());
            _source = new BindingSource { DataSource = _tasks };
            dataGridViewTasks.AutoGenerateColumns = false;
            dataGridViewTasks.DataSource = _source;

            comboFilterStatus.Items.AddRange(new[] { "Все", "Планируется", "Выполняется", "Завершено", "Отменено" });
            comboFilterStatus.SelectedIndex = 0;

            ApplyColumns();
        }

        private void ApplyColumns()
        {
            dataGridViewTasks.Columns.Clear();
            dataGridViewTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Название", DataPropertyName = "Title", Width = 200 });
            dataGridViewTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Поле", DataPropertyName = "Field", Width = 120 });
            dataGridViewTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ответственный", DataPropertyName = "AssignedTo", Width = 140 });
            dataGridViewTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "Date", Width = 90 });
            dataGridViewTasks.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", Width = 100 });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new TaskForm())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _tasks.Add(dlg.Task);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_source.Current is AgriTask selected)
            {
                var copy = new AgriTask
                {
                    Id = selected.Id,
                    Title = selected.Title,
                    Field = selected.Field,
                    AssignedTo = selected.AssignedTo,
                    Date = selected.Date,
                    Status = selected.Status,
                    Notes = selected.Notes
                };
                using (var dlg = new TaskForm(copy))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        // update selected
                        selected.Title = dlg.Task.Title;
                        selected.Field = dlg.Task.Field;
                        selected.AssignedTo = dlg.Task.AssignedTo;
                        selected.Date = dlg.Task.Date;
                        selected.Status = dlg.Task.Status;
                        selected.Notes = dlg.Task.Notes;
                        _source.ResetBindings(false);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_source.Current is AgriTask selected)
            {
                if (MessageBox.Show("Удалить выбранную задачу?", "Подтвердите", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _tasks.Remove(selected);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Storage.Save(_tasks.ToList());
            MessageBox.Show("Данные сохранены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            var list = Storage.Load();
            _tasks = new BindingList<AgriTask>(list);
            _source.DataSource = _tasks;
            dataGridViewTasks.DataSource = _source;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var all = Storage.Load();
            IEnumerable<AgriTask> filtered = all;

            if (comboFilterStatus.SelectedItem != null && comboFilterStatus.SelectedItem.ToString() != "Все")
                filtered = filtered.Where(t => t.Status == comboFilterStatus.SelectedItem.ToString());

            if (!string.IsNullOrWhiteSpace(textFilterField.Text))
                filtered = filtered.Where(t => t.Field != null && t.Field.IndexOf(textFilterField.Text, StringComparison.OrdinalIgnoreCase) >= 0);

            if (checkFilterDate.Checked)
            {
                var dt = dateFilter.Value.Date;
                filtered = filtered.Where(t => t.Date.Date == dt);
            }

            _tasks = new BindingList<AgriTask>(filtered.ToList());
            _source.DataSource = _tasks;
            dataGridViewTasks.DataSource = _source;
        }
    }
}
