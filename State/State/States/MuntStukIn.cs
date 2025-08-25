using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.States
{
    internal class MuntStukIn:IState
    {
        VendorMachine _vm;
        public MuntStukIn(VendorMachine vm)
        {
            _vm = vm;
        }

        public void VoerMuntStukIn()
        {
            Console.WriteLine("je hebt reeds een muntstuk ingevoerd");
        }

        public void Eject()
        {
            Console.WriteLine("je krijgt je geld terug");
            //TODO: verander state
            _vm.SetState(_vm.geenMuntStuk);
        }

        public void DraaiRad()
        {
            Console.WriteLine("Rad draaien");
            //TODO: verander state
            _vm.SetState(_vm.snoepAankoop);
           // TerugGave();
        }

        public void TerugGave()
        {
            Console.WriteLine("ik kan geen snoepje geven");
        }
    }
}
