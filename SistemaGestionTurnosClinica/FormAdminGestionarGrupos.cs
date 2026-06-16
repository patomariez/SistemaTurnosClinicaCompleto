using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestionTurnosClinica
{
    public partial class FormAdminGestionarGrupos : Form
    {
        public FormAdminGestionarGrupos()
        {
            InitializeComponent();
            GestorDeEstilo.AplicarEstiloMedico(this);
        }
    }
}
