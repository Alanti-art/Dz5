
using System;

namespace Lesson5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введите имя мага:");
            string name = Console.ReadLine();

            Mage mage = new Mage(name);
            Goblin goblin = new Goblin();

            Console.WriteLine("Бой начинается!");

            while (!mage.IsDEAD && !goblin.IsDEAD)
            {
                
                Console.WriteLine($"\nХод {mage.Name}");
                mage.ShowSpells(); 

                Console.WriteLine("Выберите заклинание (1-3):");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int spellChoice) && spellChoice >= 1 && spellChoice <= 3)
                {
                    if (spellChoice == 1) 
                    {
                        mage.CastSpell(spellChoice - 1, goblin);
                    }
                    else
                    {
                        mage.CastSpell(spellChoice - 1, mage);
                    }
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Пропуск хода.");
                }

                goblin.UpdateEffect();

                if (goblin.IsDEAD || mage.IsDEAD)
                {
                    break;
                }

                Console.WriteLine($"\nХод {goblin.Name}");
                mage.ApplyDamage(goblin.Attack());
                mage.UpdateEffect();
                goblin.UpdateEffect();
            }

            Console.WriteLine(mage.IsDEAD ? "Гоблин победил!" : "Маг победил!");
            Console.ReadKey();
        }
    }
}
