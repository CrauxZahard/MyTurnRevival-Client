// Ported from the 2.1 arm64 build (UnityEngine.UI.Empty4Raycast). All methods ported: an invisible raycast target
// (the ctor turns off legacy mesh generation, OnPopulateMesh only clears the mesh).
namespace UnityEngine.UI
{
	public class Empty4Raycast : MaskableGraphic
	{
		protected Empty4Raycast()
		{
			useLegacyMeshGeneration = false;
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			toFill.Clear();
		}
	}
}
