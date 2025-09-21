using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppHotel.Models
{
    public class Hospedagem
    {
        public Quarto QuartoSelecionado { get; set; }

        public int QntAdultos { get; set; }
        public int QntCriancas { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }

        public int Estadia
        {
            get => DataCheckOut.Subtract(DataCheckIn).Days;
        }
        public double ValorTotal
        {
            get
            {
                double valor_adultos = (QuartoSelecionado.ValorDiariaAdulto * QntAdultos);
                double valor_crianças = (QuartoSelecionado.ValorDiariaCrianca * QntCriancas);
                double total = (valor_adultos + valor_crianças) * Estadia;
                return total;
            }
        }
    }
}
