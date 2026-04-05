using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace Site02.Interface;

public interface ISite02RandomEvent
{
    public string EventName { get; set; } 
    public int ID { get; set; }
    public float Chance { get; set; }
    public int RequiredPlayers { get; set; }
    public void Execute();
}

