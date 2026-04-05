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

public class StartingAmmo
{
    public ItemType Type { get; set; }

    public ushort Amount { get; set; }

    public string Group { get; set; } = "none";

    public void Deconstruct(out ItemType type, out ushort limit, out string group)
    {
        type = Type;
        limit = Amount;
        group = Group;
    }
}