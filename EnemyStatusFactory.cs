using LiveSplit.Model;

namespace LiveSplit.UI.Components
{
    public class EnemyStatusFactory : IComponentFactory
    {
        public string ComponentName
        {
            get { return "Enemy Status"; }
        }

        public string Description
        {
            get { return "Displays an enemy name, HP, and icon."; }
        }

        public ComponentCategory Category
        {
            get { return ComponentCategory.Information; }
        }

        public IComponent Create(LiveSplitState state)
        {
            return new EnemyStatusComponent(state);
        }

        public string UpdateName
        {
            get { return ComponentName; }
        }

        public string XMLURL
        {
            get { return ""; }
        }

        public string UpdateURL
        {
            get { return ""; }
        }

        public System.Version Version
        {
            get { return new System.Version(1, 0, 0); }
        }
    }
}