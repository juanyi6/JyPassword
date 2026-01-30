using common;
using System;
using System.IO;
using System.Windows.Forms;

namespace pwd
{
    public partial class Form2 : Form
    {
        public string pwdFilePath = System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/JYPassword/pwd.jypassword";
        public string lockFilePath = System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/JYPassword/lock.jypassword";
        public Form2()
        {
            InitializeComponent();
            Setting.ready_quit = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pwd = textBox1.Text;
            if (pwd.Length < 5) {
                MessageBox.Show("锁定密码长度不得小于5位", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(lockFilePath))
            {
                if (SetPassword(pwd))
                {
                    Form1 Form1 = new Form1(pwd, this);
                    Form1.Show();
                    this.Hide();
                }
                
            }
            else
            {
                string verify = VerifyPassword(pwd);
                if (verify == "right")
                {
                    Form1 Form1 = new Form1(pwd,this);
                    Form1.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("密码错误","提示",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
                
        }
        public bool SetPassword(string password)
        {
            try
            {
                if (!File.Exists(lockFilePath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(lockFilePath));
                    var file = File.Create(lockFilePath);
                    file.Close();
                }
                if (File.Exists(lockFilePath))
                {
                    string enc_password = AESHelper.AESEncrypt(password, "JyPassword");
                    File.WriteAllText(lockFilePath, enc_password);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public string VerifyPassword(string password)
        {
            try
            {
                if (File.Exists(lockFilePath))
                {
                    string enc_password = File.ReadAllText(lockFilePath);
                    string dec_password = AESHelper.AESDecrypt(enc_password, "JyPassword");
                    if(password == dec_password)
                    {
                        Setting.is_lock = false;
                        textBox1.Text = "";
                        return "right";
                    }
                    else
                    {
                        return "wrong";
                    }
                }
                else
                {
                    return "none";
                }
            }
            catch
            {
                return "none";
            }
        }
        private void Main_Closing(object sender, FormClosingEventArgs e)
        {
            if (!Setting.ready_quit)
            {
                this.Hide();
                this.ShowInTaskbar = false;
                e.Cancel = true;
            }
            else
            {
                e.Cancel = false;
            }
        }
    }
}
