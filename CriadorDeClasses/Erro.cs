using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CriadorDeClasses
{
    internal class Erro
    {
        private static bool error;
        private static string menssagen;

        public static bool getError()
        {
            return error;
        }
        public static void setError(bool _error)
        {
            error = _error;
        }

        public static String getMenssagen()
        {
            return menssagen;
        }
        public static void setError(String _message)
        {
            error = true; menssagen = _message;
        }
    }
}
