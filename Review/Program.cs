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
    }
    class Player : IPlayer
    {
        string name;
        int maxHealth  = 150;
        int health;
        EPlayerState state;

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
            bool isLiving = this.health <= 0 ? false : true;
            if(isLiving == false)
            {
                this.health = 0;
                this.state = EPlayerState.Dead;
            }
            return this.state;
        }

        public void Heal(int healNum)
        {
            if (healNum < 0)
            {
                throw new OverflowException();
            }
            
            if (this.state ==  EPlayerState.Dead) return;
            this.health += healNum;
            if(this.health > this.maxHealth)
            {
                this.health = this.maxHealth;
            }
        }

        public void TakeDamage(int damageNum)
        {
            if (damageNum < 0)
            {
                throw new OverflowException();
            }
            if (this.state == EPlayerState.Dead) return;
            this.health -= damageNum;
            CheckState();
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
