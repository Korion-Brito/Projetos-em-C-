using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CriadorDeClasses
{
    internal class CriadorDeClassesBLL
    {
        public static void validaDados(CriadorDeClasses1 cg)//cg = codigo gerado
        {
                Erro.setError(false);
                if (cg.getNomeClasse() == null || cg.getNomeClasse().Length == 0)
                {
                    Erro.setError("Insira o nome da classe,pois a mesma não pode ser vazia");
                    
                }
                else if (cg.getNomeClasse() == " " || !Regex.IsMatch(cg.getNomeClasse(), @"^[a-zA-Z0-9]+$"))
                {
                    Erro.setError("A classe de ter um nome escrito ou numerico");
                    
                }
                else
                {
                    List<string> lecg = cg.getElementosClasse();//lecg = lista de elementos do codigo gerado
                    for (int i = 0; i < lecg.Count; i++)
                    {
                        if (lecg[i] == null || lecg[i].Length == 0)
                        {
                            Erro.setError("Não pode aver elemento com nome vaio ");
                            return;
                        }
                        else if (lecg[i] == " " || !Regex.IsMatch(lecg[i], @"^[a-zA-Z0-9]+$"))
                        {
                            Erro.setError("O nome do elemento deve ser escrito ou numerico");
                            return;
                        }
                    }
                }
            
        }
    }
}
