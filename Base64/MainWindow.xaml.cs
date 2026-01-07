using System;
using System.Text;
using System.Windows;

namespace Base64Demo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnEncrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string plainText = txtInput.Text;
                byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                string base64 = Convert.ToBase64String(bytes);
                txtOutput.Text = base64;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加密失败：" + ex.Message);
            }
        }
        private void BtnDecrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string base64 = txtInput.Text;
                byte[] bytes = Convert.FromBase64String(base64);
                string plainText = Encoding.UTF8.GetString(bytes);
                txtOutput.Text = plainText;
            }
            catch (Exception ex)
            {
                MessageBox.Show("解密失败，请确认输入的是合法 Base64 字符串\n" + ex.Message);
            }
        }
    }
}
