using Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioCertificados
    {
        private Context context;

        public RepositorioCertificados(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public Certificado BuscarCertificadoPorId(int id)
        {
            return context.Certificados.FirstOrDefault(c => c.CertificadoId == id);
        }
    }
}
