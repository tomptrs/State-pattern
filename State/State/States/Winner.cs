using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace State.States
{
    internal class Winner : IState
    {
        VendorMachine _vm;
        public Winner(VendorMachine vm)
        {
            _vm = vm;
        }
        public void DraaiRad()
        {
            Console.WriteLine("je kan niet aan het rad draaien");
        }

        public void Eject()
        {
            Console.WriteLine("je kan je geld niet terugvragen");
        }

        public void TerugGave()
        {
            Console.WriteLine("YOU’RE A WINNER! You get two gumballs for your quarter");
            _vm.ReleaseSnoepje();
            if (_vm.count == 0)
            {
                _vm.SetState(_vm.snoepUitverkocht);
            }
            else
            {
                _vm.ReleaseSnoepje();
                if (_vm.count > 0)
                {
                    _vm.SetState(_vm.geenMuntStuk);
                }
                else
                {
                    Console.WriteLine("“Oops, out of gumballs!");
                    _vm.SetState(_vm.snoepUitverkocht);
                }
            }
        }

        public void VoerMuntStukIn()
        {
            Console.WriteLine("er zit nog een muntstuk in");
        }
    }
}
