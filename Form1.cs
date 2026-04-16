using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jogoDaVelha
{
    public partial class Form1 : Form
    {

        private bool _vezDoX = true;

        private int _jogadas = 0;


        public Form1()
        {
            InitializeComponent();
        }

        private void BotaoGrid_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (botaoClicado.Text != "") return;

           
            if (_vezDoX)
            {
                botaoClicado.Text = "X";
                botaoClicado.BackColor = Color.Green; 
            }
            else
            {
                botaoClicado.Text = "O";
                botaoClicado.BackColor = Color.Red; 
            }

            _jogadas++;

            if (VerificarVencedor())
            {
                
                string vencedor = _vezDoX ? "X" : "O";
                MessageBox.Show($"Fim de jogo! O jogador {vencedor} venceu!", "Temos um Vencedor",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ZerarTabuleiro(); 
            }
            
            else if (_jogadas == 9)
            {
                MessageBox.Show("Deu Velha! O jogo empatou.", "Empate", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                ZerarTabuleiro();
            }
            
            else
            {
                _vezDoX = !_vezDoX; 
                lblVez.Text = $"Vez do Jogador: {(_vezDoX ? "X" : "O")}";
            }
        }

        private bool VerificarVencedor()
        {
           
            if (ChecarTrinca(btn1, btn2, btn3)) return true;
            if (ChecarTrinca(btn4, btn5, btn6)) return true;
            if (ChecarTrinca(btn7, btn8, btn9)) return true;
           
            if (ChecarTrinca(btn1, btn4, btn7)) return true;
            if (ChecarTrinca(btn2, btn5, btn8)) return true;
            if (ChecarTrinca(btn3, btn6, btn9)) return true;
            

            if (ChecarTrinca(btn1, btn5, btn9)) return true;
            if (ChecarTrinca(btn3, btn5, btn7)) return true;
            
            return false;
        }

        private bool ChecarTrinca(Button b1, Button b2, Button b3)
        {
            
            if (b1.Text == "") return false;
            
            return (b1.Text == b2.Text && b2.Text == b3.Text);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ZerarTabuleiro();
        }

        private void ZerarTabuleiro()
        {
            Button[] botoes = { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };

            foreach (var btn in botoes)
            {
                btn.Text = "";
                btn.BackColor = SystemColors.Control; 
                                                      
            }
            
            _vezDoX = true;
            _jogadas = 0;
            lblVez.Text = "Vez do Jogador: X";
        }
    }
}
