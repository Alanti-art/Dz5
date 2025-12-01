using System;

namespace Lesson5
{
    class Burning : Effect
    {
        public Burning(Character target) : base("Горение", 3)
        {
            Start(target);
        }

        public override void Start(Character target)
        {


            Console.WriteLine($"{target.Name} горит!");
        }

        public override void EachTurn(Character target)
        {
            target.ApplyDamage(3);
            Console.WriteLine($"{target.Name} получает 3 урона от огня");
        }

        public override void EndEffect(Character target)
        {
            Console.WriteLine($"{target.Name} перестал гореть");
        }
    }
}
