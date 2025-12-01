using System;

namespace Lesson5
{
    class HealUp : Spell
    {
        public HealUp()
        {
            Name = "Лечение";
            Description = "Восстанавливает здоровье";
            Cooldown = 4;
        }

        public override void Cast(Character target)
        {
            Console.WriteLine("Исцеление!");
            target.Heal(15);
            Console.WriteLine($"{target.Name} восстановил 15 здоровья");
            StartCooldown();
        }
    }
}
