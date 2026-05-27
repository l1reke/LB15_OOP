using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace lab15
{
    public partial class SettingsForm : Form
    {
        private TextBox txtHost, txtUser, txtPass;
        private Button btnSave;
        private string configFile = "config.txt";

        public SettingsForm()
        {
            SetupUI();
            LoadSettings();
        }

        private void SetupUI()
        {
            this.Text = "Налаштування FTP";
            this.Size = new Size(350, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblHost = new Label() { Text = "Хост:", Location = new Point(20, 20), AutoSize = true };
            txtHost = new TextBox() { Location = new Point(100, 18), Width = 200 };

            Label lblUser = new Label() { Text = "Логін:", Location = new Point(20, 50), AutoSize = true };
            txtUser = new TextBox() { Location = new Point(100, 48), Width = 200 };

            Label lblPass = new Label() { Text = "Пароль:", Location = new Point(20, 80), AutoSize = true };
            txtPass = new TextBox() { Location = new Point(100, 78), Width = 200, PasswordChar = '*' };

            btnSave = new Button() { Text = "Зберегти", Location = new Point(100, 115), Width = 100, Height = 30 };
            btnSave.Click += BtnSave_Click;

            this.Controls.Add(lblHost); this.Controls.Add(txtHost);
            this.Controls.Add(lblUser); this.Controls.Add(txtUser);
            this.Controls.Add(lblPass); this.Controls.Add(txtPass);
            this.Controls.Add(btnSave);
        }

        private void LoadSettings()
        {
            if (File.Exists(configFile))
            {
                string[] lines = File.ReadAllLines(configFile);
                if (lines.Length >= 3)
                {
                    txtHost.Text = lines[0];
                    txtUser.Text = lines[1];
                    txtPass.Text = lines[2];
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string[] settings = { txtHost.Text, txtUser.Text, txtPass.Text };
            File.WriteAllLines(configFile, settings);
            MessageBox.Show("Налаштування збережено!");
            this.Close();
        }
    }
}