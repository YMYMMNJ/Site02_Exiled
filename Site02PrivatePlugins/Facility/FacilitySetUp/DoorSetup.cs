using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;
using Exiled.API.Features.Doors;
using Interactables.Interobjects.DoorUtils;
using MEC;

namespace Site02.Facility.FacilitySetup
{
    internal class DoorSetup
    {
        internal static void SetCustomDoor()
        {
            foreach (var oldman in Door.List.Where(x => x.Type == DoorType.Scp106Primary || x.Type == DoorType.Scp106Secondary))
            {
                oldman.KeycardPermissions = KeycardPermissions.ContainmentLevelThree;
            }
            foreach (var GR in Door.List.Where(x => x.Type == DoorType.GR18Gate))
            {
                GR.KeycardPermissions = KeycardPermissions.ContainmentLevelTwo;
            }
            foreach (var Intercom in Door.List.Where(x => x.Type == DoorType.Intercom))
            {
                Intercom.KeycardPermissions = (KeycardPermissions)132;
            }
            foreach (var HIDHallDoor in Door.List.Where(x => x.Type == DoorType.HIDLab))
            {
                HIDHallDoor.KeycardPermissions = (KeycardPermissions)288;
            }
            foreach (var door in Door.List.Where(x => x.IsCheckpoint))
            {
                if (door != null)
                {
                    if (door is Exiled.API.Interfaces.IDamageableDoor breaker && !breaker.IsDestroyed)
                        breaker.IgnoredDamage = Interactables.Interobjects.DoorUtils.DoorDamageType.Weapon;
                }
            }
        }
        internal static void SetDoor()
        {
            var doors = Door.List;
            if (doors != null)
            {
                foreach (var door in doors.Where(x => x.Type == DoorType.PrisonDoor))
                {
                    door.ChangeLock(DoorLockType.AdminCommand);
                    Timing.CallDelayed(4f, delegate
                    {
                        door.IsOpen = true;
                    });
                }

                foreach (var door in doors.Where(x => x.Type == DoorType.Scp096))
                {
                    door.Lock(360, DoorLockType.Isolation);
                }

                foreach (var door in Door.List.Where(x => x.Type == DoorType.EscapeFinal))
                {
                    door.AllowsScp106 = true;
                    door.IsOpen = true;
                }
            }
        }
    }
}
