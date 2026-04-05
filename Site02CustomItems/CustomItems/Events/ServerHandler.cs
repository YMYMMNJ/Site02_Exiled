// -----------------------------------------------------------------------
// <copyright file="ServerHandler.cs" company="Joker119">
// Copyright (c) Joker119. All rights reserved.
// Licensed under the CC BY-SA 3.0 license.
// </copyright>
// -----------------------------------------------------------------------

namespace CustomItems.Events;

using System.Collections.Generic;
using ProjectMER.Commands.Utility;
using MEC;
using static CustomItems;

/// <summary>
/// Event Handlers.
/// </summary>
public class ServerHandler
{
    public static List<CoroutineHandle> cor = new();
    /// <summary>
    /// OnReloadingConfigs handler.
    /// </summary>
    public void OnReloadingConfigs()
    {
        Instance.Config.LoadItems();
    }
}