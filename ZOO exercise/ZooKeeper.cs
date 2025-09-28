using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_exercise
{
    public class ZooKeeper
    {
        public string Name { get; set; } 

        public ZooKeeper(string name)
        {
            Name = name; 
        }
        public string FeedAnimal(Animal animal)
        { 
            return $"{Name} is Feeding the {animal.Name}, a {animal.GetSpecies()} som är {animal.Diet} ";
        }
    }
}
