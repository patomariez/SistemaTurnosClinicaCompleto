using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Servicios
{
    public class Autenticador
    {
        public string GenerarContraseñaTemporal(int longitud = 10)
        {
            const string caracteresValidos = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < longitud--)
            {
                res.Append(caracteresValidos[rnd.Next(caracteresValidos.Length)]);
            }
            return res.ToString();
        }

        public string HashContraseña(string contraseña)
        {
            return BCrypt.Net.BCrypt.HashPassword(contraseña);
        }

        public bool VerificarContraseña(string contraseñaIngresada, string hashGuardado)
        {
            return BCrypt.Net.BCrypt.Verify(contraseñaIngresada, hashGuardado);
        }
    }
}
