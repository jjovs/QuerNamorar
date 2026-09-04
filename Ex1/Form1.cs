using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ex1
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonNao_MouseEnter(object sender, EventArgs e)
        {
            int maxX = Math.Max(0, this.ClientSize.Width - buttonNao.Width);
            int maxY = Math.Max(0, this.ClientSize.Height - buttonNao.Height);

            int novoX = rnd.Next(0, maxX + 1);
            int novoY = rnd.Next(0, maxY + 1);

            buttonNao.Location = new Point(novoX, novoY);
            buttonNao.BringToFront(); 
        }

        private void buttonSim_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Eu sabia! Vamos ser muito felizes juntos!",
                "❤️",
                MessageBoxButtons.OK,
                MessageBoxIcon.None
            );
        }

        private void buttonNao_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Ahh, não vale! Tenta de novo",
                "Quase!",
                MessageBoxButtons.OK,
                MessageBoxIcon.None
            );
        }
    }
}