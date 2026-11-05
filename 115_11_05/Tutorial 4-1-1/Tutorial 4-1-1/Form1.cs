using System;
using System.Windows.Forms;

namespace Tutorial_4_1_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 初始化元件
            this.Text = "命名規則應用";

            // 添加 label 元件
            Label label1 = new Label();
            label1.Text = "字串1";
            label1.Location = new System.Drawing.Point(20, 20);
            label1.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(label1);

            Label label2 = new Label();
            label2.Text = "字串2";
            label2.Location = new System.Drawing.Point(20, 60);
            label2.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(label2);

            // 添加 textbox 元件
            TextBox textBox1 = new TextBox();
            textBox1.Text = "";
            textBox1.Location = new System.Drawing.Point(140, 20);
            textBox1.Size = new System.Drawing.Size(120, 20);
            this.Controls.Add(textBox1);

            TextBox textBox2 = new TextBox();
            textBox2.Text = "";
            textBox2.Location = new System.Drawing.Point(140, 60);
            textBox2.Size = new System.Drawing.Size(120, 20);
            this.Controls.Add(textBox2);

            // 添加 button 元件
            Button buttonCompare = new Button();
            buttonCompare.Text = "比較";
            buttonCompare.Location = new System.Drawing.Point(20, 110);
            buttonCompare.Size = new System.Drawing.Size(80, 30);
            buttonCompare.Click += new EventHandler(ButtonCompare_Click);
            this.Controls.Add(buttonCompare);

            Button buttonExit = new Button();
            buttonExit.Text = "離開";
            buttonExit.Location = new System.Drawing.Point(120, 110);
            buttonExit.Size = new System.Drawing.Size(80, 30);
            buttonExit.Click += new EventHandler(ButtonExit_Click);
            this.Controls.Add(buttonExit);
        }

        private void ButtonCompare_Click(object sender, EventArgs e)
        {
            // 比較邏輯
            string str1 = textBox1.Text;
            string str2 = textBox2.Text;
            if (str1 == str2)
            {
                MessageBox.Show("字串相等");
            }
            else
            {
                MessageBox.Show("字串不相等");
            }
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
