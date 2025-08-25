// See https://aka.ms/new-console-template for more information
using State;

Console.WriteLine("Hello, World!");

VendorMachine vm = new VendorMachine(0);
vm.VoerMuntStukIn();
vm.PrintCurrentState();
vm.DraaiRad();
vm.VoerMuntStukIn();
vm.Eject();
vm.DraaiRad();
Console.ReadLine();
