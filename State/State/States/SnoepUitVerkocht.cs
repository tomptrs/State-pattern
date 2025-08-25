using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.States
{
    internal class SnoepUitVerkocht : IState
    {
        VendorMachine _vm;
        public SnoepUitVerkocht(VendorMachine vm)
        {
            _vm = vm;
        }
        public void DraaiRad()
        {
            Console.WriteLine("snoep is uitverkocht");
        }

        public void Eject()
        {
            Console.WriteLine("je krijgt je geld terug");
            //TODO: verander niet van status
        }

        public void TerugGave()
        {
            Console.WriteLine("geen snoep in de vendormachine");
        }

        public void VoerMuntStukIn()
        {
            Console.WriteLine("geen snoep in vendormachine");
        }
    }
}
