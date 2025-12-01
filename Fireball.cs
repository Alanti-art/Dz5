using System;

namespace Lesson5
{
    class Fireball : Spell
    {
        public Fireball()
        {
            Name = "Огненный шар";
            Description = "Наносит урон и может поджечь";
            Cooldown = 2;
        }

        public override void Cast(Character target)
        {
            Console.WriteLine("Огненный шар!");
            target.ApplyDamage(12);
            StartCooldown();

            Random random = new Random();
            if (random.Next(0, 2) == 1)
            {
                target.AddEffect(new Burning(target));


            }
            StartCooldown();
        }
    }
}
