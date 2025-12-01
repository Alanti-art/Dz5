using System;

namespace Lesson5
{
    class Shielded : Effect
    {
        private int originalArmor;
        private int shieldBonus = 5;
        private Character target;
        public Shielded(Character target) : base("Щит", 3)
        {
            this.target = target;
            Start(target);
        }
        public override void Start(Character target)
        {
            originalArmor = target.armor;
            target.armor += shieldBonus;
            Console.WriteLine($"{target.Name} защищен магическим щитом! Броня увеличена с {originalArmor} до {target.armor}");
        }
        public override void EachTurn(Character target)
        {
            Turns--;
            Console.WriteLine($"{target.Name} под защитой щита. Осталось ходов: {Turns}, Текущая броня: {target.armor}");

            if (Turns <= 0)
            {
                EndEffect(target);
            }
        }
        public override void EndEffect(Character target)
        {
            target.armor = originalArmor;
            Console.WriteLine($"{target.Name} теряет защиту щита. Броня возвращена к {target.armor}");
        }
    }
}
