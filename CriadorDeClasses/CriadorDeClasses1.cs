using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CriadorDeClasses
{
    internal class CriadorDeClasses1
    {
        private String nomeClasse;
        private List<String> elementosClasse;//ADICONAR UM METODO QUE DEIXA A PREIMEIRA LETRA DA CLASSE MAIUSCULA E OS ELEMENTOS DA CLASSE COM A PRIMEIRA LETRA MINUSCULA

        public CriadorDeClasses1(String _nomeClasse, List<String> _listaElementos)
        {
            this.nomeClasse = _nomeClasse;
            this.elementosClasse = _listaElementos;
        }

        public string getNomeClasse()
        {
            return nomeClasse;
        }

        public List<string> getElementosClasse()
        {
            return elementosClasse;
        }

        public string FormatarElementoMaiusculo(string texto)//Metodo para applicar as boas praticas de programação no nome da classe e GETTER e SETTER
        {
            texto = texto.ToLower();//deixa o texto todo em minusculo
            return char.ToUpper(texto[0]) + texto.Substring(1);//deixa a primeira letra do texto em maiusculo
        }

        string FormatarElementoMinusculo(string texto)//Metodo para applicar as boas praticas de programação no elementos
        {
            return texto.ToLower();//deixa o elemento todo em minusculo
        }
        public String GerarCodigo()//metodo para gerar codigo
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("public class " + FormatarElementoMaiusculo(nomeClasse));
            sb.Append("\n{\n");
            
            foreach (String elemento in elementosClasse)//Gerar os atributos
            {
                sb.Append("private string " + FormatarElementoMinusculo(elemento) + ";\n");
            }

            sb.Append("\n");
            sb.Append("public " + FormatarElementoMaiusculo(nomeClasse) + "(");//Gerar o construtor
            foreach (String elemento in elementosClasse)
            {
                sb.Append("string _" + FormatarElementoMinusculo(elemento));
                if (elemento != elementosClasse.Last())
                {
                    sb.Append(", ");
                }
            }
            sb.Append(")\n{\n");
            foreach (String elemento in elementosClasse)
            {
                sb.Append(FormatarElementoMinusculo(elemento) + " = _" + FormatarElementoMinusculo(elemento) + ";\n");
            }
            sb.Append("}\n\n");

            foreach (String elemento in elementosClasse)//Gerar os métodos get e set
            {
                sb.Append("public string get" + FormatarElementoMaiusculo(elemento) + "(){\n");
                sb.Append("return " + FormatarElementoMinusculo(elemento) + ";\n}\n");

                sb.Append("public void set" + FormatarElementoMaiusculo(elemento) + "(string _" + FormatarElementoMinusculo(elemento) + "){\n");
                sb.Append(FormatarElementoMinusculo(elemento) + " = _" + FormatarElementoMinusculo(elemento) + ";\n}\n\n");
            }
            
            sb.Append("}");

            return sb.ToString();
        }
    }
}
