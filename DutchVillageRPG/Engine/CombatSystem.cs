// Engine/CombatSystem.cs
namespace DutchVillageRPG.Engine
{
    public enum CombatState
    {
        PlayerTurn,
        EnemyTurn,
        PlayerAttacking,
        EnemyAttacking,
        Victory,
        Defeat,
        Fled
    }

    public class Attack
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public string Description { get; set; }
        public string Emoji { get; set; }

        public Attack(string name, int damage, string description, string emoji)
        {
            Name = name;
            Damage = damage;
            Description = description;
            Emoji = emoji;
        }
    }

    public class CombatSystem
    {
        public CombatState State { get; private set; }
        public Player Player { get; private set; }
        public Monster Enemy { get; private set; }
        public string BattleLog { get; private set; } = "";
        public List<Attack> PlayerAttacks { get; private set; }
        
        private Random random = new Random();

        public CombatSystem(Player player, Monster enemy)
        {
            Player = player;
            Enemy = enemy;
            State = CombatState.PlayerTurn;
            
            // Définir les attaques du joueur selon son niveau
            PlayerAttacks = new List<Attack>
            {
                new Attack("Coup d'épée", Player.Stats.AttackPower, "Attaque basique", "⚔️"),
                new Attack("Attaque puissante", Player.Stats.AttackPower + 10, "Inflige plus de dégâts", "💥"),
                new Attack("Soin", -20, "Restaure 20 PV", "💚"),
                new Attack("Défense", 0, "Réduit les dégâts du prochain tour", "🛡️")
            };

            BattleLog = $"Un {enemy.Type} sauvage apparaît !";
        }

        public void PlayerAttack(Attack attack)
        {
            if (State != CombatState.PlayerTurn) return;

            State = CombatState.PlayerAttacking;

            if (attack.Name == "Soin")
            {
                Player.Heal(20);
                BattleLog = $"{Player.Sprite} utilise {attack.Emoji} {attack.Name} et récupère 20 PV !";
            }
            else if (attack.Name == "Défense")
            {
                Player.Stats.Defense += 5;
                BattleLog = $"{Player.Sprite} se met en position défensive ! Défense +5";
            }
            else
            {
                int damage = CalculateDamage(attack.Damage, Enemy.Stats?.Defense ?? 0);
                Enemy.TakeDamage(damage);
                BattleLog = $"{Player.Sprite} utilise {attack.Emoji} {attack.Name} ! {Enemy.Sprite} perd {damage} PV !";
            }

            // Vérifier victoire
            if (!Enemy.IsAlive())
            {
                State = CombatState.Victory;
                int expGain = Enemy.Type switch
                {
                    MonsterType.Wolf => 30,
                    MonsterType.Bandit => 50,
                    MonsterType.Ghost => 70,
                    _ => 20
                };
                Player.Stats.Experience += expGain;
                BattleLog += $"\n{Enemy.Sprite} est vaincu ! +{expGain} XP";
            }
            else
            {
                State = CombatState.EnemyTurn;
            }
        }

        public void EnemyTurn()
        {
            if (State != CombatState.EnemyTurn) return;

            State = CombatState.EnemyAttacking;

            // L'ennemi attaque
            int damage = CalculateDamage(Enemy.Damage, Player.Stats.Defense);
            Player.TakeDamage(damage);
            BattleLog = $"{Enemy.Sprite} attaque ! {Player.Sprite} perd {damage} PV !";

            // Réinitialiser bonus défense
            if (Player.Stats.Defense > 5)
            {
                Player.Stats.Defense = Math.Max(5, Player.Stats.Defense - 5);
            }

            // Vérifier défaite
            if (!Player.IsAlive())
            {
                State = CombatState.Defeat;
                BattleLog += $"\n{Player.Sprite} est KO...";
            }
            else
            {
                State = CombatState.PlayerTurn;
            }
        }

        public void Flee()
        {
            // 50% de chance de fuir
            if (random.Next(100) < 50)
            {
                State = CombatState.Fled;
                BattleLog = "Vous avez réussi à fuir !";
            }
            else
            {
                BattleLog = "Impossible de fuir !";
                State = CombatState.EnemyTurn;
            }
        }

        private int CalculateDamage(int baseDamage, int defense)
        {
            int damage = baseDamage - (defense / 2);
            // Variation aléatoire ±10%
            int variation = random.Next(-damage / 10, damage / 10 + 1);
            return Math.Max(1, damage + variation);
        }

        public float GetPlayerHealthPercentage()
        {
            return (float)Player.Health / Player.MaxHealth * 100;
        }

        public float GetEnemyHealthPercentage()
        {
            return (float)Enemy.Health / Enemy.MaxHealth * 100;
        }
    }
}