using System.Runtime.InteropServices;

namespace Review
{
    enum EPlayerState
    {
        Living,
        Dead
    }
    interface IPlayer
    {
        EPlayerState CheckState();
        void TakeDamage(int damageNum);
        void Heal(int healNum);
        void AddShield(int shieldNum);
        event Action<int ,int>? HealthChanged;
        event Action? Died;
    }
    class Player : IPlayer
    {
        string name;
        int maxHealth = 110;
        int health;
        int maxShield = 100;
        int shield = 20;
        EPlayerState state;

        public event Action<int, int>? HealthChanged;
        public event Action? Died;

        public Player()
        {
            this.health = this.maxHealth;
            this.name = "NPC";
            state = EPlayerState.Living;
        }
        public Player(string playerName)
        {
            this.health = this.maxHealth;
            this.name = playerName;
            state = EPlayerState.Living;
        }

        public EPlayerState CheckState()
        {
            return this.state;
        }

        public void Heal(int healNum)
        {
            int newHealth,oldHealth;
            oldHealth = this.health;
            if (healNum < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(healNum));
            }
            if (this.state == EPlayerState.Dead) return;
            newHealth = oldHealth + Math.Min(healNum, this.maxHealth - oldHealth);
            this.health = newHealth;
            if (newHealth != oldHealth)
            {
                HealthChanged?.Invoke(oldHealth, newHealth);
            }
        }

        public void AddShield(int shieldNum)
        {
            if (shieldNum < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(shieldNum));
            }
            if (this.state == EPlayerState.Dead) return;

            this.shield += Math.Min(shieldNum, this.maxShield - this.shield);
        }

        public void TakeDamage(int damageNum)
        {
            int newHealth;
            int oldHealth = this.health;
            if (damageNum < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damageNum));
            }
            if (this.state == EPlayerState.Dead) return;

            int absorbedDamage = Math.Min(this.shield, damageNum);
            int remainingDamage = damageNum - absorbedDamage;
            this.shield -= absorbedDamage;
            newHealth = Math.Max(oldHealth - remainingDamage,0);
            this.health = newHealth;
            if (oldHealth != newHealth)
            {
                if (newHealth == 0)
                {
                    this.state = EPlayerState.Dead;
                    HealthChanged?.Invoke(oldHealth, newHealth);
                    Died?.Invoke();
                }
                else
                {
                    HealthChanged?.Invoke(oldHealth, newHealth);
                }
            }
        }

        public int GetShield()
        {
            return this.shield;
        }

        public int GetMaxShield()
        {
            return this.maxShield;
        }

        public EPlayerState GetState()
        {
            return this.state;
        }

        public int GetHealth()
        {
            return this.health;
        }
        public string GetName()
        {
            return this.name;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player1 = new Player("测试人物");
            player1.TakeDamage(30);
            Console.WriteLine(player1.GetName() + "当前生命值:" + player1.GetHealth() + ",角色状态:" +  player1.GetState());
            player1.Heal(50);
            Console.WriteLine(player1.GetName() + "当前生命值:" + player1.GetHealth() + ",角色状态:" + player1.GetState());
            player1.TakeDamage(80);
            Console.WriteLine(player1.GetName() + "当前生命值:" + player1.GetHealth() + ",角色状态:" + player1.GetState());
            player1.TakeDamage(50);
            Console.WriteLine(player1.GetName() + "当前生命值:" + player1.GetHealth() + ",角色状态:" + player1.GetState());
            player1.Heal(30);
            Console.WriteLine(player1.GetName() + "当前生命值:" + player1.GetHealth() + ",角色状态:" + player1.GetState());
        }
    }
}
