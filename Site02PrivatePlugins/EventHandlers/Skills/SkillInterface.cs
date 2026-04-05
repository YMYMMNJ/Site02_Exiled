using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using PlayerRoles;
using Site02.EventHandlers.ActiveSkills.C;
using Site02.Extensions;



namespace Site02.EventHandlers.ActiveSkills
{
    public interface SkillInterface
    {
        public string SkillName { get; set; }
        public void Activate(Exiled.API.Features.Player player);
        public void CoolDown(float ct, Player player);
    }
}
