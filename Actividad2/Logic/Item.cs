

namespace Actividad2.Logic
{
    public class Item
    {   public int Id { get; }
        public string Name { get; }
        //El precio del Item
        public int Value { get; }

        public Item(int id, string name, int value)
        {
            Id = id;
            Name = name;
            Value = value;
        }


    }
}
