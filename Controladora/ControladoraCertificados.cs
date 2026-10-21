using Entidades.Core;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraCertificados
    {
        private static ControladoraCertificados instancia;

        public static ControladoraCertificados Instancia
        {
            get
            {
                if (instancia == null)
                {
                    return instancia = new ControladoraCertificados();
                }

                return instancia;
            }
        }

        public Certificado BuscarCertificadoPorId(int id)
        {
            using (var context = new Context())
            {
                var repositorioCertificados = new RepositorioCertificados(context);
                return repositorioCertificados.BuscarCertificadoPorId(id);
            }
        }
    }
}
