using Entidades.Personas;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class RepositorioPersonas
    {
        private Context context;

        public RepositorioPersonas(Context contextCompartido)
        {
            context = contextCompartido;
        }

        public void Agregar(Persona persona)
        {
            context.Personas.Add(persona);
            context.SaveChanges();
        }

        public void Modificar(Persona persona)
        {
            context.Personas.Update(persona);
            context.SaveChanges();
        }

        public void Eliminar(Persona persona)
        {
            context.Personas.Remove(persona);
            context.SaveChanges();
        }

        public IReadOnlyCollection<Persona> Listar()
        {
            return context.Personas
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.EstadoUsuario)
                .Include(p => p.Paciente)
                .Include(p => p.Medico)
                .ToList()
                .AsReadOnly();
        }

        public Persona? BuscarPersonaPorId(int idPersona)
        {
            return context.Personas
                .Include(p => p.Usuario)
                .Include(p => p.Paciente)
                .Include(p => p.Medico)
                .FirstOrDefault(p => p.PersonaId == idPersona);
        }

        public Persona? BuscarPersonaPorDni(int dni)
        {
            return context.Personas
                .Include(p => p.Usuario)
                .Include(p => p.Paciente)
                .Include(p => p.Medico)
                .FirstOrDefault(p => p.Dni == dni);
        }

        public Persona? BuscarPersonaPorUsuarioId(int idUsuario)
        {
            return context.Personas
                .Include(p => p.Usuario)
                .Include(p => p.Paciente)
                .Include(p => p.Medico)
                .FirstOrDefault(p => p.UsuarioId == idUsuario);
        }

        public Persona? BuscarPersonaPorMail(string mail)
        {
            if (string.IsNullOrWhiteSpace(mail))
            {
                return null;
            }

            return context.Personas
                .Include(p => p.Usuario)
                .Include(p => p.Paciente)
                .Include(p => p.Medico)
                .FirstOrDefault(p => p.Mail != null && p.Mail.Trim().ToLower() == mail.Trim().ToLower());
        }

        public bool DniRepetido(Persona personaAValidar)
        {
            return context.Personas.Any(p => p.Dni == personaAValidar.Dni && p.PersonaId != personaAValidar.PersonaId);
        }

        public bool MailRepetido(Persona personaAValidar)
        {
            if (string.IsNullOrWhiteSpace(personaAValidar.Mail))
            {
                return false;
            }

            return context.Personas.Any(p => p.Mail != null && p.Mail.Trim().ToLower() == personaAValidar.Mail.Trim().ToLower() && p.PersonaId != personaAValidar.PersonaId);
        }
    }
}
