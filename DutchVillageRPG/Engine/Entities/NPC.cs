namespace DutchVillageRPG.Engine{
public class NPC : Character
    {
        public string Name { get; private set; }
        public List<string> Dialogues { get; private set; }
        private int dialogueIndex;

        public NPC(int x, int y, string name) : base(x, y, "🧑", 100, 0)
        {
            Name = name;
            Dialogues = new List<string>
            {
                $"Bonjour, je suis {name}!",
                "Bienvenue dans notre village hollandais.",
                "Cherchez les fleurs rares pour compléter votre collection!"
            };
        }

        public string Interact()
        {
            string dialogue = Dialogues[dialogueIndex];
            dialogueIndex = (dialogueIndex + 1) % Dialogues.Count;
            return dialogue;
        }

        public override void Update(float deltaTime) { }
        public override void OnCollision(Entity other) { }
    }
}