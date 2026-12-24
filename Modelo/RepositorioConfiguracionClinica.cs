using Entidades.Parámetros;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioConfiguracionClinica
    {
        private Context context;

        public RepositorioConfiguracionClinica(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public ConfiguracionClinica ObtenerConfiguracion()
        {
            return context.Configuraciones_Clinica.FirstOrDefault()!;
        }

        public void Modificar(ConfiguracionClinica configuracion)
        {
            context.Configuraciones_Clinica.Update(configuracion);
            context.SaveChanges();
        }
    }
}
