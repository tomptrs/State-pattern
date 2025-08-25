using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.States
{
    internal class GeenMuntStuk: IState
    {
        VendorMachine _vm;
        public GeenMuntStuk(VendorMachine vm)
        {
            _vm = vm;
        }
        public void VoerMuntStukIn()
        {
            Console.WriteLine("Je hebt een muntstuk ingevoerd");
            //VERANDER STATE
            _vm.SetState(_vm.muntStukIn);
        }

        public void Eject()
        {
            Console.WriteLine("Er zit geen muntstuk in");
        }

        public void DraaiRad()
        {
            Console.WriteLine("Er zit geen muntstuk in");
        }

        public void TerugGave()
        {
            Console.WriteLine("Er zit geen muntstuk in");
        }
    }
}
