// -----------------------------------------------------------------------
// <copyright file="Items.cs" company="Joker119">
// Copyright (c) Joker119. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

#pragma warning disable SA1200

using CustomItems.Items;

namespace CustomItems.Configs;

using System.Collections.Generic;
using System.ComponentModel;
using RailGun.Items;

/// <summary>
/// All item config settings.
/// </summary>
public class Items
{
    [Description("railgun")]
    public List<RailGuns> RailGuns { get; private set; } = new()
    {
    new RailGuns(),
    };
    [Description("com6666")]
    public List<Com6666Gun> Com6666Gun { get; private set; } = new()
    {
    new Com6666Gun(),
    };

    [Description("~ŒŒ—p’ËŠí")]
    public List<AntiHaemorrhagicSyringe> AntiHaemorrhagicSyringe { get; private set; } = new()
    {
    new AntiHaemorrhagicSyringe(),
    };

    [Description("~ŒŒÜ")]
    public List<StypticAgent> StypticAgent { get; private set; } = new()
    {
    new StypticAgent(),
    };

    [Description("M†Œe")]
    public List<FlareGun> FlareGun { get; private set; } = new()
    {
    new FlareGun(),
    };

    [Description("ƒAƒ“ƒvƒ‹")]
    public List<SCP008Ampoule> SCP008Ampoule { get; private set; } = new()
    {
    new SCP008Ampoule(),
    };
}