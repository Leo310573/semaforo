using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projSemaforo
{
    public partial class Form1 : Form
    {
        // 1 = Vermelho | 2 = Amarelo | 3 = Verde
        private byte estadoRua1 = 1;
        private byte estadoRua2 = 1;

        public Form1()
        {
            InitializeComponent();
            AtualizarSemaforos();
        }

        private void AtualizarSemaforos()
        {
            picRua1.Image = GetImagem(estadoRua1);
            picRua2.Image = GetImagem(estadoRua2);

            textBox1.Text = $"Rua1={estadoRua1}  Rua2={estadoRua2}";
        }

        private System.Drawing.Image GetImagem(byte estado)
        {
            if (estado == 1) return Properties.Resources.vermelho;
            if (estado == 2) return Properties.Resources.amarelo;
            return Properties.Resources.verde;
        }

        // ===== RUA 1 =====

        private void button1_Click(object sender, EventArgs e)
        {
            // Vermelho Rua 1
            estadoRua1 = 1;
            AtualizarSemaforos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Amarelo Rua 1 → Rua 2 fica Vermelha
            estadoRua1 = 2;
            estadoRua2 = 1;
            AtualizarSemaforos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Verde Rua 1 → Rua 2 obrigatoriamente Vermelha
            estadoRua1 = 3;
            estadoRua2 = 1;
            AtualizarSemaforos();
        }

        // ===== RUA 2 =====

        private void button4_Click(object sender, EventArgs e)
        {
            // Vermelho Rua 2
            estadoRua2 = 1;
            AtualizarSemaforos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Amarelo Rua 2 → Rua 1 fica Vermelha
            estadoRua2 = 2;
            estadoRua1 = 1;
            AtualizarSemaforos();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Verde Rua 2 → Rua 1 obrigatoriamente Vermelha
            estadoRua2 = 3;
            estadoRua1 = 1;
            AtualizarSemaforos();
        }
    }
}

}

