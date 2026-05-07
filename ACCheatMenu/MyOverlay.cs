using ClickableTransparentOverlay;
using ImGuiNET;
using System.Numerics;
namespace ACCheatMenu
{
    public class MyOverlay : Overlay
    {
        public Entity localPlayer = new Entity();
        public List<Entity> entities = new List<Entity>();
        public Methods? m;
        public MyOverlay(string targetWindow) : base(targetWindow)
        {
            m = new Methods();
        }
        protected override void Render()
        {
            var drawList = ImGui.GetBackgroundDrawList();
            foreach (var ent in entities.ToList())
            {
                var wtsFeet = m.WorldToScreen(m.ReadMatrix(), ent.feet, 1920, 1080);
                var wtsHead = m.WorldToScreen(m.ReadMatrix(), ent.head, 1920, 1080);
                if (wtsFeet.X > 0)
                {
                    uint color = localPlayer.team == ent.team
                        ? ImGui.ColorConvertFloat4ToU32(new Vector4(0, 1, 0, 1))  // green
                        : ImGui.ColorConvertFloat4ToU32(new Vector4(1, 0, 0, 1)); // red
                    drawList.AddLine(
                        new Vector2(1920 / 2, 1080),
                        new Vector2(wtsFeet.X, wtsFeet.Y),
                        color, 3
                    );
                }
            }
        }
    }
}