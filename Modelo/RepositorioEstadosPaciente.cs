using Entidades.Core;
using Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioEstadosPaciente
    {
        private Context context;

        public RepositorioEstadosPaciente(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<EstadoPaciente> Listar()
        {
            return context.Estados_Paciente.ToList().AsReadOnly();
        }

        public void Agregar(EstadoPaciente estadoPaciente)
        {
            context.Estados_Paciente.Add(estadoPaciente);
            context.SaveChanges();
        }

        public void Modificar(EstadoPaciente estadoPaciente)
        {
            context.Estados_Paciente.Update(estadoPaciente);
            context.SaveChanges();
        }

        public void Eliminar(EstadoPaciente estadoPaciente)
        {
            context.Estados_Paciente.Remove(estadoPaciente);
            context.SaveChanges();
        }

        public EstadoPaciente BuscarEstadoPacientePorId(int id)
        {
            return context.Estados_Paciente.Find(id);
        }

        public bool EstadoPacienteRepetido(EstadoPaciente estadoPaciente)
        {
            return context.Estados_Paciente.Any(e => e.Nombre.Trim().ToLower() == estadoPaciente.Nombre.Trim().ToLower() && e.EstadoPacienteId != estadoPaciente.EstadoPacienteId);
        }

    }
}
