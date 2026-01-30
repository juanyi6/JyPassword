using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using common;
using System.Text;
using System.Windows.Forms;

namespace pwd
{
    public partial class Form1 : Form
    {
        // 常量定义
        DateTime lastWriteTime;
        int label1_left = 13, label2_left = 158, label3_left = 400;
        int label_top = 8;
        int textbox1_left = 56, textbox2_left = 198, textbox3_left = 440;
        int textbox_top = 5, topadd = 50;
        int textbox1_width = 100, textbox2_width = 200, textbox3_width = 223;
        int textbox_height = 21;
        int button1_left = 668, button2_left = 698, button3_left = 740;
        int button_top = 1;
        int button_width = 26, button_height = 23;

        string newlab1_text = "网站", newlab2_text = "账号", newlab3_text = "密码";
        
        Font font = new Font("宋体", 12f, FontStyle.Regular);

        string lockpwd = "";

        Form2 Form2;
        public string pwdFilePath = System.Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/JYPassword/pwd.jypassword";

        // 控件组存储结构，记录组ID和位置
        private List<ControlGroup> controlGroups = new List<ControlGroup>();

        private int nextGroupId = 1;

        public Form1(string pwd,Form2 form2)
        {
            InitializeComponent();
            lockpwd = pwd;
            Form2 = form2;
            Setting.ready_quit = false;
            if (!Setting.notifyiconCreate)
            {
                notifyIcon1.Visible = true;
                Setting.notifyiconCreate = true;
            }
            

            if (!File.Exists(pwdFilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(pwdFilePath));
                var file = File.Create(pwdFilePath);
                file.Close();
            }
            else
            {
                load_data(pwdFilePath, true);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddControlGroup();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedButton && clickedButton.Tag != null)
            {
                int groupId = (int)clickedButton.Tag;
                RemoveControlGroup(groupId);
            }
        }

