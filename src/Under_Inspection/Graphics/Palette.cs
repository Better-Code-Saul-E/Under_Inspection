using Microsoft.Xna.Framework;

namespace Under_Inspection.Graphics;

public static class Palette
{
    // Booth & HUD
    public static readonly Color Backdrop = new Color(24, 27, 26);
    public static readonly Color PanelFill = new Color(38, 43, 41);
    public static readonly Color PanelBorder = new Color(92, 102, 98);
    public static readonly Color HeaderFill = new Color(49, 56, 53);
    public static readonly Color HudTextPrimary = new Color(226, 224, 211);
    public static readonly Color HudTextMuted = new Color(148, 156, 150);
    public static readonly Color TabActive = new Color(74, 86, 81);
    public static readonly Color TabInactive = new Color(31, 35, 34);


    // Action Buttons & Stamps
    public static readonly Color DenyDefault = new Color(128, 44, 44);
    public static readonly Color DenyHighlight = new Color(196, 58, 58);
    public static readonly Color AllowDefault = new Color(46, 107, 68);
    public static readonly Color AllowHighlight = new Color(68, 158, 98);
    public static readonly Color NextButton = new Color(64, 84, 102);
    public static readonly Color RulebookButton = new Color(168, 126, 58);
    public static readonly Color WarningAmber = new Color(217, 155, 56);


    // Document Ink & Accents
    public static readonly Color InkDark = new Color(32, 32, 34);
    public static readonly Color InkLabel = new Color(92, 96, 102);
    public static readonly Color RealIdGold = new Color(218, 172, 48);


    // 1. Passport
    public static readonly Color PassportPaper = new Color(227, 219, 198);
    public static readonly Color PassportHeader = new Color(110, 38, 46);

    // 2. Driver License
    public static readonly Color LicensePaper = new Color(208, 222, 232);
    public static readonly Color LicenseHeader = new Color(36, 68, 107);

    // 3. State ID Card
    public static readonly Color StateIdPaper = new Color(204, 222, 214);
    public static readonly Color StateIdHeader = new Color(34, 84, 82);

    // 4. Social Security Card
    public static readonly Color SsnPaper = new Color(235, 231, 218);
    public static readonly Color SsnAccent = new Color(78, 104, 128);

    // 5. Civic Registry Card
    public static readonly Color RegistryPaper = new Color(224, 210, 176);
    public static readonly Color RegistryHeader = new Color(84, 74, 48);
    public static readonly Color RegistryFooter = new Color(199, 184, 149);
}
