using LabSemana3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabSemana3.Repositories
{
    public interface IContactoRepository
    {
        void Agregar(Contacto contacto);
        List<Contacto> ObtenerTodos();
        int Contar();
    }
}