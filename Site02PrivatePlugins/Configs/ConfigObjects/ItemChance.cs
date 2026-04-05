using System.Collections.Generic;
using CustomPlayerEffects;
using MEC;
using Player = Exiled.Events.Handlers.Player;
using Cassie = Exiled.API.Features.Cassie;
using Exiled.API.Features.Doors;
using System.Linq;
using UnityEngine;
using PlayerRoles;
using Exiled.API.Enums;
using Site02.Customeffect;
using System.Xml.Linq;

namespace Site02.ConfigObjects;

public class ItemChance
{
    public string ItemName { get; set; } = ItemType.None.ToString();

    public double Chance { get; set; }

    public string Group { get; set; } = "none";

    public void Deconstruct(out string name, out double i, out string groupKey)
    {
        name = ItemName;
        i = Chance;
        groupKey = Group;
    }
}