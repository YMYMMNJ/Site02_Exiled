namespace CustomRoles;

using System;
using System.Collections.Generic;

using CustomRoles.API;

using Exiled.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Loader;
using MEC;

public class Methods
{
    private readonly Plugin plugin;

    public Methods(Plugin plugin)
    {
        this.plugin = plugin;
    }
    private static Config config = new Config();

    public static CustomRole? GetCustomRole(ref List<ICustomRole>.Enumerator enumerator, bool checkEscape = false, bool checkRevive = false)
    {
        try
        {
            Log.Debug("Getting role from enumerator..");
            while (enumerator.MoveNext())
            {
                Log.Debug((object)enumerator.Current.StartTeam);
                if (enumerator.Current != null)
                {
                    int num = Exiled.Loader.Loader.Random.Next(100);
                    if (enumerator.Current.StartTeam.HasFlag((Enum)StartTeam.Revived) && !checkRevive || enumerator.Current.StartTeam.HasFlag((Enum)StartTeam.Escape) && !checkEscape || !enumerator.Current.StartTeam.HasFlag((Enum)StartTeam.Revived) & checkRevive || !enumerator.Current.StartTeam.HasFlag((Enum)StartTeam.Escape) & checkEscape)
                    {
                        Log.Debug(string.Format("Validation check failed | {0} {1}% || {2}", (object)enumerator.Current.StartTeam, (object)enumerator.Current.Chance, (object)num));
                    }
                    else
                    {
                        Log.Debug("Returning a role!");
                        return (CustomRole)enumerator.Current;
                    }
                }
            }
            return (CustomRole)null;
        }
        catch (Exception ex)
        {
            return (CustomRole)null;
        }
    }
}