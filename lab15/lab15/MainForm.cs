using lab15;
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace lab15
{
    public partial class MainForm : Form
    {
        private TextBox txtHost, txtUser, txtPass;
        private Button btnConnect, btnSettings, btnUpload, btnDelete, btnMkdir;
        private TreeView treeViewFiles;
        private string configFile = "config.txt";

        public MainForm()
        {
            SetupUI();
            LoadConfig();
        }

        private void SetupUI()
        {
            this.Text = "FTP Client";
            this.Size = new Size(600, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblHost = new Label() { Text = "Хост:", Location = new Point(10, 15), AutoSize = true };
            txtHost = new TextBox() { Location = new Point(90, 12), Width = 200 };

            Label lblUser = new Label() { Text = "Логін:", Location = new Point(10, 45), AutoSize = true };
            txtUser = new TextBox() { Location = new Point(90, 42), Width = 200 };

            Label lblPass = new Label() { Text = "Пароль:", Location = new Point(10, 75), AutoSize = true };
            txtPass = new TextBox() { Location = new Point(90, 72), Width = 200, PasswordChar = '*' };

            btnConnect = new Button() { Text = "Підключитися", Location = new Point(310, 10), Width = 120, Height = 40 };
            btnConnect.Click += BtnConnect_Click;

            btnSettings = new Button() { Text = "Налаштування", Location = new Point(440, 10), Width = 120, Height = 40 };
            btnSettings.Click += BtnSettings_Click;

            // --- НОВІ КНОПКИ ---
            btnUpload = new Button() { Text = "Завантажити", Location = new Point(310, 60), Width = 80, Height = 30 };
            btnUpload.Click += BtnUpload_Click;

            btnDelete = new Button() { Text = "Видалити", Location = new Point(395, 60), Width = 80, Height = 30 };
            btnDelete.Click += BtnDelete_Click;

            btnMkdir = new Button() { Text = "Створити папку", Location = new Point(480, 60), Width = 100, Height = 30 };
            btnMkdir.Click += BtnMkdir_Click;

            treeViewFiles = new TreeView() { Location = new Point(10, 100), Size = new Size(560, 320) };

            this.Controls.Add(lblHost); this.Controls.Add(txtHost);
            this.Controls.Add(lblUser); this.Controls.Add(txtUser);
            this.Controls.Add(lblPass); this.Controls.Add(txtPass);
            this.Controls.Add(btnConnect); this.Controls.Add(btnSettings);

            // Додаємо нові кнопки на форму
            this.Controls.Add(btnUpload); this.Controls.Add(btnDelete); this.Controls.Add(btnMkdir);
            this.Controls.Add(treeViewFiles);
        }

        private void LoadConfig()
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

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm();
            settingsForm.ShowDialog();
            LoadConfig();
        }

        // КОМАНДА: LIST (Отримання списку)
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                treeViewFiles.Nodes.Clear();
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(txtHost.Text);
                request.Credentials = new NetworkCredential(txtUser.Text, txtPass.Text);
                request.Method = WebRequestMethods.Ftp.ListDirectory;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    TreeNode rootNode = new TreeNode(txtHost.Text);
                    treeViewFiles.Nodes.Add(rootNode);

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        rootNode.Nodes.Add(new TreeNode(line));
                    }
                    rootNode.Expand();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        // КОМАНДА: STOR (Завантаження файлу на сервер)
        private void BtnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string ftpUrl = txtHost.Text;
                    if (!ftpUrl.EndsWith("/")) ftpUrl += "/";
                    ftpUrl += Path.GetFileName(ofd.FileName);

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                    request.Credentials = new NetworkCredential(txtUser.Text, txtPass.Text);
                    request.Method = WebRequestMethods.Ftp.UploadFile;

                    byte[] fileContents = File.ReadAllBytes(ofd.FileName);
                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(fileContents, 0, fileContents.Length);
                    }
                    MessageBox.Show("Файл успішно завантажено!");
                    BtnConnect_Click(null, null); // Оновлюємо список
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження: " + ex.Message);
                }
            }
        }

        // КОМАНДА: DELE (Видалення файлу)
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (treeViewFiles.SelectedNode != null && treeViewFiles.SelectedNode.Parent != null)
            {
                try
                {
                    string ftpUrl = txtHost.Text;
                    if (!ftpUrl.EndsWith("/")) ftpUrl += "/";
                    ftpUrl += treeViewFiles.SelectedNode.Text;

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                    request.Credentials = new NetworkCredential(txtUser.Text, txtPass.Text);
                    request.Method = WebRequestMethods.Ftp.DeleteFile;

                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    {
                        MessageBox.Show("Файл видалено!");
                        BtnConnect_Click(null, null); // Оновлюємо список
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка видалення: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Спочатку виберіть файл у списку (TreeView)!");
            }
        }

        // КОМАНДА: MKD (Створення папки)
        private void BtnMkdir_Click(object sender, EventArgs e)
        {
            string folderName = Microsoft.VisualBasic.Interaction.InputBox("Введіть назву нової папки:", "Створення папки", "NewFolder");
            if (!string.IsNullOrWhiteSpace(folderName))
            {
                try
                {
                    string ftpUrl = txtHost.Text;
                    if (!ftpUrl.EndsWith("/")) ftpUrl += "/";
                    ftpUrl += folderName;

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                    request.Credentials = new NetworkCredential(txtUser.Text, txtPass.Text);
                    request.Method = WebRequestMethods.Ftp.MakeDirectory;

                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    {
                        MessageBox.Show("Папку створено!");
                        BtnConnect_Click(null, null); // Оновлюємо список
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка створення папки: " + ex.Message);
                }
            }
        }
    }
}