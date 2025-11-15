using System;

namespace CadastroEventos
{
    public class Evento
    {
        public required string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public required string Local { get; set; }
        public decimal CustoPorParticipante { get; set; }

        // Calcula duração igual apostila
        public int Duracao
        {
            get
            {
                TimeSpan diferenca = DataTermino - DataInicio;
                return diferenca.Days;
            }
        }

        // Calcula custo total igual apostila
        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}