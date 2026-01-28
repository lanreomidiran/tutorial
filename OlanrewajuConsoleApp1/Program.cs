public interface IAnimal
{
    void MakeSound();
}
public class Cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Cat says: Meow Meow");
    }
}