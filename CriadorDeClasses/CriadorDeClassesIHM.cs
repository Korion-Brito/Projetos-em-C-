using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CriadorDeClasses
{
    public partial class CriadorDeClassesIHM : Form
    {
        public CriadorDeClassesIHM()
        {
            InitializeComponent();
        }

        String nomeClasse;
        List<String> elementosClasse = new List<String>();

        private void btInserir_Click(object sender, EventArgs e)
        {
            nomeClasse = txNomeClasse.Text;
            ltcodigoGerado.Items.Add(nomeClasse);
            btElementoClasse.Enabled = true;
        }

        private void btElementoClasse_Click(object sender, EventArgs e)
        {
            if (txElementoClasse.TextLength != 0)
            {
                elementosClasse.Add(txElementoClasse.Text);
                ltcodigoGerado.Items.Add(txElementoClasse.Text);
                txElementoClasse.Clear();
            }
            else
            {
                MessageBox.Show("O campo de elemento da classe não pode estar vazio.");

            }

        }

        private void btGerarClasse_Click(object sender, EventArgs e)
        {
            CriadorDeClasses1 codigo = new CriadorDeClasses1(nomeClasse, elementosClasse);
            CriadorDeClassesBLL.validaDados(codigo);
            if (Erro.getError())
            {
                MessageBox.Show(Erro.getMenssagen());
            }
            else
            {
                rtxCodigoGerado.Enabled = true;
                rtxCodigoGerado.Visible = true;
                rtxCodigoGerado.Text = codigo.GerarCodigo();

                string pasta = @"C:\GeradorDeClasses";
                Directory.CreateDirectory(pasta);
                string caminhoArquivo = Path.Combine(pasta, codigo.FormatarElementoMaiusculo(nomeClasse) + ".cs");
                File.WriteAllText(caminhoArquivo, codigo.GerarCodigo());
            }
            
        }

        private void btApagar_Click(object sender, EventArgs e)
        {
            string caminho = Path.Combine(@"C:\GeradorDeClasses", txDelete.Text + ".cs");
        
            try
            {
                if (File.Exists(caminho))
                {
                    File.Delete(caminho);
                    MessageBox.Show("Arquivo apagado com sucesso");
                    rtxCodigoGerado.Enabled = false;
                    rtxCodigoGerado.Visible = false;
                    txElementoClasse.Clear();
                    txNomeClasse.Clear();
                }
                else
                {
                    MessageBox.Show("Arquivo não existe");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao apagar arquivo: " + ex.Message);
            }
        }
        

        private void lbDelete_Click(object sender, EventArgs e)
        {

        }
    }
   
}
