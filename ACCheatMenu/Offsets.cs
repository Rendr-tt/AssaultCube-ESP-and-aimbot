using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACCheatMenu
{
    public class Offsets
    {
        public static int
            iViewMatrix = 0x17DFFC - 0x6C + 0x4 * 16,
            iLocalPlayer = 0x0018AC00,
            iEntityList = 0x00191FCC,

            // offsets from entity class

            vHead = 0x4,
            vFeet = 0x28,
            vAngles = 0x34,
            iHealth = 0xEC,
            iDead = 0xB4,
            sName = 0x205,
            iTeam = 0x30C,
            iRifleAmmo = 0x140,
            iSniperAmmo = 0x13C,
            iSmgAmmo = 0x138,
            iShotgunAmmo = 0x134,
            iCarbineAmmo = 0x130,
            iPistolAmmo = 0x12C,
            iAkimboAmmo = 0x148

            ;

    }
}
