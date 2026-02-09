using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using LabSemana3.Models;

namespace LabSemana3.Repositories
{
    public class ContactoJsonRepository : IContactoRepository
    {
        private const string FilePath = "contactos.json";

        public void Agregar(Contacto contacto)
        {
            var lista = ObtenerTodos();
            lista.Add(contacto);
            Guardar(lista);
        }

        public List<Contacto> ObtenerTodos()
        {
            if (!File.Exists(FilePath))
                return new List<Contacto>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Contacto>>(json);
        }

        public int Contar() => ObtenerTodos().Count;

        private void Guardar(List<Contacto> contactos)
        {
            var json = JsonSerializer.Serialize(contactos, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(FilePath, json);
        }
    }
}