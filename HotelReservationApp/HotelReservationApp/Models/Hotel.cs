using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationApp.Models
{
    class Hotel
    {
        private readonly ReservationBook _reservationBook;

        public Hotel()
        {
            _reservationBook= new ReservationBook();
        }
    }
}
