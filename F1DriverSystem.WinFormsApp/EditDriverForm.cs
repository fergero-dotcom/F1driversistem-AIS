using System;
using System.Windows.Forms;
using F1DriverSystem.Shared;

namespace F1DriverSystem.WinFormsApp
{
    /// <summary>
    /// Диалоговая форма добавления и редактирования гонщика (работает с DriverDto).
    /// </summary>
    public partial class EditDriverForm : Form
    {
        private readonly int driverId;

        /// <summary>Результат ввода пользователя в виде DTO.</summary>
        public DriverDto DriverResult { get; private set; }

        /// <summary>Создаёт форму; при редактировании заполняет поля данными из DTO.</summary>
        public EditDriverForm(DriverDto driver)
        {
            InitializeComponent();
            cmbTeamUnused.Visible = false;
            label3.Visible = false;
            if (driver != null)
            {
                driverId = driver.Id;
                txtName.Text = driver.Name;
                txtTeam.Text = driver.Team;
                txtPoints.Text = driver.Points.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int points;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Введите имя гонщика."); return; }
            if (string.IsNullOrWhiteSpace(txtTeam.Text))
            { MessageBox.Show("Введите команду."); return; }
            if (!int.TryParse(txtPoints.Text, out points) || points < 0)
            { MessageBox.Show("Очки должны быть целым неотрицательным числом."); return; }

            DriverResult = new DriverDto(driverId, txtName.Text.Trim(), txtTeam.Text.Trim(), points);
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
