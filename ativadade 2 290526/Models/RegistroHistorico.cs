using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ativadade_2_290526.Models
{
   public class RegistroHistorico
{
    public string Placa { get; set; }
    public string Modelo { get; set; }
    public DateTime HoraEntrada { get; set; }
    public DateTime HoraSaida { get; set; }
    public TimeSpan TempoEstacionado { get; set; }
    public decimal ValorPago { get; set; }

    public RegistroHistorico(
        string placa,
        string modelo,
        DateTime horaEntrada,
        DateTime horaSaida,
        TimeSpan tempoEstacionado,
        decimal valorPago)
    {
        Placa = placa;
        Modelo = modelo;
        HoraEntrada = horaEntrada;
        HoraSaida = horaSaida;
        TempoEstacionado = tempoEstacionado;
        ValorPago = valorPago;
    }
}
}