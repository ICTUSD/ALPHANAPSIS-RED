using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Utilitarios
{
    public static class Constantes
    {
        private const int SEMILLA_VECTOR = 20161231;
        private const int SEMILLA_CLAVE = 20161225;
 

        public static byte[] ValorVector
        {
            get
            {
                byte[] valorVector = new byte[16];

                Random random = new Random(SEMILLA_VECTOR);
                random.NextBytes(valorVector);

                return valorVector;
            }
        }

        public static byte[] ValorLlave
        {
            get
            {
                byte[] valorVector = new byte[16];

                Random random = new Random(SEMILLA_CLAVE);
                random.NextBytes(valorVector);

                return valorVector;
            }
        }
    }
}
