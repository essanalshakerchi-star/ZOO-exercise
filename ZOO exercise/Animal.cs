using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_exercise
{
    public class Animal
    {
        public string Name { get; set; }
        public string Species;
        public string Diet { get; set; }
        public Animal(string name, string species, string diet)
        {
            Name = name;
            Species = species;
            Diet = diet;
        }

        public string MakeSound()
        {
            return "Some sound";
        }
        public string GetSpecies()
        {
            return Species;
        }

       
    }
}
