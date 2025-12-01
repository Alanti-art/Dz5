using System;


namespace Lesson5
{
    class Shield : Spell
    {
        public Shield()
        {
            Name = "Щит";
            Description = "Защищает от урона";
            Cooldown = 3;
        }

        public override void Cast(Character target)
        {
            Console.WriteLine("Магический щит!");
            target.AddEffect(new Shielded(target)); 
        }
    }
}
