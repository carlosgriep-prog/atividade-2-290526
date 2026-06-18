using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ativadade_2_290526.Models
{
    public class Veiculo
{
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public DateTime HoraEntrada { get; set; }

    public Veiculo(string placa, string modelo, DateTime horaEntrada)
    {
        Placa = placa.ToUpper();
        Modelo = modelo;
        HoraEntrada = horaEntrada;
    }
}
}