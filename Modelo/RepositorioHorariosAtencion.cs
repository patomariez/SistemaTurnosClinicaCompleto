using Entidades.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioHorariosAtencion
    {
        private Context context;

        public RepositorioHorariosAtencion(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public IReadOnlyCollection<HorarioAtencion> Listar()
        {
            return context.Horarios_Atencion
                  .Include(h => h.Medico)
                  .ThenInclude(m => m.Usuario)
                  .ToList();
        }

        public void Agregar(HorarioAtencion horario)
        {
            context.Horarios_Atencion.Add(horario);
            context.SaveChanges();
        }

        public void Modificar(HorarioAtencion horario)
        {
            context.Horarios_Atencion.Update(horario);
            context.SaveChanges();
        }

        public void Eliminar(HorarioAtencion horario)
        {
            context.Horarios_Atencion.Remove(horario);
            context.SaveChanges();
        }

        public HorarioAtencion BuscarHorarioPorId(int id)
        {
            return context.Horarios_Atencion
              .Include(h => h.Medico)
              .FirstOrDefault(h => h.HorarioAtencionId == id);
        }

        public HorarioAtencion ObtenerHorarioPorMedicoYDia(int idMedico, string dia)
        {
            return context.Horarios_Atencion.FirstOrDefault(h => h.MedicoId == idMedico && h.Dia == dia);
        }

    }
}
