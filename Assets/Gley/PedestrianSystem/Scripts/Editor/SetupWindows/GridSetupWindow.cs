namespace Gley.PedestrianSystem.Editor
{
    public class GridSetupWindow : UrbanSystem.Editor.GridSetupWindowBase
    {
        public override void DrawInScene()
        {
            if (_viewGrid)
            {
                _gridDrawer.DrawGrid(false);
            }
            base.DrawInScene();
        }
    }
}
