using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>
    /// Главное представление (View в MVP): отображает DriverDto и генерирует события для Presenter.
    /// Не имеет прямой связи с Model или бизнес-логикой.
    /// </summary>
    public partial class MainForm : Form, IMainView
    {
        public event EventHandler LoadDriversRequested;
        public event EventHandler AddDriverRequested;
        public event EventHandler EditDriverRequested;
        public event EventHandler DeleteDriverRequested;
        public event EventHandler FilterByTeamRequested;
        public event EventHandler ResetFilterRequested;
        public event EventHandler CalculateAverageRequested;

        public MainForm()
        {
            InitializeComponent();
            cmbFilterTeam.DropDownStyle = ComboBoxStyle.DropDown;
        }

        public DriverDto SelectedDriver
        {
            get
            {
                if (dataGridViewDrivers.CurrentRow == null) return null;
                return dataGridViewDrivers.CurrentRow.DataBoundItem as DriverDto;
            }
        }

        public string FilterTeam
        {
            get { return cmbFilterTeam.Text; }
        }

        public void SetTeams(IReadOnlyList<string> teams)
        {
            cmbFilterTeam.Items.Clear();
            if (teams != null)
                cmbFilterTeam.Items.AddRange(teams.Cast<object>().ToArray());
        }

        public void ShowDrivers(IReadOnlyList<DriverDto> drivers)
        {
            dataGridViewDrivers.DataSource = null;
            dataGridViewDrivers.DataSource = drivers != null ? drivers.ToList() : new List<DriverDto>();
            dataGridViewDrivers.ReadOnly = true;
            dataGridViewDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dataGridViewDrivers.Columns["Id"] != null) dataGridViewDrivers.Columns["Id"].HeaderText = "ID";
            if (dataGridViewDrivers.Columns["Name"] != null) dataGridViewDrivers.Columns["Name"].HeaderText = "Гонщик";
            if (dataGridViewDrivers.Columns["Team"] != null) dataGridViewDrivers.Columns["Team"].HeaderText = "Команда";
            if (dataGridViewDrivers.Columns["Points"] != null) dataGridViewDrivers.Columns["Points"].HeaderText = "Очки";
        }

        public void ShowAveragePoints(double average)
        {
            lblAvgPoints.Text = "Среднее количество очков: " + average.ToString("F2");
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public bool RequestDriverInput(DriverDto initial, out DriverDto result)
        {
            using (EditDriverForm form = new EditDriverForm(initial))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    result = form.DriverResult;
                    return true;
                }
            }
            result = null;
            return false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddDriverRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditDriverRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteDriverRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            FilterByTeamRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            ResetFilterRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnCalculateAvg_Click(object sender, EventArgs e)
        {
            CalculateAverageRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