        private void AddControlGroup(string website = "", string username = "", string password = "", string remark = "")
        {
            int groupId = nextGroupId++;
            int currentLabelTop;
            int currentTextboxTop;
            int currentButtonTop;

            if (controlGroups.Count == 0)
            {
                // 如果是第一个控件组，使用初始位置
                currentLabelTop = label_top;
                currentTextboxTop = textbox_top;
                currentButtonTop = button_top;
            }
            else
            {
                // 否则，总是添加到最底部，基于面板中最后一个控件的位置计算
                var lastControl = panel1.Controls[panel1.Controls.Count - 1];
                int baseTop = lastControl.Top + topadd; // 统一使用topadd作为间距

                currentLabelTop = baseTop;
                currentTextboxTop = baseTop - 3; // 保持与标签的微小偏移
                currentButtonTop = baseTop - 4; // 保持与文本框的微小偏移
            }


            Console.WriteLine(currentTextboxTop);

            var group = new ControlGroup
            {
                GroupId = groupId,
                LabelTop = currentLabelTop,
                TextboxTop = currentTextboxTop,
                ButtonTop = currentButtonTop
            };

            // 创建控件
            var newlab1 = CreateLabel($"newLab1-{groupId}", currentLabelTop, label1_left, newlab1_text);
            var newlab2 = CreateLabel($"newLab2-{groupId}", currentLabelTop, label2_left, newlab2_text);
            var newlab3 = CreateLabel($"newLab3-{groupId}", currentLabelTop, label3_left, newlab3_text);

            var newtextbox1 = CreateTextBox($"newTextbox1-{groupId}", currentTextboxTop, textbox1_left, textbox1_width, website);
            var newtextbox2 = CreateTextBox($"newTextbox2-{groupId}", currentTextboxTop, textbox2_left, textbox2_width, username);
            var newtextbox3 = CreateTextBox($"newTextbox3-{groupId}", currentTextboxTop, textbox3_left, textbox3_width, password);

            var newbutton1 = CreateButton($"newButton1-{groupId}", "+", currentButtonTop, button1_left, button1_Click);
            var newbutton2 = CreateButton($"newButton2-{groupId}", "-", currentButtonTop, button2_left, button2_Click);
            newbutton2.Tag = groupId;
            var newbutton3 = CreateButton($"newButton3-{groupId}", "📝", currentButtonTop, button3_left, (sender, e) =>
            {
                // 获取当前组的备注
                var currentGroup = controlGroups.FirstOrDefault(g => g.GroupId == groupId);
                if (currentGroup != null)
                {
                    using (var inputDialog = new Form())
                    {
                        inputDialog.Text = "备注";
                        inputDialog.Width = 400;
                        inputDialog.Height = 500;
                        inputDialog.StartPosition = FormStartPosition.CenterParent;

                        var textBox = new TextBox
                        {
                            Text = currentGroup.Remark ?? "",
                            Multiline = true,
                            Dock = DockStyle.Fill
                        };

                        var okButton = new Button { Text = "确定", DialogResult = DialogResult.OK };
                        var cancelButton = new Button { Text = "取消", DialogResult = DialogResult.Cancel };

                        var buttonPanel = new FlowLayoutPanel
                        {
                            Dock = DockStyle.Bottom,
                            FlowDirection = FlowDirection.RightToLeft
                        };
                        buttonPanel.Controls.Add(okButton);
                        buttonPanel.Controls.Add(cancelButton);

                        inputDialog.Controls.Add(textBox);
                        inputDialog.Controls.Add(buttonPanel);

                        if (inputDialog.ShowDialog() == DialogResult.OK)
                        {
                            MessageBox.Show("备注修改成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            currentGroup.Remark = textBox.Text;  // 只有点击"确定"才更新
                        }
                    }
                }
            });

            // 设置初始备注
            group.Remark = remark;

            // 添加到组（不需要添加备注文本框）
            group.Controls.AddRange(new Control[] { newlab1, newlab2, newlab3, newtextbox1, newtextbox2, newtextbox3, newbutton1, newbutton2, newbutton3 });
            controlGroups.Add(group);

            // 添加到面板
            panel1.Controls.AddRange(group.Controls.ToArray());

            UpdateButtonVisibility();

            Point newPoint = new Point(0,9999999);
            panel1.AutoScrollPosition = newPoint;
        }

        private void RemoveControlGroup(int groupId)
        {
            DialogResult result =  MessageBox.Show("您确定要删除这个密码么？\n如果您确定删除，请点击【是】。\n如果您误操作，请点击【否】", "提示",MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) {
                return;
            }
            var groupToRemove = controlGroups.FirstOrDefault(g => g.GroupId == groupId);
            if (groupToRemove != null)
            {
                int removedIndex = controlGroups.FindIndex(g => g.GroupId == groupId);
                int removedTop = groupToRemove.LabelTop; // 记录被删除组的位置

                // 移除控件
                foreach (var control in groupToRemove.Controls)
                {
                    panel1.Controls.Remove(control);
                    control.Dispose();
                }

                // 从列表中移除
                controlGroups.Remove(groupToRemove);

                // 重新计算下方所有控件的位置
                for (int i = removedIndex; i < controlGroups.Count; i++)
                {
                    var group = controlGroups[i];

                    // 统一使用被删除组的位置作为基准，避免累积误差
                    group.LabelTop = removedTop + (i - removedIndex) * topadd;
                    group.TextboxTop = group.LabelTop + (textbox_top - label_top); // 保持原有偏移
                    group.ButtonTop = group.LabelTop + (button_top - label_top); // 保持原有偏移

                    // 更新控件位置
                    foreach (var control in group.Controls)
                    {
                        if (control is Label)
                            control.Top = group.LabelTop;
                        else if (control is TextBox)
                            control.Top = group.TextboxTop;
                        else if (control is Button)
                            control.Top = group.ButtonTop;
                    }
                }

                // 调整滚动位置，确保内容可见
                if (panel1.VerticalScroll.Visible && panel1.VerticalScroll.Value > 0)
                {
                    int newScrollValue = Math.Max(0, panel1.VerticalScroll.Value - topadd);
                    panel1.AutoScrollPosition = new Point(0, newScrollValue);
                }

                UpdateButtonVisibility();
            }
        }




        //主按钮控制
        private void UpdateButtonVisibility()
        {
            button1.Visible = (controlGroups.Count == 0);
        }

        private Label CreateLabel(string name, int top, int left, string text)
        {
            return new Label
            {
                Name = name,
                Top = top,
                Left = left,
                AutoSize = true,
                Font = font,
                Text = text
            };
        }

        private TextBox CreateTextBox(string name, int top, int left, int width,string text)
        {
            return new TextBox
            {
                Name = name,
                Top = top,
                Left = left,
                Width = width,
                Height = textbox_height,
                Font = font,
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                Text = text
            };
        }

        private Button CreateButton(string name, string text, int top, int left, EventHandler clickHandler)
        {
            var button = new Button
            {
                Name = name,
                Text = text,
                Top = top,
                Left = left,
                Width = button_width,
                Height = button_height,
                Font = font,
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                FlatStyle = FlatStyle.Flat  // 扁平化样式
            };

            // 如果是备注按钮，设置特殊样式
            if (name.Contains("newButton3"))
            {
                button.BackColor = Color.LightGray;
                button.FlatAppearance.BorderSize = 0;
                button.Width = 40;  // 稍微宽一点
            }

            button.Click += clickHandler;
            return button;
        }

        //导入
        private void button2_Click_1(object sender, EventArgs e)
        {
            FileDialog FileDialog = new OpenFileDialog();
            FileDialog.Title = "请选择密码本";
            FileDialog.Filter = "文本文件|*.txt|所有文件(*.*)|*.*";
            if (FileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string fileName = FileDialog.FileName;
                load_data(fileName);

            }
        }

        private void load_data(string fileName,bool isenc = false)
        {
            if (File.Exists(fileName))
            {
                lastWriteTime = File.GetLastWriteTime(fileName);
                label3.Text = "上次保存时间：" + lastWriteTime;
                string[] readtext = File.ReadAllLines(fileName);
                foreach (string texts in readtext)
                {
                    try
                    {
                        string temp_texts = texts;
                        if (isenc)
                        {
                            temp_texts = AESHelper.AESDecrypt(temp_texts, lockpwd);
                        }
                        if (temp_texts != null) {
                            string[] text = temp_texts.Split('|');
                            AddControlGroup(
                                text.Length > 0 ? text[0] : "",
                                text.Length > 1 ? text[1] : "",
                                text.Length > 2 ? text[2] : "",
                                text.Length > 3 ? text[3] : "");  // 加载备注信息
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
            }
            else
            {
                MessageBox.Show("未找到密码本文件，本次操作取消", "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //保存
        private void button4_Click(object sender, EventArgs e)
        {
            save_data(pwdFilePath,true);
            lastWriteTime = File.GetLastWriteTime(pwdFilePath);
            label3.Text = "上次保存时间：" + lastWriteTime;
        }

        private void save_data(string filePath,bool isenc = false)
        {
            // 使用StringBuilder高效构建字符串
            StringBuilder sb = new StringBuilder();

            // 遍历所有控件组
            foreach (var group in controlGroups)
            {
                // 获取当前组的三个文本框
                TextBox txtTitle = group.Controls.OfType<TextBox>()
                    .FirstOrDefault(t => t.Name.StartsWith("newTextbox1"));
                TextBox txtAccount = group.Controls.OfType<TextBox>()
                    .FirstOrDefault(t => t.Name.StartsWith("newTextbox2"));
                TextBox txtPassword = group.Controls.OfType<TextBox>()
                    .FirstOrDefault(t => t.Name.StartsWith("newTextbox3"));

                // 如果三个文本框都存在且非空
                if (txtTitle != null && txtAccount != null && txtPassword != null)
                {
                    // 按格式拼接：网站名|账号|密码
                    string pwd = $"{txtTitle.Text}|{txtAccount.Text}|{txtPassword.Text}|{group.Remark}";
                    if (isenc) {
                        pwd = AESHelper.AESEncrypt(pwd, lockpwd);
                    }
                    
                    sb.AppendLine(pwd);
                }
            }

            try
            {
                // 写入文件
                File.WriteAllText(filePath, sb.ToString());
                MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //另存为
        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog FileDialog = new SaveFileDialog();
            FileDialog.Title = "请选择密码本导出位置";
            FileDialog.Filter = "文本文件|*.txt";
            FileDialog.FileName = "password.txt";
            if (FileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string fileName = FileDialog.FileName;
                save_data(fileName);

            }
        }

        // 点击托盘图标显示出窗体
        private void notifyIcon_Click(object sender, EventArgs e)
        {
            // 需要将事件转换成鼠标事件
            MouseEventArgs mouseEvent = (MouseEventArgs)e;
            if (mouseEvent.Button == MouseButtons.Left) // 点击左键才弹出
            {
                //没有锁定，则显示Form1
                if (!Setting.is_lock) {
                    this.Show();
                }
                else
                {
                    Form2.Show();
                }
            }
        }


        // 点击右上角X时仅隐藏窗体不退出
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

        // 在托盘图标右键点菜单“显示界面”时显示窗体
        private void showWindowMenuItem_Click(object sender, EventArgs e)
        {
            //没有锁定，则显示Form1
            if (!Setting.is_lock)
            {
                this.Show();
            }
            else
            {
                Form2.Show();
            }
        }
        //锁定
        private void lockWindowMenuItem_Click(Object sender, EventArgs e)
        {
            // 隐藏所有打开的窗体
            foreach (Form form in Application.OpenForms)
            {
                form.Hide();
            }
            Form2.Show();
            Setting.is_lock = true;
        }

        // 在托盘图标右键点菜单“退出”时退出程序
        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Setting.ready_quit = true;
            Application.Exit();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            // 指定要打开的网页地址
            string target = "http://jyblog.cn";

            // 使用Process类的Start方法打开默认浏览器
            System.Diagnostics.Process.Start(target);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("本软件由倦意独立开发\n" +
                "首发网站:https://jyblog.cn 今后也会在这里更新软件\n" +
                "市面上有很多密码本软件，但是都有一个缺点就是太复杂了，本软件主打一个简单明了，傻瓜式操作，帮助您快速保存若干密码。\n\n" +
                "点击【增加】按钮开始增加新密码本。\n" +
                "点击【导入密码本】按钮开始导入之前导出的密码本。当然您也可以手动导入txt文本，格式：[网站名]|[账号]|[密码]\n" +
                "点击【导出密码本】按钮即可导出所有的密码，即使您以后不使用本软件也可以保存之前使用过的密码\n" +
                "点击【保存密码本】按钮即可保存密码，下次打开软件后自动显示之前的密码\n请注意：如果没有点【保存密码本】则不会保存任何数据到数据库！可能会导致您的密码丢失。增加密码后请务必点击此按钮", "说明",MessageBoxButtons.OK);
        }
    }

    // 控件组类
    public class ControlGroup
    {
        public int GroupId { get; set; }
        public int LabelTop { get; set; }
        public int TextboxTop { get; set; }
        public int ButtonTop { get; set; }
        public string Remark { get; set; }  // 新增备注字段
        public List<Control> Controls { get; } = new List<Control>();
    }
    public class Setting
    {
        public static bool is_lock { get; set; }
        public static bool ready_quit { get; set; }
        public static bool notifyiconCreate { get; set; }
    }
}
