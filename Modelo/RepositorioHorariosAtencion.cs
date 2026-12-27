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

        public IReadOnlyCollection<HorarioAtencion> Listar()
        {
            return context.Horarios_Atencion
                .Include(h => h.Medico)
                    .ThenInclude(m => m.Persona)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<HorarioAtencion> ListarPorIdUsuarioMedico(int idUsuarioMedico)
        {
            return context.Horarios_Atencion
                .Include(h => h.Medico)
                    .ThenInclude(m => m.Persona)
                        .ThenInclude(p => p.Usuario)
                .Where(h => h.Medico.Persona.UsuarioId == idUsuarioMedico)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<HorarioAtencion> ListarPorIdMedico(int idMedico)
        {
            return context.Horarios_Atencion
                .Include(h => h.Medico)
                    .ThenInclude(m => m.Persona)
                        .ThenInclude(p => p.Usuario)
                .Where(h => h.MedicoId == idMedico)
                .ToList()
                .AsReadOnly();
        }

        public HorarioAtencion BuscarHorarioPorId(int id)
        {
            return context.Horarios_Atencion
                .Include(h => h.Medico)
                .FirstOrDefault(h => h.HorarioAtencionId == id);
        }

        public List<HorarioAtencion> ObtenerHorarioPorMedicoYDia(int idMedico, string dia)
        {
            return context.Horarios_Atencion
                .Where(h => h.MedicoId == idMedico && h.Dia == dia)
                .OrderBy(h => h.HoraInicio)
                .ToList();
        }

        public bool MedicoTieneHorarios(int idMedico)
        {
            return context.Horarios_Atencion.Any(h => h.MedicoId == idMedico);
        }

        public bool HorarioSolapado(HorarioAtencion horario)
        {
            return context.Horarios_Atencion.Any(h => h.MedicoId == horario.MedicoId && h.Dia == horario.Dia && h.HorarioAtencionId != horario.HorarioAtencionId && (horario.HoraInicio < h.HoraFin && horario.HoraFin > h.HoraInicio));
        }
    }
}
