using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.States
{
    internal class SnoepAankoop : IState
    {
        VendorMachine _vm;
        public SnoepAankoop(VendorMachine vm)
        {
            _vm = vm;
        }
        public void DraaiRad()
        {
            Console.WriteLine("Je hebt al aan het rad gedraaid");
        }

        public void Eject()
        {
            Console.WriteLine("Bezig met snoep te geven, je kan je geld niet terugvragen");
        }

        public void TerugGave()
        {
            if (_vm.count > 0)
            {
                Console.WriteLine("Hier is je snoepje");
                _vm.ReleaseSnoepje();
            }
            else
            {
                Console.WriteLine("snoep is uitverkocht");
                _vm.SetState(_vm.snoepUitverkocht);
            }
            
        }

        public void VoerMuntStukIn()
        {
            Console.WriteLine("er zit al een muntstuk in");
        }
    }
}
