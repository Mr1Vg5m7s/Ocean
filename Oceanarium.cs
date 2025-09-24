using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ocean
    {
        class Oceanarium
        {
            public string? Name { get; set; }
            public string? Location { get; set; }
            public int? SumOfAnimal { get; set; }
            public int? TicketPrice { get; set; }

            public Oceanarium()
            {
                Name = "SuperPuperOceanarium";
                Location = "Odesa";
                SumOfAnimal = 50000;
                TicketPrice = 250;


            }

            public string Info()
            {
                return $"Что по чем: {Name}, {Location}, {SumOfAnimal}, {TicketPrice}";
            }

            public void InfoAboutAnimal()
            {
                Fish fish = new Fish();
                Medusa medusa = new Medusa();
                AquaPlants aquaPlants = new AquaPlants();
                Console.WriteLine($"Кто живет на дне океана? Спанч Боб, {fish.Name}, {medusa.Name}, {aquaPlants.Name}");
            }
        }

        class Fish
        {
            public string Name { get; set; }
            public int Quantit { get; set; }
            public int Age { get; set; }

            public Fish()
            {
                Name = "Nemo";
                Quantit = 1000;
                Age = 2;
            }
        }

        class Medusa
        {
            public string Name { get; set; }
            public int Quantit { get; set; }
            public int Age { get; set; }

            public Medusa()
            {
                Name = "Meduza Gargona";
                Quantit = 300;
                Age = 1;
            }
        }

        class AquaPlants
        {
            public string Name { get; set; }
            public int Quantit { get; set; }
            public int Age { get; set; }

            public AquaPlants()
            {
                Name = "AquaPlantus";
                Quantit = 12000;
                Age = 10;
            }
        }
    }


