using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Novi_Zadatak
{
    public class Klasa
    {
        public int atr1;
        public int atr2;
        public int atr3;
        public int atr4;



        public Klasa()
        {
            atr1 = 0;
            atr2 = 0;
            atr3 = 0;
            atr4 = 0;
        }
        public Klasa(int atr1, int atr2, int atr3, int atr4)
        {
            this.atr1 = atr1;  
            this.atr2 = atr2;
            this.atr3 = atr3;
            this.atr4 = atr4;
        }
        public override string ToString()
        {
            return $"{this.atr1}-{this.atr2}-{this.atr3}-{this.atr4}";
        }
    }
}
