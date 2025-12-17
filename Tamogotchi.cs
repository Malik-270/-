    using System;

    namespace TamagotchiGameClean
    {
        public class Tamagotchi
        {
            public int Hunger { get; private set; }  //голод (0-100)
            public int Happiness { get; private set; } // счастье (0-100)
            public int Energy { get; private set; } // энергия (0-100)
            public bool IsSleeping { get; private set; } // спит ли тамагочи
            public bool IsPlaying {get; private set;} // играет ли тамагочи

            private const int MaxStat = 100;
            private const int MinStat = 0;

            public Tamagotchi()
            {
                Hunger = 10;
                Happiness = 10;
                Energy = 10;
                IsSleeping = false;
            }

            public string Feed()
            {
                if (IsSleeping) return "Я сплю! Не могу есть.";
                
                Hunger = Math.Min(MaxStat, Hunger + 25);
                Happiness = Math.Min(MaxStat, Happiness + 5); 
                return "Мм, вкусно! Спасибо за еду.";
            }

            public string Play()
            {
                if (IsSleeping) return "Я сплю! Не могу играть.";

                Hunger = Math.Max(MinStat, Hunger - 15); 
                Happiness = Math.Min(MaxStat, Happiness + 30);
                Energy = Math.Max(MinStat, Energy - 20); 
                return "Ура! Веселая игра!";
            }

            public string Sleep()
            {
                if (IsSleeping) return "Я уже сплю.";
                
                IsSleeping = true;
                return "Спокойной ночи! Я пошел спать.";
            }

            public string WakeUp()
            {
                if (!IsSleeping) return "Я уже не сплю.";

                IsSleeping = false;
                return "Доброе утро! Я выспался.";
            }

            public string Tick()
            {
                string statusMessage = "";

                if (IsSleeping)
                {
                    Energy = Math.Min(MaxStat, Energy + 15); 
                    Happiness = Math.Min(MaxStat, Happiness + 2); 
                    Hunger = Math.Max(MinStat, Hunger - 2); 
                    statusMessage = "Zzz... ";
                    
                    if (Energy >= MaxStat && Hunger > 10) 
                    {
                        statusMessage += WakeUp(); 
                    }
                    else if (Hunger <= 5 && Energy >= 70) 
                    {
                        statusMessage += "Я очень хочу кушать, надо проснуться! " + WakeUp();
                    }
                }
                else 
                {
                    Hunger = Math.Max(MinStat, Hunger - 5);
                    Happiness = Math.Max(MinStat, Happiness - 3);
                    Energy = Math.Max(MinStat, Energy - 7);

                    if (Hunger < 20) statusMessage += "Я голоден! ";
                    if (Happiness < 20) statusMessage += "Мне скучно! ";
                    if (Energy < 15) statusMessage += "Я хочу спать! ";

                    if (Hunger == MinStat || Happiness == MinStat || Energy == MinStat)
                    {
                        statusMessage = "Мне очень плохо! Помоги мне!";
                    }
                }
                
                if (string.IsNullOrEmpty(statusMessage.Trim()) && !IsSleeping)
                {
                    statusMessage = "Мне хорошо.";
                }

                return statusMessage.Trim(); 
            }
        }
    }