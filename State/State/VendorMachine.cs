using State.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State
{
    enum state
    {
        GEEN_MUNTSTUK,
        MUNTSTUK_IN,
        SNOEP_AANKOOP,
        SNOEP_UITVERKOCHT, 
        WINNER
    }

    internal class VendorMachine
    {
        public IState currentState { get; set; }
        public IState geenMuntStuk { get; set; }
        public IState muntStukIn { get; set; }
        public IState snoepAankoop { get; set; }
        public IState snoepUitverkocht { get; set; }
        public IState winner { get; set; }

        public int count { get; private set; }


        public VendorMachine(int count)
        {
            geenMuntStuk = new GeenMuntStuk(this);
            muntStukIn = new MuntStukIn(this);
            snoepAankoop = new SnoepAankoop(this);
            snoepUitverkocht = new SnoepUitVerkocht(this);
            winner = new Winner(this);         
            this.count = count;

            SetState(geenMuntStuk);
        }

        public void SetState(IState newState)
        {
            currentState = newState;
        }

        public void VoerMuntStukIn()
        {
            Console.WriteLine("Ik voer een muntstuk in");
            currentState.VoerMuntStukIn();
        }

        public void Eject()
        {
            Console.WriteLine("Ik vraag mijn geld terug");
            currentState.Eject();
        }

        public void DraaiRad()
        {
            Console.WriteLine("ik draai aan het rad");
            currentState.DraaiRad();
            TerugGave();
        }

         public void TerugGave()
        {            
            currentState.TerugGave();
        }

        public void ReleaseSnoepje()
        {

            if (count > 0)
            {
                count--;
                if( count !=0 && count%10 == 0)
                {
                    SetState(winner);
                    TerugGave();
                }
            }
            else
            {
                SetState(snoepUitverkocht);
            }
        }
            

        public void PrintCurrentState()
        {
            Console.WriteLine($"currentstate =  { currentState.ToString()}");
            Console.WriteLine($"aantal snoepjes over {count}");
        }
        /* int m_Count = 0;
         state theState = state.GEEN_MUNTSTUK;

         public VendorMachine(int count)
         {
             m_Count = count;
             Console.WriteLine(theState.ToString());
         }

         public void PrintCurrentState()
         {
             Console.WriteLine(theState.ToString());
         }

         public void VoerMuntStukIn()
         {
             if (theState == state.GEEN_MUNTSTUK)
             {
                 Console.WriteLine("Muntstuk in machine");
                 theState = state.MUNTSTUK_IN;  //Hier veranderen we van state!
             }
             else if (theState == state.MUNTSTUK_IN)
             {

                 Console.WriteLine("Je kan niet opnieuw muntstuk invoeren");
             }
             else if (theState == state.SNOEP_AANKOOP)
             {
                 Console.WriteLine("Wachte even, je krijgt reeds een snoepje...");
             }
             else if (theState == state.SNOEP_UITVERKOCHT)
             {
                 Console.WriteLine("Je kan geen snoep kopen, machine uitverkocht");
             }
             else if (theState == state.WINNER)
             {
                 Console.WriteLine("je kan momenteel niet in winner state zitten");
             }
         }

         public void Eject()
         {
             if (theState == state.GEEN_MUNTSTUK)
             {
                 Console.WriteLine("Je hebt geen muntstuk ingevoerd");
             }
             else if (theState == state.MUNTSTUK_IN)
             {
                 theState = state.GEEN_MUNTSTUK;                               //Hier veranderen we van state!
                 Console.WriteLine("muntstuk wordt teruggegeven");
             }
             else if (theState == state.SNOEP_AANKOOP)
             {
                 Console.WriteLine("Sorry, je hebt reeds aan het rad gedraaid");
             }
             else if (theState == state.SNOEP_UITVERKOCHT)
             {
                 Console.WriteLine("Je hebt geen muntstuk ingevoerd");
             }
             else if (theState == state.WINNER)
             {
                 Console.WriteLine("Je kan niet in winner state zitten");
             }
         }

         public void DraaiRad()
         {
             if (theState == state.GEEN_MUNTSTUK)
             {
                 Console.WriteLine("Je kan niet draaien, geen muntstuk ingevoerd");
             }
             else if (theState == state.MUNTSTUK_IN)
             {
                 theState = state.SNOEP_AANKOOP;                               //Hier veranderen we van state!
                 Console.WriteLine("welkom snoepje..");
                 Teruggave();
             }
             else if (theState == state.SNOEP_AANKOOP)
             {
                 Console.WriteLine("Sorry, je hebt reeds aan het rad gedraaid");
             }
             else if (theState == state.SNOEP_UITVERKOCHT)
             {
                 Console.WriteLine("snoep uitverkocht");
             }
             else if(theState == state.WINNER)
             {
                 Console.WriteLine("je kan niet in winner state zitten");
             }
         }

         public void Teruggave()
         {
             if (theState == state.GEEN_MUNTSTUK)
             {
                 Console.WriteLine("eerst betalen..");
             }
             else if (theState == state.MUNTSTUK_IN)
             {
                 theState = state.SNOEP_AANKOOP;                               //Hier veranderen we van state!
                 Console.WriteLine("welkom snoepje..");
                 Teruggave();
             }
             else if (theState == state.SNOEP_AANKOOP)
             {
                 Console.WriteLine("Hier komt het snoepje");
                 m_Count--;

                 if (m_Count == 0)
                     theState = state.SNOEP_UITVERKOCHT;
                 else if (m_Count % 10 == 0)
                 {
                     theState = state.WINNER;
                     Teruggave();
                 }

                 else
                     theState = state.GEEN_MUNTSTUK;
             }
             else if (theState == state.SNOEP_UITVERKOCHT)
             {
                 Console.WriteLine("return error, deze state kan niet voorkomen");
             }
             else if(theState == state.WINNER)
             {
                 Console.WriteLine("Proficiat, je bent een winnaar");
                 m_Count--;
                 if (m_Count == 0)
                     theState = state.SNOEP_UITVERKOCHT;

                 else
                     theState = state.GEEN_MUNTSTUK;
             }

         }*/
    }
}
