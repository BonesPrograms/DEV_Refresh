using XRL.Wish;
using System;

namespace XRL.World.Parts
{

    [Serializable]

    [HasWishCommand]
    public class Beast_Refresh : IScribedPart
    {
        public bool Refreshing;
        public override bool WantEvent(int ID, int cascade)
        {
            return ID == SingletonEvent<BeforeTakeActionEvent>.ID;
        }

        public override bool HandleEvent(BeforeTakeActionEvent E)
        {
            if (Refreshing)
                Refresh(ParentObject);
            return base.HandleEvent(E);
        }

        public static void Refresh(GameObject Object)
        {
            ActivatedAbilities activatedAbilities = Object.ActivatedAbilities;
            if (activatedAbilities != null)
            {
                foreach (ActivatedAbilityEntry value in activatedAbilities.AbilityByGuid.Values)
                {
                    value.Cooldown = 0;
                }
            }
        }

        [WishCommand(Command = "r")]
        public static void ActivateRefresh()
        {
            Refresh(The.Player);
            var part = The.Player.RequirePart<Beast_Refresh>();
            part.Refreshing = !part.Refreshing;
            string msg = part.Refreshing ? "on" : "off";
            AddPlayerMessage($"Refresh is {msg}.");
        }

    }
}