using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Errorbackground
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }
        private void ERROR1221()
        {
            long i = 0;
            for (int j = 0; j < 1000000; j++)
            {
                i += j;
                this.Text =i.ToString();
            }
            foreach (var item in this.Controls)
            {
                BackColor = Color.Red;
                BackColor = Color.Green;
                BackColor = Color.Blue;
                BackColor = Color.Yellow;
                BackColor = Color.Orange;
                BackColor = Color.Purple;
                BackColor = Color.Cyan;
            }

        }

        private void Errorbutton_Click(object sender, EventArgs e)
        {
            ERROR1221();
        }
    }
}
