using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Exiled.API.Features;
using MEC;



namespace Site02.EventHandlers.ActiveSkills.ALT
{
    internal class ActivePromityChatALT
    {
        private static Config config = Plugin.Instance.Config;
        public static string SkillName = "近接チャット";

        public static void Activate(Player player)
        {
            if (EventHandler.ToggledPlayers.Contains(player))
                EventHandler.ToggledPlayers.Remove(player);
            else
                EventHandler.ToggledPlayers.Add(player);

            SetSkillStatus(player);
        }

        public static void SetSkillStatus(Player player)
        {
            var state = SkillsManager.Get(player);

            if (EventHandler.ToggledPlayers.Contains(player))
                state.AltSkillHint = $"Active[ALT]: {SkillName} | {config.EnableProximityChat} |";
            else
                state.AltSkillHint = $"Active[ALT]: {SkillName} | {config.DisableProximityChat} |";

            if (!config._049_alt_skill)
            {
                EventHandler.ToggledPlayers.Remove(player);
                state.AltSkillHint = string.Empty;
            }
        }
    }
}
