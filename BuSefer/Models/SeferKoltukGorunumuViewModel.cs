using System;
using System.Collections.Generic;

namespace BuSefer.Models
{
    public class SeferKoltukGorunumuViewModel
    {
        public int SeferID { get; set; }
        public string FirmaAdi { get; set; }
        public string GuzergahAdi { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public TimeSpan KalkisZamani { get; set; }
        public string Plaka { get; set; }
        public string OtobusModelAdi { get; set; }

        public string KoltukDuzeni { get; set; }
        public int KoltukSayisi { get; set; }

        public int DoluKoltukSayisi { get; set; }
        public decimal ToplamGelir { get; set; }
        public double DolulukYuzde { get; set; }

        public int SolKoltuk { get; set; }
        public int SagKoltuk { get; set; }

        public List<SeatCellViewModel> Seats { get; set; } = new List<SeatCellViewModel>();
    }

    public class SeatCellViewModel
    {
        public int SeatNo { get; set; }
        public int TicketCount { get; set; } // aynı koltuk farklı segmentlerde birden çok bilet olabilir
        public bool IsOccupied => TicketCount > 0;
    }
}


