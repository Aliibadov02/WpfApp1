using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace XorEncryptor
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource cts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            if (dlg.ShowDialog() == true)
            {
                txtFile.Text = dlg.FileName;
            }
        }

        private async void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFile.Text) || !File.Exists(txtFile.Text))
            {
                MessageBox.Show("Fayl seçilməyib!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Parol daxil edin!");
                return;
            }

            string filePath = txtFile.Text;
            string password = txtPassword.Password;

            cts = new CancellationTokenSource();
            progressBar.Value = 0;

            try
            {
                await Task.Run(() =>
                {
                    byte[] fileBytes = File.ReadAllBytes(filePath);
                    byte[] key = Encoding.UTF8.GetBytes(password);

                    for (int i = 0; i < fileBytes.Length; i++)
                    {
                        if (cts.Token.IsCancellationRequested) return;

                        fileBytes[i] = (byte)(fileBytes[i] ^ key[i % key.Length]);

                        Dispatcher.Invoke(() =>
                        {
                            progressBar.Value = (i + 1) * 100 / fileBytes.Length;
                        });
                    }
                    File.WriteAllBytes(filePath, fileBytes);
                }, cts.Token);

                MessageBox.Show("Proses tamamlandı!");
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("İş dayandırıldı (Cancel).");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            cts?.Cancel();
        }
    }
}
