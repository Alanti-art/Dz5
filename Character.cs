using System;


namespace Lesson5
{
    internal abstract class Character
    {
        protected string name;
        protected int health;
        protected bool IsDead = false;
        public int armor;


        public void ChangeArmor(int newArmor)
        {
            armor = newArmor;
        }

        private Effect[] CastList = new Effect[3];

        public void AddEffect(Effect effect)
        { 
            for (int i = 0; i < 3; i++)
            {
                if (CastList[i] == null)
                {
                    CastList[i] = effect;
                    break;
                }
                else
                {
                    Console.WriteLine("Нет места(");
                }
            }
        }
        public void UpdateEffect()
        {
            for (int i = 0; i < 3; i++)
            {
                if (CastList[i] != null)
                {
                    CastList[i].EachTurn(this);
                    if (CastList[i].Turns == 0)
                    {
                        CastList[i] = null;
                    }
                }
                
            }
        }


        public string Name
        {
            get { return name; }
        }
        public int Health
        {
            get { return health; }
        }

        public bool IsDEAD
        {
            get { return IsDead; }
        }

        public int Armor
        {
            get { return armor; }
        }
        public Character(string Name, int Health, int Armor)
        {
            name = Name;
            health = Health;
            armor = Armor;
        }


        public virtual void ApplyDamage(int damage)
        {
            if (!IsDead)
            {
                int actualDamage = damage - armor; 
                if (actualDamage < 0)
                {
                    actualDamage = 0;
                }
                int absorbedDamage = damage - actualDamage;
                health -= actualDamage;
                Console.WriteLine($"Персонаж {name} получил {actualDamage} урона (броня поглотила {absorbedDamage})! Здоровье: {health}");

                if (health <= 0)
                {
                    IsDead = true;
                    Console.WriteLine($"Персонаж {name} умер!(");
                }
            }
        }
        




        public void Heal(int heal)
        {
            if (!IsDead)
            {
                health += heal;
                Console.WriteLine($"{name} восстановил {heal} здоровья. Теперь здоровья: {health}");
            }
        }
    }
    
}