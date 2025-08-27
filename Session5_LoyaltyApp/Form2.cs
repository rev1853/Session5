using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5_LoyaltyApp
{
    public partial class Form2 : Form
    {
        private readonly bool allowUpgrade;
        public int Result { get; set; } = -1;

        public Form2(bool allowUpgrade)
        {
            InitializeComponent();
            this.allowUpgrade = allowUpgrade;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Result = 3;
            Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            button3.Enabled = allowUpgrade;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Result = 2;
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Result = 1;
            Close();
        }
    }
}
