// See https://aka.ms/new-console-template for more information
using State;

Console.WriteLine("Hello, World!");

VendorMachine vm = new VendorMachine(12);
vm.DraaiRad();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.Eject();
vm.PrintCurrentState();
vm.DraaiRad(); //12
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//11
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//10
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//9
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//8
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//7
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//6
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//5
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//4
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();//3
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad(); //2
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad(); //1
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad(); //0
vm.PrintCurrentState();
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();
vm.PrintCurrentState();

Console.ReadLine();
