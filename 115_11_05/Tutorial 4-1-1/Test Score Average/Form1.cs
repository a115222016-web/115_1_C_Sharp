using System;
using System;
using System.Windows.Forms;

namespace Test_Score_Average
{
    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        private void compareButton_Click(object sender, EventArgs e)
        {
            if (string1TextBox.Text == string2TextBox.Text)
            {
                MessageBox.Show("兩個字串相同", "比較結果");
            }
            else
            {
                MessageBox.Show("兩個字串不同", "比較結果");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
