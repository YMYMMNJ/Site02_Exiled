using CommandSystem;
using Exiled.Permissions.Extensions;
using Site02.Commands.SubCommands;
using Site02;
using System;
using static Site02.Plugin;

namespace Site02.Commands;
[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class Site02Command : ParentCommand
{
    public Site02Command() => LoadGeneratedCommands();
    public override string Command => "ymymmnj";

    public override string[] Aliases => new string[] { "site02", "02", "ym" };

    public override string Description => "Site02 Command";

    public override void LoadGeneratedCommands()
    {
        RegisterCommand(new EnableCustomEffects());
        RegisterCommand(new SetNextEv());
        RegisterCommand(new Scan());
        RegisterCommand(new SetCampTimer());
        RegisterCommand(new SetVeryFine());
        RegisterCommand(new SetFine());
        RegisterCommand(new Recont106());
        RegisterCommand(new AprilRecont106());
        RegisterCommand(new OverTime());
        RegisterCommand(new SetCountAdminPenalty());
        RegisterCommand(new SetRecontTimer());
    }

    protected override bool ExecuteParent(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = "\nPlease enter a valid subcommand:";

        foreach (ICommand command in AllCommands)
        {
            if (sender.CheckPermission($"site02.{command.Command}"))
            {
                response += $"\n\n<color=yellow><b>- {command.Command} ({string.Join(", ", command.Aliases)})\naudiocommand {command.Command} {"{" + string.Join("} {", (command as IUsageProvider).Usage) + "}"}</b></color>\n<color=white>{command.Description}</color>";
            }
        }
        return false;
    }
}