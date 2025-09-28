namespace ZOO_exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal lion = new Animal("Simba", "Lion","Carneval");
            Animal elephant = new Animal("Dumbo", "Elephant","Herbivore");
            Animal racoon = new Animal("Rocky", "Racoon","Omnivore");
            Animal parrot = new Animal("Polly", "Parrot","Herbivore");

            List<Animal> zooSection = new List<Animal> { lion, elephant, racoon, parrot };
            
            ZooKeeper zooKeeper = new ZooKeeper("EKO");

            foreach (var animal in zooSection)
            {
               if (animal.Diet == "Herbivore")
                {
                    Console.WriteLine(zooKeeper.FeedAnimal(animal));
                }
               else
                                    {
                    Console.WriteLine($"{zooKeeper.Name} cannot feed the {animal.Name}, a {animal.GetSpecies()} som är {animal.Diet}");
                }
            }

        }
    }
}
