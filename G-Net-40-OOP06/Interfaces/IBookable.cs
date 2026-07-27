using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_OOP06.Interfaces
{
    public interface IBookable
    {
        bool IsBooked { get; }
        bool Book();
        bool Cancel();
    }
}
